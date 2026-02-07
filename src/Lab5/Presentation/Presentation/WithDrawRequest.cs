namespace Lab5.Presentation;

public record WithdrawRequest(Guid SessionKey, int Amount);