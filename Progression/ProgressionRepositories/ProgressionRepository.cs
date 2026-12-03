using MongoDB.Driver;

namespace Progression.ProgressionRepositories;

public class ProgressionRepository : IProgressionRepository
{
    private readonly IMongoCollection<Model.Progression> _progressions;

    public ProgressionRepository(IMongoDatabase database)
    {
        _progressions = database.GetCollection<Model.Progression>("progression");
    }
    
    //Henter en medlems samlede Progression ud fra MedlemsId
    public async Task<Model.Progression?> HentProgressionAsync(Guid medlemsId)
    {
        return await _progressions.Find(p =>  p.MedlemsId == medlemsId).FirstOrDefaultAsync();
    }
    
    //Opretter en progression
    public async Task OpretProgressionAsync(Model.Progression progression)
    {
        await _progressions.InsertOneAsync(progression);
    }

    //Opdaterer en progression
    public async Task OpdaterProgressionAsync(Model.Progression progression)
    {
       var filter = Builders<Model.Progression>.Filter.Eq(p =>  p.MedlemsId, progression.MedlemsId);
       await _progressions.ReplaceOneAsync(filter, progression);
    }
}