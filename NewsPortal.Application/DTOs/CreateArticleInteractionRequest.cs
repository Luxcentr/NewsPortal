namespace NewsPortal.Application.DTOs;

public record CreateArticleInteractionRequest(
    string ArticleTitle,
    string? Category,
    string? AuthorName,
    string InteractionType,
    string? Source,
    string? CommentText,
    string? Severity);