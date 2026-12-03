using Progression.Model;

namespace Progression.ProgressionDTOer;

public record TræningsLogDTO(
    Guid LogId,
    string Øvelse,
    decimal Vægt,
    int Repetitioner,
    DateTime Dato,
    TræningsType Type);