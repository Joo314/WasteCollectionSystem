using Microsoft.AspNetCore.Mvc;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuhtService _authService;

    public AuthController(IAuhtService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
}