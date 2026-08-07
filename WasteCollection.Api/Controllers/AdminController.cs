using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WasteCollection.BLL.Interfaces;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "VendorAdmin")]
public class AdminController : ControllerBase
{
    private readonly IAdmin_Service _adminService;

    public AdminController(IAdmin_Service adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        var result = await _adminService.GetTransactionsAsync();
        return Ok(result);
    }
}