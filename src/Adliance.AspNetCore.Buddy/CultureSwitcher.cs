using System;
using System.Globalization;

namespace Adliance.AspNetCore.Buddy;

/// <summary>
/// Temporarily switches <see cref="CultureInfo.CurrentCulture"/> and <see cref="CultureInfo.CurrentUICulture"/> of the current
/// execution context and restores them on <see cref="Dispose"/>. Use it in a <c>using</c> block, e.g. to render an email in the recipient's language.
/// </summary>
/// <example>
/// <code>
/// using (new CultureSwitcher("de-AT"))
/// {
///     var text = 1234.5m.ToString("N2"); // "1.234,50"
/// }
/// </code>
/// </example>
/// <remarks>
/// On dispose, both <see cref="CultureInfo.CurrentCulture"/> and <see cref="CultureInfo.CurrentUICulture"/> are set to the
/// <em>previous <see cref="CultureInfo.CurrentCulture"/></em>; a different previous UI culture is not restored.
/// </remarks>
public class CultureSwitcher : IDisposable
{
    private readonly CultureInfo _previousCulture;

    /// <summary>
    /// Switches to the culture with the given name.
    /// </summary>
    /// <param name="culture">A culture name such as <c>"de-AT"</c> or <c>"en-US"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown when <paramref name="culture"/> is not a valid culture name.</exception>
    public CultureSwitcher(string culture) : this(new CultureInfo(culture))
    {
    }

    /// <summary>
    /// Switches to the given culture.
    /// </summary>
    /// <param name="culture">The culture to use for both <see cref="CultureInfo.CurrentCulture"/> and <see cref="CultureInfo.CurrentUICulture"/>.</param>
    public CultureSwitcher(CultureInfo culture)
    {
        _previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
    }

    /// <summary>
    /// Restores the culture that was current when this instance was created.
    /// </summary>
    public void Dispose()
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = _previousCulture;
    }
}
