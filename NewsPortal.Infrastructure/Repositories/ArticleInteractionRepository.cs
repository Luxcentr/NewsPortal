using Microsoft.EntityFrameworkCore;
using NewsPortal.Application.Interfaces;
using NewsPortal.Domain.Entities;
using NewsPortal.Infrastructure.Persistence;

namespace NewsPortal.Infrastructure.Repositories;

public class ArticleInteractionRepository : IArticleInteractionRepository
{
    private readonly AppDbContext _db;

    public ArticleInteractionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ArticleInteraction> AddAsync(ArticleInteraction entity, CancellationToken ct = default)
    {
        _db.ArticleInteractions.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<IReadOnlyList<ArticleInteraction>> GetAsync(
        int? userId = null,
        string? interactionType = null,
        string? category = null,
        string? authorName = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        // Ограничиваем pageSize
        if (pageSize > 100) pageSize = 100;

        var query = _db.ArticleInteractions
            .AsNoTracking()
            .Include(x => x.User)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(interactionType))
            query = query.Where(x => x.InteractionType == interactionType);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Category == category);

        if (!string.IsNullOrWhiteSpace(authorName))
            query = query.Where(x => x.AuthorName == authorName);

        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value);

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<ArticleInteraction?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.ArticleInteractions
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.ArticleInteractions.FindAsync(new object[] { id }, ct);
        if (entity == null) return false;

        _db.ArticleInteractions.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}