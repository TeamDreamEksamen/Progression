using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

public class TræningsLog
{
    [Required]
    private Guid LogId { get; set; }
    private string Øvelse { get; set; }
    private decimal Vægt { get; set; }
    private DateTime Dato { get; set; }
    private TræningsType Type { get; set; }
}