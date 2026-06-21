using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using NewsPortal.Application.Interfaces;

namespace NewsPortal.Application.Services;

public class ReportService : IReportService
{
    private readonly IArticleInteractionRepository _repository;
    private readonly ILogger<ReportService> _logger;

    public ReportService(IArticleInteractionRepository repository, ILogger<ReportService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<byte[]> GenerateCsvReportAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var data = await _repository.GetAsync(
            from: from,
            to: to,
            page: 1,
            pageSize: 10000,
            ct: ct);

        var sb = new StringBuilder();

        // Заголовки CSV (для новостного портала)
        sb.AppendLine("Id,UserId,UserName,ArticleTitle,Category,AuthorName,InteractionType,Source,CommentText,Severity,CreatedAt");

        foreach (var item in data)
        {
            // Экранируем запятые в тексте
            var articleTitle = EscapeCsv(item.ArticleTitle);
            var category = EscapeCsv(item.Category);
            var authorName = EscapeCsv(item.AuthorName);
            var commentText = EscapeCsv(item.CommentText);
            var source = EscapeCsv(item.Source);

            sb.AppendLine($"{item.Id},{item.UserId},{item.User?.UserName ?? "unknown"},{articleTitle},{category},{authorName},{item.InteractionType},{source},{commentText},{item.Severity},{item.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }

        _logger.LogInformation("Generated CSV report with {Count} rows", data.Count);

        // UTF-8 with BOM для Excel
        var preamble = Encoding.UTF8.GetPreamble();
        var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
        var result = new byte[preamble.Length + csvBytes.Length];
        preamble.CopyTo(result, 0);
        csvBytes.CopyTo(result, preamble.Length);

        return result;
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}