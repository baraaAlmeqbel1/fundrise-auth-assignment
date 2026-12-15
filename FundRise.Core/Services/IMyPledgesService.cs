using FundRise.Core.DTOs;

namespace FundRise.Core.Services;

public interface IMyPledgesService
{
    Task<List<MyPledgeDto>> GetMyPledgesAsync(int backerId);

    Task<byte[]> GetReceiptAsync(int pledgeId, int userId);
}