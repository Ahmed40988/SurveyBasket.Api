namespace SurveyBasket.Api.Contracts.Authentication;

public record ConfirmEmailRequest(
    string email,
    string OTP
);