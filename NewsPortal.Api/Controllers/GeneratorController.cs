using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Application.Interfaces;
using System.Security.Claims;

namespace NewsPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class GeneratorController : ControllerBase
{
    private readonly IDataGeneratorService _generator;

    public GeneratorController(IDataGeneratorService generator)
    {
        _generator = generator;
    }

    [HttpPost("interactions")]
    public async Task<ActionResult> Generate([FromQuery] int count = 100)
    {
        if (count < 1 || count > 1000)
            return BadRequest("Count must be between 1 and 1000");

        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var generated = await _generator.GenerateAsync(count, userId);
        return Ok(new { generated, message = $"{generated} interactions created" });
    }
}