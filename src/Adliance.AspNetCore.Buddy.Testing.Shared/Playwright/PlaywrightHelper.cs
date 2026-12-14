using Microsoft.Playwright;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;

/// <summary>
/// Creates and resets the Playwright Chromium browser and page used for UI tests.
/// The Playwright browsers must be installed (<c>pwsh bin/Debug/net11.0/playwright.ps1 install</c>).
/// </summary>
public static class PlaywrightHelper
{
    /// <summary>
    /// Creates a Playwright instance and launches Chromium (headless according to <see cref="PlaywrightOptions.Headless"/>).
    /// No page is opened yet; <see cref="PlaywrightResult.Page"/> creates one on first access.
    /// </summary>
    /// <param name="options">The Playwright options.</param>
    /// <returns>The Playwright instance and browser.</returns>
    public static async Task<PlaywrightResult> Setup(PlaywrightOptions options)
    {
        var result = new PlaywrightResult(options)
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync().ConfigureAwait(false)
        };
        return await SetupBrowser(result, options).ConfigureAwait(false);
    }

    /// <summary>
    /// Closes the current page, disposes the current browser and launches a new Chromium browser on <paramref name="result"/>,
    /// e.g. to start with a clean browser state.
    /// </summary>
    /// <remarks>
    /// The closed page stays assigned to <see cref="PlaywrightResult.Page"/>; call <see cref="SetupPage"/> afterwards to get a usable page.
    /// </remarks>
    /// <param name="result">The result to update; its <see cref="PlaywrightResult.Playwright"/> must be set.</param>
    /// <param name="options">The Playwright options (headless mode).</param>
    /// <returns>The same <paramref name="result"/> instance.</returns>
    /// <exception cref="Exception">Thrown if Playwright is not initialized on <paramref name="result"/>.</exception>
    public static async Task<PlaywrightResult> SetupBrowser(PlaywrightResult result, PlaywrightOptions options)
    {
        if (result.Playwright == null)
        {
            throw new Exception("Playwright is not initialized.");
        }

        // ReSharper disable RedundantAlwaysMatchSubpattern
        if (result is { Browser: not null, Page: not null })
        {
            await result.Page.CloseAsync().ConfigureAwait(false);
        }
        // ReSharper restore RedundantAlwaysMatchSubpattern

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (result.Browser != null)
        {
            await result.Browser.DisposeAsync().ConfigureAwait(false);
        }

        result.Browser = await result.Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = options.Headless
        });

        return result;
    }

    /// <summary>
    /// Closes the current page (if any) and opens a new one in the browser of <paramref name="result"/>, e.g. to start a test
    /// with a fresh page. The page uses locale <c>en-US</c>, a screen size of 1800x1200 and <see cref="PlaywrightOptions.Timeout"/>
    /// as default and navigation timeout.
    /// </summary>
    /// <param name="result">The result to update; its <see cref="PlaywrightResult.Browser"/> must be set.</param>
    /// <param name="options">The Playwright options (timeout).</param>
    /// <returns>The same <paramref name="result"/> instance.</returns>
    /// <exception cref="Exception">Thrown if the browser is not initialized on <paramref name="result"/>.</exception>
    public static async Task<PlaywrightResult> SetupPage(PlaywrightResult result, PlaywrightOptions options)
    {
        if (result.Browser == null)
        {
            throw new Exception("Browser is not initialized.");
        }

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (result._page != null)
        {
            await result._page.CloseAsync().ConfigureAwait(false);
        }

        result.Page = await result.Browser.NewPageAsync(new BrowserNewPageOptions
        {
            Locale = "en-US",
            ScreenSize = new ScreenSize
            {
                Height = 1200,
                Width = 1800
            }
        });

        result.Page.SetDefaultTimeout(options.Timeout);
        result.Page.SetDefaultNavigationTimeout(options.Timeout);

        return result;
    }
}
