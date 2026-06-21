namespace NewsPortal.Application.DTOs;

public record ArticleInteractionDto(
    int Id,
    int UserId,
    string UserName,
    string ArticleTitle,
    string? Category,
    string? AuthorName,
    string InteractionType,
    string? Source,
    string? CommentText,
    string Severity,
    DateTime CreatedAt);