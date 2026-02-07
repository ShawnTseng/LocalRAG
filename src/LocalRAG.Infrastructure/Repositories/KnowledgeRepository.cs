using LocalRAG.Application.Interfaces;
using LocalRAG.Domain.Entities;
using LocalRAG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace LocalRAG.Infrastructure.Repositories;

/// <summary>
/// Implementation of KnowledgeChunk repository
/// </summary>
public class KnowledgeRepository : IKnowledgeRepository
{
    private readonly ApplicationDbContext _context;

    public KnowledgeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddRangeAsync(IEnumerable<KnowledgeChunk> chunks, CancellationToken cancellationToken = default)
    {
        await _context.KnowledgeChunks.AddRangeAsync(chunks, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<KnowledgeChunk>> SearchSimilarAsync(float[] embedding, int topK = 5, CancellationToken cancellationToken = default)
    {
        var queryVector = new Vector(embedding);
        
        // Use pgvector's cosine distance operator (<->)
        // Lower distance = more similar
        var results = await _context.KnowledgeChunks
            .Where(c => c.Embedding != null)
            .OrderBy(c => c.Embedding!.CosineDistance(queryVector))
            .Take(topK)
            .ToListAsync(cancellationToken);
        
        return results;
    }

    public async Task<List<KnowledgeChunk>> GetBySourceAsync(string source, CancellationToken cancellationToken = default)
    {
        return await _context.KnowledgeChunks
            .Where(c => c.Source == source)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteBySourceAsync(string source, CancellationToken cancellationToken = default)
    {
        var chunks = await _context.KnowledgeChunks
            .Where(c => c.Source == source)
            .ToListAsync(cancellationToken);
        
        _context.KnowledgeChunks.RemoveRange(chunks);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
