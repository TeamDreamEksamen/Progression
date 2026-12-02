using Progression.Model;

namespace Progression.ProgressionDTOer;

public record TræningsLogDTO(
    Guid LogId,
    string Øvelse,
    decimal Vægt,
    int Repitioner,
    DateTime Dato,
    List<TræningsType> Type);