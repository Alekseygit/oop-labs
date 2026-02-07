namespace Lab5.Presentation;

public record CreateAccountRequest(Guid SessionKey, string AccountNumber, string Pin, int InitialBalance);