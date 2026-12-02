using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

public class Progression
{
    public Guid ProgressionsId { get; set; }
    public Guid MedlemsId { get; set; }

    public List<TræningsLog> TræningsHistorik { get; set; } = new();
    public List<Mål> Mål { get; set; } = new();
    public List<PR> Udvikling { get; set; } = new();
}