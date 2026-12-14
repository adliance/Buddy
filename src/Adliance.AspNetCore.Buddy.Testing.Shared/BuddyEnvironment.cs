namespace Adliance.AspNetCore.Buddy.Testing.Shared;

/// <summary>
/// Information about the environment the tests are running in.
/// </summary>
public static class BuddyEnvironment
{
    /// <summary>
    /// <c>true</c> if the tests run on an Azure DevOps Pipelines agent, detected by the presence of the
    /// <c>TF_BUILD</c> environment variable. Other CI systems (e.g. GitHub Actions) are not detected.
    /// Used by <see cref="Playwright.PlaywrightType.HeadlessOnlyWhenRunningInAgent"/>.
    /// </summary>
    public static bool IsRunningInAgent => System.Environment.GetEnvironmentVariable("TF_BUILD") != null;
}
