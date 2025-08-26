using Microsoft.AspNetCore.Mvc;
using RiskScoringService.Models;
using RiskScoringService.Services;

namespace RiskScoringService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RiskScoreController(RiskScoreService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(service.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var score = service.Get(id);
        return score is null ? NotFound() : Ok(score);
    }

    [HttpPost]
    public IActionResult Create(RiskScore score)
    {
        service.Add(score);
        return CreatedAtAction(nameof(Get), new { id = score.Id }, score);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, RiskScore score)
    {
        return service.Update(id, score) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return service.Delete(id) ? NoContent() : NotFound();
    }
}
