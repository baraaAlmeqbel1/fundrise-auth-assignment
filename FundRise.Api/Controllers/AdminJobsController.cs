
using FundRise.Infra.Jobs;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api/admin/jobs")]
[Authorize(Roles = "Admin")]
public class AdminJobsController : ControllerBase
{
    private readonly IBackgroundJobClient _backgroundJobClient;

    public AdminJobsController(IBackgroundJobClient backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    [HttpPost("close-ended-campaigns")]
    public IActionResult TriggerCloseEndedCampaigns()
    {
        var jobId = _backgroundJobClient.Enqueue<CampaignJobs>(
            job => job.CloseEndedCampaignsAsync());

        return Accepted(new
        {
            message = "Close-ended campaigns job queued successfully.",
            jobId
        });
    }

    [HttpPost("notify-ending-soon")]
    public IActionResult TriggerNotifyEndingSoon()
    {
        var jobId = _backgroundJobClient.Enqueue<CampaignJobs>(
            job => job.NotifyCampaignsEndingSoonAsync());

        return Accepted(new
        {
            message = "Ending-soon notifications job queued successfully.",
            jobId
        });
    }
}