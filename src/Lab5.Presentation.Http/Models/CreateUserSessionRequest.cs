namespace Lab5.Presentation.Http.Models;

public record CreateUserSessionRequest(Guid AccountId, string Pin);