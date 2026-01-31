using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;
using LocalRAG.Application.Interfaces;

namespace LocalRAG.Infrastructure.Services
{
    public class SemanticKernelService : IAIService
    {
        private readonly Kernel _kernel;
        private readonly ITextEmbeddingGenerationService _embeddingService;

        public SemanticKernelService(Kernel kernel)
        {
            _kernel = kernel;
            _embeddingService = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        }

        public async Task<string> ChatAsync(string userPrompt)
        {
            var result = await _kernel.InvokePromptAsync(userPrompt);
            return result.ToString();
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            var embeddings = await _embeddingService.GenerateEmbeddingsAsync(new[] { text });
            return embeddings[0].ToArray();
        }
    }
}