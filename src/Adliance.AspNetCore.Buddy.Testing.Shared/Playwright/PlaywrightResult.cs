using Microsoft.Playwright;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;

/// <summary>
/// The Playwright instance, browser and page of a fixture. Disposing it closes the page and browser and disposes Playwright.
/// </summary>
/// <param name="options">The options used when the page is created lazily (timeout).</param>
public class PlaywrightResult(PlaywrightOptions options) : IAsyncDisposable
{
    // ReSharper disable once InconsistentNaming
    internal IPage? _page;

    /// <summary>
    /// The current page. On first access it is created via <see cref="PlaywrightHelper.SetupPage"/> (blocking synchronously);
    /// afterwards the same instance is returned. Setting it replaces the page without closing the old one.
    /// </summary>
    /// <exception cref="Exception">Thrown if no page exists and none can be created because Playwright or the browser is not set.</exception>
    public IPage Page
    {
        get
        {
            // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (Playwright != null && Browser != null && _page == null)
            {
                PlaywrightHelper.SetupPage(this, options).GetAwaiter().GetResult();
            }
            // ReSharper restore ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract

            return _page ?? throw new Exception("Unable to create Playwright page.");
        }
        set => _page = value;
    }

    /// <summary>
    /// The Playwright instance, e.g. to launch other browser types.
    /// </summary>
    public IPlaywright Playwright { get; set; } = null!;

    /// <summary>
    /// The launched Chromium browser, e.g. to create additional contexts or pages.
    /// </summary>
    public IBrowser Browser { get; set; } = null!;

    /// <summary>
    /// Closes the page, disposes the browser and disposes the Playwright instance.
    /// </summary>
    /// <returns>A task that completes when everything has been closed.</returns>
    public async ValueTask DisposeAsync()
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (_page != null)
        {
            await _page.CloseAsync().ConfigureAwait(false);
        }

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (Browser != null)
        {
            await Browser.DisposeAsync().ConfigureAwait(false);
        }

        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        Playwright?.Dispose();
    }
}
