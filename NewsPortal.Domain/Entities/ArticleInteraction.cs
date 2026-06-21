namespace NewsPortal.Domain.Entities;

public class ArticleInteraction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }

    // Специфичные поля для новостного портала
    public string ArticleTitle { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? AuthorName { get; set; }

    // Тип взаимодействия: ArticleView, Like, Comment
    public string InteractionType { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? CommentText { get; set; }
    public string Severity { get; set; } = "Info";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}