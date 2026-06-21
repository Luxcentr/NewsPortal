using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Application.DTOs;
using NewsPortal.Application.Interfaces;
using System.Security.Claims;

namespace NewsPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Все методы требуют авторизации
public class InteractionsController : ControllerBase
{
    private readonly IArticleInteractionService _service;

    public InteractionsController(IArticleInteractionService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous] // GET доступен всем
    public async Task<ActionResult<IReadOnlyList<ArticleInteractionDto>>> Get(
        [FromQuery] ArticleInteractionFilter filter,
        CancellationToken ct)
    {
        var result = await _service.GetAsync(filter, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Operator")] // Только Admin и Operator
    public async Task<ActionResult<ArticleInteractionDto>> Create(
        [FromBody] CreateArticleInteractionRequest request,
        CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var created = await _service.CreateAsync(request, userId, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")] // Только Admin
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _service.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}