namespace Progression.Model;

//Repræsenterer en personlig rekord for et medlem
public class PR
{
    public string Øvelse { get; set; } = string.Empty;
    public decimal Vægt { get; set; }
    public DateTime Dato { get; set; }
}