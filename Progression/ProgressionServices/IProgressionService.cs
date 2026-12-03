using Progression.ProgressionDTOer;

namespace Progression.ProgressionServices;
using Model;

public interface IProgressionService
{
    Task<IEnumerable<TræningsLogDTO>> HentAlleLogsAsync(Guid medlemdsId);
    Task<TræningsLogDTO> OpretTræningsLogAsync(Guid medlemsId, RegistrerTræningDTO dto);
    
    Task<TræningsLogDTO?> OpdaterTræningslogAsync(Guid logId, Guid medlemsId, RegistrerTræningDTO dto);
}