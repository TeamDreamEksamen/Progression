using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

public class Mål
{
    [Required]
    private Guid MålId { get; set; }
    private string Beskrivelse { get; set; }
    private MålStatus Status { get; set; }
    private DateTime OprettetDato { get; set; }
}