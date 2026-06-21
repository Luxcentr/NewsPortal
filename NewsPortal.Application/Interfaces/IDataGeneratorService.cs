namespace NewsPortal.Application.Interfaces;

public interface IDataGeneratorService
{
    Task<int> GenerateAsync(int count, int userId, CancellationToken ct = default);
}