using Microsoft.Extensions.Logging;
using NewsPortal.Application.DTOs;
using NewsPortal.Application.Interfaces;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Services;

public class ArticleInteractionService : IArticleInteractionService
{
    private readonly IArticleInteractionRepository _repository;
    private readonly ILogger<ArticleInteractionService> _logger;

    public ArticleInteractionService(IArticleInteractionRepository repository, ILogger<ArticleInteractionService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ArticleInteractionDto> CreateAsync(CreateArticleInteractionRequest request, int userId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ArticleTitle))
            throw new ArgumentException("Название статьи обязательно.");

        if (string.IsNullOrWhiteSpace(request.InteractionType))
            throw new ArgumentException("Тип взаимодействия обязателен.");

        var validTypes = new[] { "ArticleView", "Like", "Comment" };
        if (!validTypes.Contains(request.InteractionType))
            throw new ArgumentException($"Тип должен быть: {string.Join(", ", validTypes)}");

        if (request.InteractionType == "Comment" && string.IsNullOrWhiteSpace(request.CommentText))
            throw new ArgumentException("Для комментария текст обязателен.");

        var entity = new ArticleInteraction
        {
            UserId = userId,
            ArticleTitle = request.ArticleTitle,
            Category = request.Category,
            AuthorName = request.AuthorName,
            InteractionType = request.InteractionType,
            Source = request.Source,
            CommentText = request.CommentText,
            Severity = request.Severity ?? "Info",
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _repository.AddAsync(entity, ct);
        _logger.LogInformation("Создано взаимодействие {InteractionType} для статьи {ArticleTitle} пользователем {UserId}",
            saved.InteractionType, saved.ArticleTitle, saved.UserId);

        return ToDto(saved);
    }

    public async Task<IReadOnlyList<ArticleInteractionDto>> GetAsync(ArticleInteractionFilter filter, CancellationToken ct = default)
    {
        var items = await _repository.GetAsync(
            filter.UserId,
            filter.InteractionType,
            filter.Category,
            filter.AuthorName,
            filter.From,
            filter.To,
            filter.Page,
            filter.PageSize,
            ct);

        return items.Select(ToDto).ToList();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        return await _repository.DeleteAsync(id, ct);
    }

    private static ArticleInteractionDto ToDto(ArticleInteraction x)
    {
        return new ArticleInteractionDto(
            x.Id,
            x.UserId,
            x.User?.UserName ?? "unknown",
            x.ArticleTitle,
            x.Category,
            x.AuthorName,
            x.InteractionType,
            x.Source,
            x.CommentText,
            x.Severity,
            x.CreatedAt);
    }
}