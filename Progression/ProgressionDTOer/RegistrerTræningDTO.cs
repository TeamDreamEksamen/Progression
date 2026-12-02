using Progression.Model;

namespace Progression.ProgressionDTOer;

public record RegistrerTræningDTO(
    string Øvelse,
    decimal Vægt,
    int Repitioner,
    DateTime Dato,
    List<TræningsType> Type);