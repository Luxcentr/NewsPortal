namespace NewsPortal.Application.DTOs;

public class AnalyticsSummaryDto
{
    public int TotalInteractions { get; set; }
    public int UniqueUsers { get; set; }
    public int Errors { get; set; }
    public List<TopCategoryDto> TopCategories { get; set; } = new();
    public List<TopAuthorDto> TopAuthors { get; set; } = new();
    public List<InteractionTypeCountDto> InteractionTypes { get; set; } = new();
}

public class TopCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TopAuthorDto
{
    public string AuthorName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class InteractionTypeCountDto
{
    public string Type { get; set; } = string.Empty;
    public int Count { get; set; }
}