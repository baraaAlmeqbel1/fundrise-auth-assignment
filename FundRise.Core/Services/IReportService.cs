using FundRise.Core.DTOs.Reports;

namespace FundRise.Core.Services
{
    public interface IReportService
    {
        Task<byte[]> GenerateFinancialReportPdfAsync(DateTime from, DateTime to);
    }
}