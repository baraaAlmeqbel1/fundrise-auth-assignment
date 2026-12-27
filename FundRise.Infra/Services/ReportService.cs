
using FundRise.Core.DTOs.Reports;
using FundRise.Core.Enums;
using FundRise.Core.Services;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FundRise.Infra.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> GenerateFinancialReportPdfAsync(
            DateTime from,
            DateTime to)
        {
            var (reportRows, fromUtc, toUtc) =
                await GetReportRowsAsync(from, to);

            return BuildPdf(reportRows, fromUtc, toUtc);
        }

        public async Task<byte[]> GenerateFinancialReportExcelAsync(
            DateTime from,
            DateTime to)
        {
            var (reportRows, fromUtc, toUtc) =
                await GetReportRowsAsync(from, to);

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Campaign Report");

            worksheet.Cell("A1").Value = "FundRise - Financial Report";
            worksheet.Cell("A2").Value =
                $"From: {fromUtc:yyyy-MM-dd} To: {toUtc:yyyy-MM-dd}";

            worksheet.Range("A1:G1").Merge();
            worksheet.Range("A1:G1").Style.Font.Bold = true;
            worksheet.Range("A1:G1").Style.Font.FontSize = 16;

            worksheet.Range("A2:G2").Merge();

            var headers = new[]
            {
                "ID",
                "Campaign",
                "Goal",
                "Raised",
                "Pledges",
                "Refunded",
                "Status"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(4, i + 1).Value = headers[i];
            }

            var headerRange = worksheet.Range(4, 1, 4, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            var rowNumber = 5;

            foreach (var row in reportRows)
            {
                worksheet.Cell(rowNumber, 1).Value = row.CampaignId;
                worksheet.Cell(rowNumber, 2).Value = row.Title;
                worksheet.Cell(rowNumber, 3).Value = row.Goal;
                worksheet.Cell(rowNumber, 4).Value = row.RaisedAmount;
                worksheet.Cell(rowNumber, 5).Value = row.PledgesCount;
                worksheet.Cell(rowNumber, 6).Value = row.RefundedAmount;
                worksheet.Cell(rowNumber, 7).Value = row.FinalStatus;

                rowNumber++;
            }

            if (rowNumber > 5)
            {
                worksheet.Range(5, 3, rowNumber - 1, 4)
                    .Style.NumberFormat.Format = "#,##0.00";

                worksheet.Range(5, 6, rowNumber - 1, 6)
                    .Style.NumberFormat.Format = "#,##0.00";

                var dataRange = worksheet.Range(4, 1, rowNumber - 1, 7);
                dataRange.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;

                worksheet.Range(4, 1, rowNumber - 1, 7)
                    .SetAutoFilter();
            }

            worksheet.Columns().AdjustToContents();
            worksheet.Column(2).Width =
                Math.Min(worksheet.Column(2).Width, 45);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        private async Task<(
            List<CampaignFinancialReportDto> Rows,
            DateTime FromUtc,
            DateTime ToUtc)> GetReportRowsAsync(
                DateTime from,
                DateTime to)
        {
            var fromUtc = DateTime.SpecifyKind(
                from, DateTimeKind.Utc);

            var toUtc = DateTime.SpecifyKind(
                to, DateTimeKind.Utc);

            var campaigns = await _context.Campaigns
                .AsNoTracking()
                .Where(c =>
                    c.CreatedAt >= fromUtc &&
                    c.CreatedAt <= toUtc)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.Goal,
                    c.RaisedAmount,
                    c.Status,
                    c.ClosedAt,
                    PledgesCount = c.Pledges.Count(),
                    RefundedAmount = c.Pledges
                        .Where(p => p.Status == PledgeStatus.Refunded)
                        .Sum(p => (decimal?)p.Amount) ?? 0m
                })
                .ToListAsync();

            var reportRows = campaigns.Select(c =>
                new CampaignFinancialReportDto
                {
                    CampaignId = c.Id,
                    Title = c.Title,
                    Goal = c.Goal,
                    RaisedAmount = c.RaisedAmount,
                    PledgesCount = c.PledgesCount,
                    RefundedAmount = c.RefundedAmount,
                    FinalStatus = c.Status.ToString(),
                    ClosedAt = c.ClosedAt
                }).ToList();

            return (reportRows, fromUtc, toUtc);
        }

        private static byte[] BuildPdf(
            List<CampaignFinancialReportDto> rows,
            DateTime from,
            DateTime to)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text(
                            $"FundRise - Financial Report ({from:yyyy-MM-dd} to {to:yyyy-MM-dd})")
                        .FontSize(16)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);
                                columns.RelativeColumn(3);
                                columns.ConstantColumn(70);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(90);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID").Bold();
                                header.Cell().Element(CellStyle).Text("Campaign").Bold();
                                header.Cell().Element(CellStyle).Text("Goal").Bold();
                                header.Cell().Element(CellStyle).Text("Raised").Bold();
                                header.Cell().Element(CellStyle).Text("Pledges").Bold();
                                header.Cell().Element(CellStyle).Text("Refunded").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();
                            });

                            foreach (var row in rows)
                            {
                                table.Cell().Element(CellStyle)
                                    .Text(row.CampaignId.ToString());
                                table.Cell().Element(CellStyle)
                                    .Text(row.Title ?? "");
                                table.Cell().Element(CellStyle)
                                    .Text($"{row.Goal:F2}");
                                table.Cell().Element(CellStyle)
                                    .Text($"{row.RaisedAmount:F2}");
                                table.Cell().Element(CellStyle)
                                    .Text(row.PledgesCount.ToString());
                                table.Cell().Element(CellStyle)
                                    .Text($"{row.RefundedAmount:F2}");
                                table.Cell().Element(CellStyle)
                                    .Text(row.FinalStatus);
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Generated by FundRise");
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container) =>
                container
                    .BorderBottom(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(4)
                    .PaddingHorizontal(2);
        }
    }
}