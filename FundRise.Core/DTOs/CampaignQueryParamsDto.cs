using Microsoft.AspNetCore.Mvc;

namespace FundRise.Core.DTOs
{
    public class CampaignQueryParamsDto
    {

        [FromQuery(Name = "page")]
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
            public string? SearchTerm { get; set; }
            public string? Search
            {
                get => SearchTerm;
                set => SearchTerm = value;
            }
            public int? CategoryId { get; set; }
            public string? Status { get; set; }
            public bool EndingSoon { get; set; } = false;
            public string? SortBy { get; set; } = "newest";
    }
 }