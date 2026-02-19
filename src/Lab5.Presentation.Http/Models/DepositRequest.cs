namespace Lab5.Presentation.Http.Models;

public record DepositRequest(Guid AccountId, int Amount);