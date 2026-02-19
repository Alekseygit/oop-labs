namespace Lab5.Application.Contracts.Models;

public sealed record HistoryDto(IReadOnlyCollection<OperationDto> Operations);