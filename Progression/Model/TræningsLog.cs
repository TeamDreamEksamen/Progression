using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

//Repræsenterer en log som et medlem kan oprette
public class TræningsLog
{
    [Required]
    private Guid LogId { get; set; }
    private string Øvelse { get; set; }
    private decimal Vægt { get; set; }
    private DateTime Dato { get; set; }
    private TræningsType Type { get; set; }
}