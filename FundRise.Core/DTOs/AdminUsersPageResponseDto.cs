
namespace FundRise.Core.DTOs
{
    public class AdminUsersPageResponseDto
    {
        public List<AdminUserResponseDto> Items { get; set; } = new();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}