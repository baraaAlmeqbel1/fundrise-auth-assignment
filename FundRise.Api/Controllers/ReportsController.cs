
using FundRise.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/admin/reports")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("campaigns")]
        public async Task<IActionResult> ExportCampaignsReport(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            if (from > to)
                return BadRequest(new
                {
                    message = "'from' must be before 'to'."
                });

            var pdfBytes = await _reportService
                .GenerateFinancialReportPdfAsync(from, to);

            return File(
                pdfBytes,
                "application/pdf",
                $"fundrise-report-{from:yyyyMMdd}-{to:yyyyMMdd}.pdf"
            );
        }

        [HttpGet("campaigns/excel")]
        public async Task<IActionResult> ExportCampaignsExcel(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            if (from > to)
                return BadRequest(new
                {
                    message = "'from' must be before 'to'."
                });

            var excelBytes = await _reportService
                .GenerateFinancialReportExcelAsync(from, to);

            return File(
                excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"fundrise-report-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx"
            );
        }
    }
}