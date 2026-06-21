using Microsoft.EntityFrameworkCore;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<ArticleInteraction> ArticleInteractions => Set<ArticleInteraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Уникальность логина
        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.UserName)
            .IsUnique();

        // Уникальность названия роли
        modelBuilder.Entity<Role>()
            .HasIndex(x => x.Name)
            .IsUnique();

        // Ограничение длины комментария
        modelBuilder.Entity<ArticleInteraction>()
            .Property(x => x.CommentText)
            .HasMaxLength(1000);

        // Связь: User -> Interactions
        modelBuilder.Entity<ArticleInteraction>()
            .HasOne(x => x.User)
            .WithMany(x => x.Interactions)
            .HasForeignKey(x => x.UserId);
    }
}