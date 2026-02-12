namespace Lab5.Application.Contracts;

public record WithdrawRequest(Guid SessionKey, int Amount);