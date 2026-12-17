using System.ComponentModel.DataAnnotations;

namespace Progression.Model;

//Repræsenterer en log som et medlem kan oprette
public class TræningsLog
{
    public Guid LogId { get; set; }
    public string Øvelse { get; set; } = string.Empty;
    public decimal Vægt { get; set; }
    public int Gentagelser { get; set; }
    public int Sæt { get; set; }
    public DateTime Dato { get; set; }
    public TræningsType Type { get; set; }
    
}