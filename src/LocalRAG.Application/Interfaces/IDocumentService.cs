namespace LocalRAG.Application.Interfaces;

/// <summary>
/// Service for document processing and chunking
/// </summary>
public interface IDocumentService
{
    /// <summary>
    /// Split text into semantic chunks
    /// </summary>
    /// <param name="text">Input text to chunk</param>
    /// <param name="chunkSize">Target size of each chunk in characters</param>
    /// <param name="overlap">Number of overlapping characters between chunks</param>
    /// <returns>List of text chunks</returns>
    List<string> ChunkText(string text, int chunkSize = 512, int overlap = 100);
}
