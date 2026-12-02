using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

//Model som repræsenterer et fitness Mål som medlemmer kan registrere
public class Mål
{
    [Required]
    private Guid MålId { get; set; }
    private string Beskrivelse { get; set; }
    private MålStatus Status { get; set; }
    private DateTime OprettetDato { get; set; }
}