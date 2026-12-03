using Microsoft.AspNetCore.Mvc;
using Progression.ProgressionDTOer;
using Progression.ProgressionServices;

namespace Progression.Controllers;


[ApiController]
[Route("[controller]")]
public class ProgressionController : ControllerBase
{
    private readonly IProgressionService _progressionService;

    public ProgressionController(IProgressionService progressionService)
    {
        _progressionService = progressionService;
    }

    //Henter alle træningslogs for et medlem. Giver en tom liste, hvis medlemmet ikke har nogle logs
    [HttpGet("{medlemsId:guid}/logs")]
    public async Task<IActionResult> HentAlleLogs(Guid medlemsId)
    {
        var logs = await _progressionService.HentAlleLogsAsync(medlemsId);
        return Ok(logs);
    }

    //Registrerer en ny træning for et medlem
    [HttpPost("{medlemsId:guid}/logs")]
    public async Task<IActionResult> OpretLogs(Guid medlemsId, RegistrerTræningDTO dto)
    {
        var log = await _progressionService.OpretTræningsLogAsync(medlemsId, dto);
        return Created($"Progression/{medlemsId}/logs/{log.LogId}", log);
    }

    //Opdaterer en eksisterende træningslog. Giver 404, hvis loggen ikke findes
    [HttpPut("{medlemsId:guid}/logs/{logId:guid}")]
    public async Task<ActionResult<TræningsLogDTO>> Opdater(Guid medlemsId, Guid logId, RegistrerTræningDTO dto)
    {
        var log = await _progressionService.OpdaterTræningslogAsync(logId, medlemsId, dto);
        return log == null ? NotFound() : Ok(log);
    }
    
    
}