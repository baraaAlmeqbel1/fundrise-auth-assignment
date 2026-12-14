using FundRise.Core.DTOs;

namespace FundRise.Core.Services
{
    public interface IPledgeService
    {
        Task<CreatePledgeResponseDto> CreatePledgeAsync(
            int campaignId, int backerId, CreatePledgeDto dto);
    }
}