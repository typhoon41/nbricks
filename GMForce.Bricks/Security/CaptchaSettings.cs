namespace GMForce.Bricks.Security;

public record CaptchaSettings
{
    public string ClientKey { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    /// <summary>Sent as the Referer header, for API keys restricted to the site's HTTP referrer.</summary>
    public Uri? Referrer { get; set; }
}
