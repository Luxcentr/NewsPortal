namespace NewsPortal.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> GenerateCsvReportAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
}