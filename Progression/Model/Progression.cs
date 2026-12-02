using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace Progression.Model;

//Hovedklasse for et medlems progression

public class Progression
{
    [BsonId]
    public Guid ProgressionsId { get; set; }
    public Guid MedlemsId { get; set; }

    public List<TræningsLog> TræningsHistorik { get; set; } = new();
    public List<Mål> Mål { get; set; } = new();
    public List<PR> Udvikling { get; set; } = new();
}