using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "VendorAdmin")]
public class VendorController : ControllerBase
{
    private readonly IVendorService _vendorService;
    private readonly IPayoutService _payoutService;

    public VendorController(
        IVendorService vendorService,
        IPayoutService payoutService)
    {
        _vendorService = vendorService;
        _payoutService = payoutService;
    }

    [HttpGet("requests/pending")]
    public async Task<IActionResult> GetPendingRequests()
    {
        var vendor = await GetCurrentVendorAsync();
        if (vendor == null)
            return NotFound("Vendor not found");

        var requests = await _vendorService.GetPendingRequestsAsync(vendor.Id);

        return Ok(requests);
    }

    [HttpGet("drivers")]
    public async Task<IActionResult> GetDrivers()
    {
        return Ok(await _vendorService.GetDriversAsync());
    }

    [HttpPost("assign-driver/{requestId}")]
    public async Task<IActionResult> AssignDriver(Guid requestId, [FromBody] AssignDriverDTO dto)
    {
        await _vendorService.AssignDriverAsync(requestId, dto.DriverId);
        return Ok("Driver assigned successfully");
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        var vendor = await GetCurrentVendorAsync();
        if (vendor == null)
            return NotFound("Vendor not found");

        var transactions = await _vendorService.GetTransactionsAsync(vendor.Id);
        return Ok(transactions);
    }

    [HttpGet("payout-summary")]
    public async Task<IActionResult> GetPayoutSummary()
    {
        var vendor = await GetCurrentVendorAsync();
        if (vendor == null)
            return NotFound("Vendor not found");

        var summary = await _payoutService.GetPayoutSummaryDTOAsync(vendor.Id);
        return Ok(summary);
    }

    [HttpGet("assigned-requests")]
    public async Task<IActionResult> GetAssignedRequests()
    {
        var requests = await _vendorService.GetAssignedRequestsAsync();
        return Ok(requests);
    }

    [HttpPost("accept-request/{requestId}")]
    public async Task<IActionResult> AcceptRequest(Guid requestId)
    {
        // The vendor comes from the token, so a vendor cannot accept for another vendor
        var vendor = await GetCurrentVendorAsync();
        if (vendor == null)
            return NotFound("Vendor not found");

        await _vendorService.AcceptRequestAsync(requestId, vendor.Id);
        return Ok("Request accepted successfully");
    }

    private async Task<WasteCollection.Domain.Entities.Vendor?> GetCurrentVendorAsync()
    {
        var userId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        return await _vendorService.GetVendorByUserIdAsync(userId);
    }
}