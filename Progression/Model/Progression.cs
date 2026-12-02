using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

public class Progression
{
    [Required]
    private Guid ProgressionsId { get; set; }
    [Required]
    private Guid MedlemsId { get; set; }
    public IReadOnlyCollection<TræningsLog> TræningsHistorik { get; }
    public IReadOnlyCollection<Mål> MålOversigt { get; }
    public IReadOnlyCollection<PR> Udvikling { get; }
}