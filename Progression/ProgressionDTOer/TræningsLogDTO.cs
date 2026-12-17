using Progression.Model;

namespace Progression.ProgressionDTOer;

public record TræningsLogDTO(
    Guid LogId,
    string Øvelse,
    decimal Vægt,
    int Gentagelser,
    int Sæt,
    DateTime Dato,
    TræningsType Type);