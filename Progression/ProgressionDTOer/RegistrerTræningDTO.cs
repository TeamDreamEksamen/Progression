using Progression.Model;

namespace Progression.ProgressionDTOer;

public record RegistrerTræningDTO(
    string Øvelse,
    decimal Vægt,
    int Gentagelser,
    int Sæt,
    DateTime Dato,
    TræningsType Type);