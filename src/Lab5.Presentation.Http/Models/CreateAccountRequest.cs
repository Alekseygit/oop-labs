namespace Lab5.Presentation.Http.Models;

public record CreateAccountRequest(Guid SessionKey, string Pin);