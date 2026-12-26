using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/requests")]
[Authorize(Roles = "Citizen")]
public class RequestController : ControllerBase
{
    private readonly IRequestService _requestService;

    public RequestController(IRequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRequest(CreateWastePickupRequestDTO dto)
    {
        var citizenId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _requestService.CreateRequestAsync(citizenId, dto);

        return Ok("Request created successfully");
    }

    [HttpGet("waste-types")]
    public async Task<IActionResult> GetWasteTypes()
    {
        return Ok(await _requestService.GetWasteTypesAsync());
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyRequests()
    {
        var citizenId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var result = await _requestService.GetMyRequestsAsync(citizenId);

        return Ok(result);
    }
}