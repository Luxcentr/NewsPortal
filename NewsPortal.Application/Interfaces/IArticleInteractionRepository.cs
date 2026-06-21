using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Interfaces;

public interface IArticleInteractionRepository
{
    Task<ArticleInteraction> AddAsync(ArticleInteraction entity, CancellationToken ct = default);
    Task<IReadOnlyList<ArticleInteraction>> GetAsync(
        int? userId = null,
        string? interactionType = null,
        string? category = null,
        string? authorName = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);
    Task<ArticleInteraction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}