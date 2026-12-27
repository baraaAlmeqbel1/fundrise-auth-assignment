
namespace FundRise.Core.Services
{
    public interface IReportService
    {
        Task<byte[]> GenerateFinancialReportPdfAsync(
            DateTime from,
            DateTime to);

        Task<byte[]> GenerateFinancialReportExcelAsync(
            DateTime from,
            DateTime to);
    }
}