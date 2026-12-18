namespace GMForce.Bricks.Tests.Comparison;

/// <summary>Runs an act that is expected to fail, so a test can compare the failure with its other effects at once.</summary>
internal static class Failure
{
    public static string Of(Action act)
    {
        try
        {
            act();
            return string.Empty;
        }
        catch (Exception exception)
        {
            return exception.GetType().Name;
        }
    }

    public static async Task<string> Of(Func<Task> act)
    {
        try
        {
            await act();
            return string.Empty;
        }
        catch (Exception exception)
        {
            return exception.GetType().Name;
        }
    }
}
