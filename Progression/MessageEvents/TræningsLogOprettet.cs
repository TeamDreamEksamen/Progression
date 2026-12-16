namespace Progression.MessageEvents;

public record TræningsLogOprettet(
    Guid LogId,
    Guid MedlemsId,
    DateTime Tidspunkt,
    string Type = "Progression.Oprettet"
);

 

