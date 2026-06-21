using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using NewsPortal.Application.DTOs;
using NewsPortal.Application.Interfaces;

namespace NewsPortal.Application.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IArticleInteractionRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(IArticleInteractionRepository repository, IMemoryCache cache, ILogger<AnalyticsService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var cacheKey = $"analytics:{from?.ToString("o")}:{to?.ToString("o")}";

        if (_cache.TryGetValue(cacheKey, out AnalyticsSummaryDto? cached))
        {
            _logger.LogInformation("Analytics returned from cache");
            return cached!;
        }

        // Получаем все данные через репозиторий (без фильтров)
        var allData = await _repository.GetAsync(
            from: from,
            to: to,
            page: 1,
            pageSize: 10000, // Большое число для аналитики
            ct: ct);

        var total = allData.Count;
        var uniqueUsers = allData.Select(x => x.UserId).Distinct().Count();
        var errors = allData.Count(x => x.Severity == "Error");

        var topCategories = allData
            .Where(x => x.Category != null)
            .GroupBy(x => x.Category!)
            .Select(g => new TopCategoryDto { Category = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToList();

        var topAuthors = allData
            .Where(x => x.AuthorName != null)
            .GroupBy(x => x.AuthorName!)
            .Select(g => new TopAuthorDto { AuthorName = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToList();

        var interactionTypes = allData
            .GroupBy(x => x.InteractionType)
            .Select(g => new InteractionTypeCountDto { Type = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        var result = new AnalyticsSummaryDto
        {
            TotalInteractions = total,
            UniqueUsers = uniqueUsers,
            Errors = errors,
            TopCategories = topCategories,
            TopAuthors = topAuthors,
            InteractionTypes = interactionTypes
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));
        _logger.LogInformation("Analytics calculated and cached");

        return result;
    }
}