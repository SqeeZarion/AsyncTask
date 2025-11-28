using AsyncTask.Domain;
using Microsoft.EntityFrameworkCore;
namespace AsyncTask.Infrastructure;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskEntity>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Url)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasConversion<int>();

            entity.Property(x => x.HttpStatusCode);
            entity.Property(x => x.Length);
            entity.Property(x => x.DurationMs);
            entity.Property(x => x.CompletedAt);
            entity.Property(x => x.ErrorMessage);
        });
    }
}