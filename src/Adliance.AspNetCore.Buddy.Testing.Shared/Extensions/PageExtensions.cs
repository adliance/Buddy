using Microsoft.Playwright;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Extensions;

/// <summary>
/// Convenience extensions for Playwright pages in Buddy tests.
/// </summary>
public static class PageExtensions
{
    /// <summary>
    /// Navigates <paramref name="page"/> to <paramref name="relativeUrl"/> relative to the base address of <paramref name="client"/>
    /// (typically <see cref="BuddyFixtureBase{TOptions,TEntryPoint}.Client"/>). The browser must be able to reach that address, so
    /// use an app container or <see cref="InProcess.InProcessOptions{TEntryPoint}.UseKestrel"/>; the in-memory TestServer is not reachable.
    /// </summary>
    /// <param name="page">The page to navigate.</param>
    /// <param name="client">The client whose <see cref="HttpClient.BaseAddress"/> is used as base URL.</param>
    /// <param name="relativeUrl">The path relative to the base address, with or without leading slash. Default: the root.</param>
    /// <param name="waitUntil">When the navigation is considered complete. Default: <see cref="WaitUntilState.Load"/>.</param>
    /// <returns>The main resource response, or <c>null</c> (see <c>IPage.GotoAsync</c>).</returns>
    public static async Task<IResponse?> Navigate(this IPage page, HttpClient client, string relativeUrl = "", WaitUntilState waitUntil = WaitUntilState.Load)
    {
        var baseUrl = client.BaseAddress?.ToString() ?? "";
        var url = baseUrl.TrimEnd('/') + "/" + relativeUrl.TrimStart('/');
        var options = new PageGotoOptions
        {
            WaitUntil = waitUntil
        };
        return await page.GotoAsync(url, options);
    }

    /// <summary>
    /// Takes a full-page PNG screenshot and saves it to <c>./screenshots/{fileName}</c> relative to the current working directory
    /// (creating the directory and overwriting an existing file).
    /// </summary>
    /// <param name="page">The page to capture.</param>
    /// <param name="fileName">The file name; <c>.png</c> is appended if missing, and invalid path characters as well as <c>:</c>, <c>/</c> and <c>\</c>
    /// are replaced by <c>_</c>.</param>
    /// <returns>The PNG image bytes, e.g. to attach them to the test result.</returns>
    public static async Task<byte[]> Screenshot(this IPage page, string fileName)
    {
        if (!Path.GetExtension(fileName).Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            fileName += ".png";
        }

        // remove special characters from filename, as Azure DevOps cannot handle them
        var invalidCharacters = Path.GetInvalidPathChars().ToList();
        invalidCharacters.AddRange(Path.GetInvalidFileNameChars());
        invalidCharacters.AddRange([
            ':',
            '/',
            '\\'
        ]);
        fileName = invalidCharacters.Aggregate(fileName, (current, c) => current.Replace(c, '_'));

        var targetDirectory = Path.Combine("./", "screenshots");
        if (!Directory.Exists(targetDirectory))
        {
            Directory.CreateDirectory(targetDirectory);
        }

        var targetPath = Path.Combine(targetDirectory, fileName);

        return await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = targetPath,
            FullPage = true
        });
    }
}
