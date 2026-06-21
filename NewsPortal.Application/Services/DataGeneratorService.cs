using Microsoft.Extensions.Logging;
using NewsPortal.Application.Interfaces;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Services;

public class DataGeneratorService : IDataGeneratorService
{
    private readonly IArticleInteractionRepository _repository;
    private readonly ILogger<DataGeneratorService> _logger;

    public DataGeneratorService(IArticleInteractionRepository repository, ILogger<DataGeneratorService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<int> GenerateAsync(int count, int userId, CancellationToken ct = default)
    {
        var random = new Random();
        var categories = new[] { "Технологии", "Политика", "Спорт", "Культура", "Наука" };
        var authors = new[] { "Иван Петров", "Мария Сидорова", "Алексей Иванов", "Елена Козлова" };
        var types = new[] { "ArticleView", "Like", "Comment" };
        var sources = new[] { "web", "mobile-app", "api" };

        var generated = 0;
        for (int i = 0; i < count; i++)
        {
            var type = types[random.Next(types.Length)];
            var entity = new ArticleInteraction
            {
                UserId = userId,
                ArticleTitle = $"Статья {i + 1}",
                Category = categories[random.Next(categories.Length)],
                AuthorName = authors[random.Next(authors.Length)],
                InteractionType = type,
                Source = sources[random.Next(sources.Length)],
                CommentText = type == "Comment" ? $"Комментарий {i + 1}" : null,
                Severity = random.Next(10) == 0 ? "Error" : "Info",
                CreatedAt = DateTime.UtcNow.AddMinutes(-random.Next(0, 10080))
            };

            await _repository.AddAsync(entity, ct);
            generated++;
        }

        _logger.LogInformation("Сгенерировано {Count} взаимодействий", generated);
        return generated;
    }
}