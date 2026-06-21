using NewsPortal.Application.DTOs;

namespace NewsPortal.Application.Interfaces;

public interface IArticleInteractionService
{
    Task<ArticleInteractionDto> CreateAsync(CreateArticleInteractionRequest request, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<ArticleInteractionDto>> GetAsync(ArticleInteractionFilter filter, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}