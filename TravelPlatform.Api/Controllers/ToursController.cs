using Microsoft.AspNetCore.Mvc;
using TravelPlatform.Application.DTOs.Tours;
using TravelPlatform.Application.Interfaces;

namespace TravelPlatform.Api.Controllers;

[ApiController]
[Route("api/v1/tours")]
public class ToursController : ControllerBase
{
    private readonly ITourService _tourService;

    public ToursController(ITourService tourService)
    {
        _tourService = tourService;
    }

    /// <summary>List tours with search, filter &amp; pagination.</summary>
    [HttpGet]
    public async Task<IActionResult> GetTours([FromQuery] TourFilterRequest filter)
    {
        var result = await _tourService.GetToursAsync(filter);
        return Ok(result);
    }

    /// <summary>Get tour detail by slug.</summary>
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetTourBySlug(string slug)
    {
        // Try slug first; if it looks like an int, fall back to id
        if (int.TryParse(slug, out var id))
        {
            var byId = await _tourService.GetTourByIdAsync(id);
            return byId.Success ? Ok(byId) : NotFound(byId);
        }

        var result = await _tourService.GetTourBySlugAsync(slug);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Get recommended tours.</summary>
    [HttpGet("recommended")]
    public async Task<IActionResult> GetRecommended([FromQuery] int count = 6)
    {
        var result = await _tourService.GetRecommendedToursAsync(count);
        return Ok(result);
    }

    /// <summary>Get similar tours for a given tour.</summary>
    [HttpGet("{id:int}/similar")]
    public async Task<IActionResult> GetSimilar(int id, [FromQuery] int count = 4)
    {
        var result = await _tourService.GetSimilarToursAsync(id, count);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Check availability for a tour schedule.</summary>
    [HttpPost("{id:int}/check-availability")]
    public async Task<IActionResult> CheckAvailability(int id, [FromBody] CheckAvailabilityRequest request)
    {
        var result = await _tourService.CheckAvailabilityAsync(id, request);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
