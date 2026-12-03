using Progression.Model;

namespace Progression.ProgressionDTOer;

public record MålDTO(
    Guid MålId,
    string Beskrivelse,
    MålStatus Status,
    DateTime OprettelsesDato);