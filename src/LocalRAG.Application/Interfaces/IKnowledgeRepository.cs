using LocalRAG.Domain.Entities;

namespace LocalRAG.Application.Interfaces;

/// <summary>
/// Repository interface for KnowledgeChunk operations
/// </summary>
public interface IKnowledgeRepository
{
    /// <summary>
    /// Add multiple knowledge chunks in batch
    /// </summary>
    Task AddRangeAsync(IEnumerable<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Search for similar knowledge chunks using vector similarity
    /// </summary>
    /// <param name="embedding">Query embedding vector</param>
    /// <param name="topK">Number of top results to return</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of similar chunks ordered by similarity</returns>
    Task<List<KnowledgeChunk>> SearchSimilarAsync(float[] embedding, int topK = 5, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get all knowledge chunks from a specific source
    /// </summary>
    Task<List<KnowledgeChunk>> GetBySourceAsync(string source, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete all chunks from a specific source
    /// </summary>
    Task DeleteBySourceAsync(string source, CancellationToken cancellationToken = default);
}
