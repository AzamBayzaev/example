namespace BazzarOn.Api.Models;

public record ConfirmEmailChangeRequest(string NewEmail, string Code);