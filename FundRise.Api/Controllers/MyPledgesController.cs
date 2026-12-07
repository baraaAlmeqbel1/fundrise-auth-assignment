using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api/pledges")]
[Authorize]
public class MyPledgesController : ControllerBase
{
    private readonly IMyPledgesService _service;

    public MyPledgesController(IMyPledgesService service)
    {
        _service = service;
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<MyPledgeDto>>> GetMyPledges()
    {
        var pledges = await _service.GetMyPledgesAsync(GetUserId());
        return Ok(pledges);
    }

    [HttpGet("{id:int}/receipt")]
    public async Task<IActionResult> GetReceipt(int id)
    {
        var pdf = await _service.GetReceiptAsync(id, GetUserId());
        return File(pdf, "application/pdf", $"receipt-{id}.pdf");
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}