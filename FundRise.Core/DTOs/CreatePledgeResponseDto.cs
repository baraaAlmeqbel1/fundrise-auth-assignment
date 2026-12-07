namespace FundRise.Core.DTOs
{
    public class CreatePledgeResponseDto
    {
        public int PledgeId { get; set; }
        public string Status { get; set; } = "Pending";
        public string ApprovalUrl { get; set; } = null!;
    }
}