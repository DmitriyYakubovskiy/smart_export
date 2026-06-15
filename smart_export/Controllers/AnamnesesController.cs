using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using smart_export.Models.Requests;
using smart_export.Services;

namespace smart_export.Controllers;

[ApiController]
[Route("api/anamneses")]
[Authorize(Roles = "Admin,Director,User")]
public class AnamnesesController : ControllerBase
{
    private readonly AnamnesisQueryService _queryService;

    public AnamnesesController(AnamnesisQueryService queryService)
    {
        _queryService = queryService;
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search(AnamnesisFilterRequest filter)
    {
        var result = await _queryService.GetPagedAsync(filter);
        return Ok(result);
    }

    [HttpPost("{id:long}/approve")]
    public async Task<IActionResult> Approve(long id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var approved = await _queryService.ApproveAsync(id, userId, cancellationToken);

        return approved
            ? Ok(new { message = "Анамнез одобрен." })
            : NotFound(new { message = "Анамнез не найден." });
    }
}
