using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayoutController : ControllerBase
{
    private readonly IPayoutService _payoutService;
    public PayoutController(IPayoutService payoutService)
    {
        _payoutService = payoutService;
    }

    [HttpGet("payout-summary")]
    [Authorize(Roles = "VendorAdmin")]
    public async Task<IActionResult> GetPayoutSummary()
    {
        var result = await _payoutService.GetPayoutSummaryDTOAsync();
        return Ok(result);
    }

    [HttpPost("generate-payouts")]
    [Authorize(Roles = "VendorAdmin")]
    public async Task<IActionResult> GeneratePayouts()
    {
        await _payoutService.GenerateMonthlyPayoutsAsync();

        return Ok("Payouts Generated Successfully");
    }
}