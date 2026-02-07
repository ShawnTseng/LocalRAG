using Microsoft.AspNetCore.Mvc;
using LocalRAG.Application.Interfaces;
using LocalRAG.Domain.Entities;
using Pgvector;

namespace LocalRAG.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly IDocumentService _documentService;
        private readonly IKnowledgeRepository _knowledgeRepository;

        public ChatController(
            IAIService aiService,
            IDocumentService documentService,
            IKnowledgeRepository knowledgeRepository)
        {
            _aiService = aiService;
            _documentService = documentService;
            _knowledgeRepository = knowledgeRepository;
        }

        [HttpPost("hello")]
        public async Task<IActionResult> Hello()
        {
            var response = await _aiService.ChatAsync("Say 'Hello from RAG' and nothing else.");
            return Ok(new { Response = response });
        }

        [HttpPost("embed")]
        public async Task<IActionResult> Embed([FromBody] string text)
        {
            var vector = await _aiService.GenerateEmbeddingAsync(text);
            return Ok(new 
            { 
                Dimensions = vector.Length,
                VectorSnippet = vector.Take(5)
            });
        }

        /// <summary>
        /// Upload and process a document for knowledge ingestion
        /// </summary>
        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocument([FromBody] UploadDocumentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new { Error = "Content cannot be empty" });
            }

            if (string.IsNullOrWhiteSpace(request.Source))
            {
                return BadRequest(new { Error = "Source cannot be empty" });
            }

            try
            {
                // Step 1: Chunk the document
                var chunks = _documentService.ChunkText(request.Content, request.ChunkSize, request.Overlap);

                if (!chunks.Any())
                {
                    return BadRequest(new { Error = "No chunks generated from content" });
                }

                // Step 2: Generate embeddings for each chunk
                var knowledgeChunks = new List<KnowledgeChunk>();
                
                foreach (var chunk in chunks)
                {
                    var embedding = await _aiService.GenerateEmbeddingAsync(chunk);
                    
                    knowledgeChunks.Add(new KnowledgeChunk
                    {
                        Id = Guid.NewGuid(),
                        Content = chunk,
                        Source = request.Source,
                        Embedding = new Vector(embedding),
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // Step 3: Store in database
                await _knowledgeRepository.AddRangeAsync(knowledgeChunks);

                return Ok(new
                {
                    Message = "Document successfully uploaded and processed",
                    Source = request.Source,
                    ChunksCreated = knowledgeChunks.Count,
                    TotalCharacters = request.Content.Length
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to process document", Details = ex.Message });
            }
        }

        /// <summary>
        /// Search for similar knowledge chunks
        /// </summary>
        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] SearchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest(new { Error = "Query cannot be empty" });
            }

            try
            {
                // Generate embedding for the query
                var queryEmbedding = await _aiService.GenerateEmbeddingAsync(request.Query);

                // Search for similar chunks
                var results = await _knowledgeRepository.SearchSimilarAsync(queryEmbedding, request.TopK);

                return Ok(new
                {
                    Query = request.Query,
                    ResultsCount = results.Count,
                    Results = results.Select(r => new
                    {
                        r.Id,
                        r.Content,
                        r.Source,
                        r.CreatedAt
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to search", Details = ex.Message });
            }
        }
    }

    // Request DTOs
    public record UploadDocumentRequest(
        string Content,
        string Source,
        int ChunkSize = 512,
        int Overlap = 100
    );

    public record SearchRequest(
        string Query,
        int TopK = 5
    );
}