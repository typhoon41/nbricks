namespace GMForce.Bricks.Tests.Arrangement.Codebooks;

internal static class CaptchaHeaders
{
    internal static Dictionary<string, string> Complete => new() { ["Captcha"] = "token", ["CaptchaAction"] = "booking" };
    internal static Dictionary<string, string> None => [];
    internal static Dictionary<string, string> TokenOnly => new() { ["Captcha"] = "token" };
    internal static Dictionary<string, string> ActionOnly => new() { ["CaptchaAction"] = "booking" };
}
