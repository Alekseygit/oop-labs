namespace Lab5.Application.Contracts;

public record CreateUserSessionRequest(Guid AccountId, string Pin);