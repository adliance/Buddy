namespace Adliance.AspNetCore.Buddy.Template.Razor.Test;

/// <summary>
/// View model for the .cshtml fixtures in Views/, used to render actual Razor templates in RazorTemplaterTest.
/// </summary>
public class RazorFixtureModel
{
    public required string Name { get; init; }
    public List<string> Items { get; init; } = [];
}
