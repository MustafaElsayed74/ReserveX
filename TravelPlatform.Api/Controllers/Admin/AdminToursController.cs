using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelPlatform.Application.DTOs.Tours;
using TravelPlatform.Application.Interfaces;

namespace TravelPlatform.Api.Controllers.Admin;

[ApiController]
[Route("api/v1/admin/tours")]
[Authorize(Roles = "Admin")]
public class AdminToursController : ControllerBase
{
    private readonly ITourService _tourService;

    public AdminToursController(ITourService tourService)
    {
        _tourService = tourService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Create a new tour.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTourRequest request)
    {
        var result = await _tourService.CreateTourAsync(request, GetUserId());
        return result.Success ? CreatedAtAction("GetTourBySlug", "Tours", new { slug = result.Data!.Slug }, result) : BadRequest(result);
    }

    /// <summary>Update an existing tour.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTourRequest request)
    {
        var result = await _tourService.UpdateTourAsync(id, request, GetUserId());
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Delete a tour.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tourService.DeleteTourAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Toggle publish status.</summary>
    [HttpPatch("{id:int}/toggle-publish")]
    public async Task<IActionResult> TogglePublish(int id)
    {
        var result = await _tourService.TogglePublishAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Get tour by id (admin — includes unpublished).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _tourService.GetTourByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
