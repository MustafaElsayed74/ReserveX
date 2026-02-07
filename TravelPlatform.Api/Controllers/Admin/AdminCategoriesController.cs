using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelPlatform.Application.DTOs.Common;
using TravelPlatform.Domain.Entities;
using TravelPlatform.Infrastructure.Data;

namespace TravelPlatform.Api.Controllers.Admin;

[ApiController]
[Route("api/v1/admin/categories")]
[Authorize(Roles = "Admin")]
public class AdminCategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminCategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
            return NotFound(ApiResponses.Fail("NOT_FOUND", "Category not found."));

        if (request.Title is not null) category.Title = request.Title;
        if (request.Description is not null) category.Description = request.Description;
        if (request.ImageUrl is not null) category.ImageUrl = request.ImageUrl;

        await _db.SaveChangesAsync();
        return Ok(ApiResponses.Ok(category));
    }
}

public record UpdateCategoryRequest(string? Title, string? Description, string? ImageUrl);
