using LocalRAG.Application.Interfaces;

namespace LocalRAG.Application.Services;

/// <summary>
/// Document processing service for text chunking
/// </summary>
public class DocumentService : IDocumentService
{
    public List<string> ChunkText(string text, int chunkSize = 512, int overlap = 100)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }

        var chunks = new List<string>();
        var textLength = text.Length;
        var position = 0;

        while (position < textLength)
        {
            // Calculate chunk end position
            var endPosition = Math.Min(position + chunkSize, textLength);
            
            // Extract chunk
            var chunk = text.Substring(position, endPosition - position);
            
            // Try to find a good break point (sentence or paragraph boundary)
            if (endPosition < textLength)
            {
                // Look for sentence endings near the chunk boundary
                var lastPeriod = chunk.LastIndexOfAny(new[] { '.', '!', '?', '\n' });
                if (lastPeriod > chunkSize / 2) // Only use if it's in the latter half of the chunk
                {
                    chunk = chunk.Substring(0, lastPeriod + 1);
                    endPosition = position + lastPeriod + 1;
                }
            }
            
            // Trim and add chunk if it's not empty
            chunk = chunk.Trim();
            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk);
            }
            
            // Move position forward with overlap
            position = endPosition - overlap;
            
            // Prevent infinite loop if overlap is too large
            if (position <= chunks.Count * chunkSize - (chunks.Count - 1) * overlap)
            {
                position = endPosition;
            }
        }

        return chunks;
    }
}
