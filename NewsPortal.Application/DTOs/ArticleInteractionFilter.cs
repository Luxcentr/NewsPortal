namespace NewsPortal.Application.DTOs;

public class ArticleInteractionFilter
{
    public int? UserId { get; set; }
    public string? InteractionType { get; set; }
    public string? Category { get; set; }
    public string? AuthorName { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}