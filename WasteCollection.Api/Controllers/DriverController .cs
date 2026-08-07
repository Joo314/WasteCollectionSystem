using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Driver")]
public class DriverController : ControllerBase
{
    private readonly IDriverService _driverService;
    public DriverController(IDriverService driverService)
    {
        _driverService = driverService;
    }

    [HttpPost("complete-pickup/{id}")]
    public async Task<IActionResult> CompletePickup(Guid id)
    {
        await _driverService.CompleteRequestAsync(id);

        return Ok("Request Completed Successfully");
    }

    [HttpGet("schedule")]
    public async Task<IActionResult> GetScheduleAsync()
    {
        var driverId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var result = await _driverService.GetScheduleAsync(driverId);

        return Ok(result);
    }

    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var driverId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var requests = await _driverService.GetMyRequestsAsync(driverId);

        return Ok(requests);
    }
}