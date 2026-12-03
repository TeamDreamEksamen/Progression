using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

//Model som repræsenterer et fitness Mål som medlemmer kan registrere
public class Mål
{
   
    public Guid MålId { get; set; }
    public string Beskrivelse { get; set; }
    public MålStatus Status { get; set; }
    public DateTime OprettetDato { get; set; }
}