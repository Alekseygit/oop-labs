namespace Lab5.Application.Contracts;

public record DepositRequest(Guid SessionKey, int Amount);