using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriverScheduleController : ControllerBase
{
    private readonly IDriverScheduleService _service;

    public DriverScheduleController(
        IDriverScheduleService service)
    {
        _service = service;
    }

    [Authorize(Roles = "VendorAdmin")]
    [HttpPost]
    public async Task<IActionResult> AddSchedule(
        CreateDriverScheduleDTO dto)
    {
        await _service.AddScheduleAsync(dto);

        return Ok();
    }

    [Authorize(Roles = "VendorAdmin,Driver")]
    [HttpGet]
    public async Task<IActionResult> GetSchedules()
    {
        return Ok(
            await _service.GetSchedulesAsync());
    }
}