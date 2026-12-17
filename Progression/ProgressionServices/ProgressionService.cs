using Progression.MessageEvents;
using Progression.MessageProducer;
using Progression.ProgressionDTOer;
using Progression.Model;
using Progression.ProgressionRepositories;

namespace Progression.ProgressionServices;


public class ProgressionService : IProgressionService
{
   
    private readonly IProgressionRepository _progressions;
    private readonly IRabbitMQProducer _producer;

    public ProgressionService(IProgressionRepository progressions,  IRabbitMQProducer producer)
    {
        _progressions = progressions;
        _producer = producer;
    }
    
    
    //Henter alle træningslogs for et medlem. Returnerer en tom liste, hvis medlemmet ikke har nogle progressions
    public async Task<IEnumerable<TræningsLogDTO>> HentAlleLogsAsync(Guid medlemsId)
    {
        var progression = await _progressions.HentProgressionAsync(medlemsId);
        if (progression == null)
        {
            return Enumerable.Empty<TræningsLogDTO>();
        }
        return progression.TræningsHistorik.Select(TilDto);
    }
    
    //Tilføjer en træningslog og opretter medlemmets progression, hvis det er første gang.
    public async Task<TræningsLogDTO> OpretTræningsLogAsync(Guid medlemsId, RegistrerTræningDTO dto)
    {
        var progression = await _progressions.HentProgressionAsync(medlemsId);
        
        var nytMedlem = progression == null;
        if (progression == null)
        {
            progression = new Model.Progression()
            {
                ProgressionsId = Guid.NewGuid(),
                MedlemsId = medlemsId,
            };
        }

        var log = new TræningsLog()
        {
            LogId = Guid.NewGuid(),
            Øvelse = dto.Øvelse,
            Vægt = dto.Vægt,
            Gentagelser = dto.Gentagelser,
            Sæt = dto.Sæt,
            Dato = dto.Dato,
            Type = dto.Type
        };
        progression.TræningsHistorik.Add(log);
        
        OpdaterPr(progression, log);

        if (nytMedlem)
            await _progressions.OpretProgressionAsync(progression);
        else
            await _progressions.OpdaterProgressionAsync(progression);

        await _producer.PublishAsync(new TræningsLogOprettet(log.LogId, medlemsId, log.Dato), "progression-events", "progression.TræningsLogOprettet");

        return TilDto(log);
        
    }
    
    //Hjælpe metode som opdaterer PR automatisk, hvis en log har højere vægt en forrige PR
    private static void OpdaterPr(Model.Progression progression, TræningsLog log)
    {
        var bedste = progression.Udvikling
            .Where(p => p.Øvelse == log.Øvelse)
            .OrderByDescending(p => p.Vægt)
            .FirstOrDefault();

        if (bedste == null || log.Vægt > bedste.Vægt)
        {
            progression.Udvikling.Add(new PR
            {
                Øvelse = log.Øvelse,
                Vægt = log.Vægt,
                Dato = log.Dato
            });
        }
    }

    //Ændrer en eksisterende træningslog. Returnerer null, hvis progressionen eller loggen ikke findes
    public async Task<TræningsLogDTO?> OpdaterTræningslogAsync(Guid logId, Guid medlemsId, RegistrerTræningDTO dto)
    {
        var progression = await _progressions.HentProgressionAsync(medlemsId);
        var log = progression?.TræningsHistorik.FirstOrDefault(l => l.LogId == logId);
        if (progression == null || log == null) return null;

        log.Øvelse = dto.Øvelse;
        log.Vægt = dto.Vægt;
        log.Gentagelser = dto.Gentagelser;
        log.Sæt = dto.Sæt;
        log.Dato = dto.Dato;
        log.Type = dto.Type;

        await _progressions.OpdaterProgressionAsync(progression);
        return TilDto(log);
    }
    
    //Omdanner en TræningsLog (databasemodel) til en TræningsLogDTO
    private static TræningsLogDTO TilDto(TræningsLog l) => new TræningsLogDTO(
        LogId: l.LogId,
        Øvelse: l.Øvelse,
        Vægt: l.Vægt,
        Gentagelser: l.Gentagelser,
        Sæt: l.Sæt,
        Dato: l.Dato,
        Type: l.Type
    );
    
}