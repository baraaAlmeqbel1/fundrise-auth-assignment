using FundRise.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FundRise.Core.Interfaces
{
    public interface ICampaignUpdateService
    {
        Task<List<CampaignUpdateDto>> GetByCampaignAsync(int campaignId);
        Task<CampaignUpdateDto> CreateAsync(int campaignId, int ownerId, CreateCampaignUpdateDto dto);
    }
}
