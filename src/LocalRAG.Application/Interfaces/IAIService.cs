using System.Threading.Tasks;

namespace LocalRAG.Application.Interfaces
{
    public interface IAIService
    {
        Task<string> ChatAsync(string userPrompt);
        Task<float[]> GenerateEmbeddingAsync(string text);
    }
}