using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelPlatform.Application.DTOs.Auth;
using TravelPlatform.Application.Interfaces;

namespace TravelPlatform.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public UsersController(IUserService userService, IAuthService authService)
    {
        _userService = userService;
        _authService = authService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _userService.GetProfileAsync(GetUserId());
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var result = await _userService.UpdateProfileAsync(GetUserId(), request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("me/change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var result = await _userService.ChangePasswordAsync(GetUserId(), request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("me/deactivate")]
    public async Task<IActionResult> Deactivate()
    {
        var result = await _userService.DeactivateAccountAsync(GetUserId());
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteAccount()
    {
        var result = await _userService.DeleteAccountAsync(GetUserId());
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // --- Social identity management ---

    [HttpGet("me/providers")]
    public async Task<IActionResult> GetLinkedProviders()
    {
        var result = await _authService.GetLinkedProvidersAsync(GetUserId());
        return Ok(result);
    }

    [HttpPost("me/google/link")]
    public async Task<IActionResult> LinkGoogle([FromBody] GoogleExchangeRequest request)
    {
        var result = await _authService.GoogleLinkAsync(GetUserId(), request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("me/google/unlink")]
    public async Task<IActionResult> UnlinkGoogle()
    {
        var result = await _authService.GoogleUnlinkAsync(GetUserId());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
