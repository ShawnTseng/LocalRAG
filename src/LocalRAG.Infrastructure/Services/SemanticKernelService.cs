using Microsoft.SemanticKernel;
using LocalRAG.Application.Interfaces;

namespace LocalRAG.Infrastructure.Services
{
    public class SemanticKernelService : IAIService
    {
        private readonly Kernel _kernel;

        public SemanticKernelService(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> ChatAsync(string userPrompt)
        {
            var result = await _kernel.InvokePromptAsync(userPrompt);
            return result.ToString();
        }
    }
}