namespace Lab5.Presentation.Http.Models;

public record WithdrawRequest(Guid SessionKey, int Amount);