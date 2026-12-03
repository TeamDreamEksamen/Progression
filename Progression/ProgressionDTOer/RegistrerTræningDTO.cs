using Progression.Model;

namespace Progression.ProgressionDTOer;

public record RegistrerTræningDTO(
    string Øvelse,
    decimal Vægt,
    int Repetitioner,
    DateTime Dato,
    TræningsType Type);