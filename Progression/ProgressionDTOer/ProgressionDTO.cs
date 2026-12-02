namespace Progression.ProgressionDTOer;

public record ProgressionDTO(
    Guid ProgressionId,
    Guid MedlemsId,
    List<TræningsLogDTO> TræningsHistorik,
    List<MålDTO> Mål,
    List<PRDto> Udvikling);