namespace Lab5.Application.Contracts;

public record CreateAccountRequest(Guid SessionKey, string AccountNumber, string Pin);