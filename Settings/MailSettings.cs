namespace SurveyBasket.Api.Settings;

public class MailSettings
{
    public string Mail { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
}

public class MailSettings2
{
    public string Email { get; set; }
    public string Host { get; set; }
    public string AppPassword { get; set; }
    public int Port { get; set; }
    public bool SSL { get; set; }
    public bool IsBodyHtml { get; set; }
}

