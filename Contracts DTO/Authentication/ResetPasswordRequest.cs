namespace SurveyBasket.Api.Contracts.Authentication;

public record ResetPasswordRequest(
    string Email,
    string OTP,
    string NewPassword
);