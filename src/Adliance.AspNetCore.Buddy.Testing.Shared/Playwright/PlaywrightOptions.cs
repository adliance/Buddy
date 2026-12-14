namespace Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;

/// <summary>
/// Describes the Playwright browser a fixture launches (see <see cref="BuddyFixtureOptions{TEntryPoint}.Playwright"/>). Always Chromium.
/// </summary>
public class PlaywrightOptions
{
    /// <summary>
    /// Whether the browser runs headless. Default: <see cref="PlaywrightType.HeadlessOnlyWhenRunningInAgent"/>, i.e. a visible
    /// browser locally and headless on Azure DevOps agents.
    /// </summary>
    public PlaywrightType Playwright { get; set; } = PlaywrightType.HeadlessOnlyWhenRunningInAgent;

    /// <summary>
    /// The effective headless flag computed from <see cref="Playwright"/> and <see cref="BuddyEnvironment.IsRunningInAgent"/>.
    /// </summary>
    public bool Headless => Playwright == PlaywrightType.HeadlessAlways ||
                            (Playwright == PlaywrightType.HeadlessOnlyWhenRunningInAgent &&
                             BuddyEnvironment.IsRunningInAgent);

    /// <summary>
    /// The default timeout of the page for actions and navigation, in milliseconds. Default: <c>30000</c>.
    /// </summary>
    public int Timeout { get; set; } = 30000;
}

/// <summary>
/// Controls whether the Playwright browser runs headless.
/// </summary>
public enum PlaywrightType
{
    /// <summary>Always headless.</summary>
    HeadlessAlways,

    /// <summary>Always with a visible browser window (requires a display).</summary>
    HeadedAlways,

    /// <summary>Headless only on an Azure DevOps agent (<see cref="BuddyEnvironment.IsRunningInAgent"/>), visible otherwise.</summary>
    HeadlessOnlyWhenRunningInAgent
}
