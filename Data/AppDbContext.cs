
using Microsoft.EntityFrameworkCore;

namespace NotesApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Note> Notes => Set<Note>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Note>(b =>
            {
                b.Property(p => p.Title).HasMaxLength(200).IsRequired();
                b.Property(p => p.Content).IsRequired();
                b.Property(p => p.Priority).IsRequired();
                b.Property(p => p.CreatedAt).IsRequired();
                b.HasIndex(p => p.CreatedAt);
            });
        }
    }
}
