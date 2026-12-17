using Microsoft.AspNetCore.Mvc;
using Progression.ProgressionDTOer;
using Progression.ProgressionServices;
using Microsoft.AspNetCore.Authorization;

namespace Progression.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class ProgressionController : ControllerBase
{
    private readonly IProgressionService _progressionService;
    private readonly ILogger<ProgressionController> _logger;

    public ProgressionController(IProgressionService progressionService, ILogger<ProgressionController> logger)
    {
        _progressionService = progressionService;
        _logger = logger;
        
        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddr = ips.First().MapToIPv4().ToString();
        _logger.LogInformation(1, $"ProgressionMicroService svarer fra: {ipAddr}");
    }

    //Henter alle træningslogs for et medlem. Giver en tom liste, hvis medlemmet ikke har nogle logs
    [HttpGet("{medlemsId:guid}/logs")]
    public async Task<IActionResult> HentAlleLogs(Guid medlemsId)
    {
        var logs = await _progressionService.HentAlleLogsAsync(medlemsId);
        _logger.LogInformation(1, $"Henter alle logs for medlemsId: {medlemsId}");
        return Ok(logs);
    }

    //Registrerer en ny træning for et medlem
    [HttpPost("{medlemsId:guid}/logs")]
    public async Task<IActionResult> OpretLogs(Guid medlemsId, RegistrerTræningDTO dto)
    {
        var log = await _progressionService.OpretTræningsLogAsync(medlemsId, dto);
        _logger.LogInformation($"Trænings log oprettet for medlem: {medlemsId}");
        return Created($"Progression/{medlemsId}/logs/{log.LogId}", log);
    }

    //Opdaterer en eksisterende træningslog. Giver 404, hvis loggen ikke findes
    [HttpPut("{medlemsId:guid}/logs/{logId:guid}")]
    public async Task<ActionResult<TræningsLogDTO>> Opdater(Guid medlemsId, Guid logId, RegistrerTræningDTO dto)
    {
        var log = await _progressionService.OpdaterTræningslogAsync(logId, medlemsId, dto);
        if (log == null)
        {
            _logger.LogWarning(
                "Log med Id: {LogId} blev ikke fundet", logId);

            return NotFound();
        }
        _logger.LogInformation($"Log: {log.LogId} opdateret af medlem: {medlemsId}");
        return Ok(log);
    }
    
    
}