using FundRise.Core.DTOs;

namespace FundRise.Core.Interfaces
{
    public interface IPledgeService
    {
        Task<CreatePledgeResponseDto> CreatePledgeAsync(
            int campaignId, int backerId, CreatePledgeDto dto);
    }
}