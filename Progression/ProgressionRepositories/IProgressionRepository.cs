namespace Progression.ProgressionRepositories;
using Model;

public interface IProgressionRepository
{
   
    Task<Progression?> HentProgressionAsync(Guid medlemsId);
    Task OpretProgressionAsync(Progression progression);
    Task OpdaterProgressionAsync(Progression progression);
}