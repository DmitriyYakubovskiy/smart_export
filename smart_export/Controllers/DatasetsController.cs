using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using smart_export.Models.Requests;
using smart_export.Services;

namespace smart_export.Controllers;

[ApiController]
[Route("api/datasets")]
[Authorize(Roles = "Admin,Director,User")]
public class DatasetsController : ControllerBase
{
    private readonly DatasetHistoryService _datasetHistoryService;

    public DatasetsController(DatasetHistoryService datasetHistoryService)
    {
        _datasetHistoryService = datasetHistoryService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDatasetRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _datasetHistoryService.CreateAsync(request, userId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                message = "Ошибка сохранения датасета.",
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetHistory()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _datasetHistoryService.GetHistoryAsync(userId, CanAccessAllDatasets());
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetDetails(long id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _datasetHistoryService.GetDetailsAsync(id, userId, CanAccessAllDatasets());

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    [HttpGet("{id:long}/preview")]
    public async Task<IActionResult> GetPreview(
        long id,
        [FromQuery] int take = 25,
        CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _datasetHistoryService.GetPreviewAsync(
                id,
                userId,
                CanAccessAllDatasets(),
                take,
                cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:long}/exports")]
    public async Task<IActionResult> CreateExport(long id, CreateDatasetExportRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _datasetHistoryService.EnqueueExportAsync(
                id,
                request.Format,
                userId,
                CanAccessAllDatasets());

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:long}/exports/{exportJobId:long}/download")]
    public async Task<IActionResult> DownloadExport(
        long id,
        long exportJobId,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _datasetHistoryService.GetExportFileAsync(
                id,
                exportJobId,
                userId,
                CanAccessAllDatasets(),
                cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    private bool CanAccessAllDatasets()
    {
        return User.IsInRole("Admin") || User.IsInRole("Director");
    }
}
