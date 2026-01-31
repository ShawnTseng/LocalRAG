using Microsoft.EntityFrameworkCore;
using LocalRAG.Domain.Entities;

namespace LocalRAG.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<KnowledgeChunk> KnowledgeChunks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<KnowledgeChunk>(entity =>
            {
                entity.Property(e => e.Embedding)
                      .HasColumnType("vector(768)");
            });
        }
    }
}