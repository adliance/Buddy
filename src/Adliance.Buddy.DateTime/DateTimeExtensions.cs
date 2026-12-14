using System.Globalization;
using NodaTime;

namespace Adliance.Buddy.DateTime;

/// <summary>
/// Extension methods for <see cref="System.DateTime"/> to convert between UTC and Central European Time and to format dates,
/// built on NodaTime. "CET" always means the time zone <c>Europe/Vienna</c> from the IANA TZDB, i.e. CET in winter and
/// CEST in summer.
/// </summary>
/// <remarks>
/// <see cref="System.DateTime.Kind"/> is ignored by all methods: the value is interpreted as UTC or Vienna local time according
/// to the method name. The format methods return an empty string for <c>null</c>; <c>FormatDate</c>/<c>FormatDateTime</c> also
/// for <c>default(DateTime)</c>, whereas the <c>FormatUtcAsCet*</c> methods convert and format it (as 0001-01-01 01:05:21).
/// </remarks>
public static class DateTimeExtensions
{
    private const string DefaultCulture = "de-DE";
    private const string DefaultDateFormat = "dd. MMMM yyyy";
    private const string DefaultDateTimeFormat = "dd. MMMM yyyy, HH:mm:ss";

    /// <summary>
    /// Converts a UTC date/time to local time in <c>Europe/Vienna</c>; see <see cref="UtcToCet(System.DateTime)"/>.
    /// </summary>
    /// <param name="utcDateTime">The UTC date/time, or <c>null</c>.</param>
    /// <returns>The Vienna local time, or <c>null</c> if <paramref name="utcDateTime"/> is <c>null</c>.</returns>
    public static System.DateTime? UtcToCet(this System.DateTime? utcDateTime)
    {
        if (utcDateTime.HasValue)
        {
            return UtcToCet(utcDateTime.Value);
        }

        return null;
    }

    /// <summary>
    /// Converts a UTC date/time to local time in <c>Europe/Vienna</c>, taking daylight saving time into account.
    /// </summary>
    /// <param name="utcDateTime">The date/time, interpreted as UTC regardless of its <see cref="System.DateTime.Kind"/>.</param>
    /// <returns>The Vienna local time with <see cref="System.DateTimeKind.Unspecified"/>.</returns>
    public static System.DateTime UtcToCet(this System.DateTime utcDateTime)
    {
        var vienna = DateTimeZoneProviders.Tzdb["Europe/Vienna"];
        return LocalDateTime.FromDateTime(utcDateTime).InZoneStrictly(DateTimeZone.Utc).WithZone(vienna).ToDateTimeUnspecified();
    }

    /// <summary>
    /// Converts a local time in <c>Europe/Vienna</c> to UTC; see <see cref="CetToUtc(System.DateTime)"/>.
    /// </summary>
    /// <param name="cetDateTime">The Vienna local date/time, or <c>null</c>.</param>
    /// <returns>The UTC date/time, or <c>null</c> if <paramref name="cetDateTime"/> is <c>null</c>.</returns>
    /// <exception cref="SkippedTimeException">Thrown if the time does not exist in Vienna (spring-forward gap).</exception>
    /// <exception cref="AmbiguousTimeException">Thrown if the time occurs twice in Vienna (fall-back hour).</exception>
    public static System.DateTime? CetToUtc(this System.DateTime? cetDateTime)
    {
        if (cetDateTime.HasValue)
        {
            return CetToUtc(cetDateTime.Value);
        }

        return null;
    }

    /// <summary>
    /// Converts a local time in <c>Europe/Vienna</c> to UTC, taking daylight saving time into account.
    /// </summary>
    /// <param name="cetDateTime">The date/time, interpreted as Vienna local time regardless of its <see cref="System.DateTime.Kind"/>.</param>
    /// <returns>The UTC date/time with <see cref="System.DateTimeKind.Utc"/>.</returns>
    /// <exception cref="SkippedTimeException">Thrown if the time does not exist in Vienna, e.g. 02:30 on the last Sunday in March.</exception>
    /// <exception cref="AmbiguousTimeException">Thrown if the time occurs twice in Vienna, e.g. 02:30 on the last Sunday in October.</exception>
    public static System.DateTime CetToUtc(this System.DateTime cetDateTime)
    {
        var vienna = DateTimeZoneProviders.Tzdb["Europe/Vienna"];
        return LocalDateTime.FromDateTime(cetDateTime).InZoneStrictly(vienna).ToDateTimeUtc();
    }

    #region Format Date

    /// <summary>
    /// Formats the value as date, without any time zone conversion.
    /// Returns an empty string if the value is <c>null</c> or <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date format string. Defaults to <c>"dd. MMMM yyyy"</c> (e.g. "05. März 2026").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatDate(this System.DateTime? dateTime, string format = DefaultDateFormat, string culture = DefaultCulture)
    {
        return dateTime.HasValue ? FormatDate(dateTime.Value, format, new CultureInfo(culture)) : "";
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date.
    /// Returns an empty string if the value is <c>null</c>; <c>default(DateTime)</c> is converted and formatted like any other value.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date format string. Defaults to <c>"dd. MMMM yyyy"</c> (e.g. "05. März 2026").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDate(this System.DateTime? dateTime, string format = DefaultDateFormat, string culture = DefaultCulture)
    {
        return dateTime.HasValue ? FormatUtcAsCetDate(dateTime.Value, format, new CultureInfo(culture)) : "";
    }

    /// <summary>
    /// Formats the value as date, without any time zone conversion.
    /// Returns an empty string for <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date format string. Defaults to <c>"dd. MMMM yyyy"</c> (e.g. "05. März 2026").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatDate(this System.DateTime dateTime, string format = DefaultDateFormat, string culture = DefaultCulture)
    {
        return FormatDate(dateTime, format, new CultureInfo(culture));
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date.
    /// Unlike the non-converting variants, <c>default(DateTime)</c> does not yield an empty string: it is converted to 0001-01-01 01:05:21 and formatted.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date format string. Defaults to <c>"dd. MMMM yyyy"</c> (e.g. "05. März 2026").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDate(this System.DateTime dateTime, string format = DefaultDateFormat, string culture = DefaultCulture)
    {
        return FormatUtcAsCetDate(dateTime, format, new CultureInfo(culture));
    }

    /// <summary>
    /// Formats the value as date, without any time zone conversion.
    /// Returns an empty string for <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date format string.</param>
    /// <param name="culture">The culture used for month names etc.</param>
    /// <returns>The formatted string.</returns>
    public static string FormatDate(this System.DateTime dateTime, string format, CultureInfo culture)
    {
        return dateTime == default ? "" : dateTime.ToString(format, culture);
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date.
    /// Unlike the non-converting variants, <c>default(DateTime)</c> does not yield an empty string: it is converted to 0001-01-01 01:05:21 and formatted.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date format string.</param>
    /// <param name="culture">The culture used for month names etc.</param>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDate(this System.DateTime dateTime, string format, CultureInfo culture)
    {
        return FormatDate(dateTime.UtcToCet(), format, culture);
    }

    #endregion

    #region Format Date Time

    /// <summary>
    /// Formats the value as date and time, without any time zone conversion.
    /// Returns an empty string if the value is <c>null</c> or <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date/time format string. Defaults to <c>"dd. MMMM yyyy, HH:mm:ss"</c> (e.g. "05. März 2026, 14:30:00").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatDateTime(this System.DateTime? dateTime, string format = DefaultDateTimeFormat, string culture = DefaultCulture)
    {
        return dateTime.HasValue ? FormatDateTime(dateTime.Value, format, new CultureInfo(culture)) : "";
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date and time.
    /// Returns an empty string if the value is <c>null</c>; <c>default(DateTime)</c> is converted and formatted like any other value.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date/time format string. Defaults to <c>"dd. MMMM yyyy, HH:mm:ss"</c> (e.g. "05. März 2026, 14:30:00").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDateTime(this System.DateTime? dateTime, string format = DefaultDateTimeFormat, string culture = DefaultCulture)
    {
        return dateTime.HasValue ? FormatUtcAsCetDateTime(dateTime.Value, format, new CultureInfo(culture)) : "";
    }

    /// <summary>
    /// Formats the value as date and time, without any time zone conversion.
    /// Returns an empty string for <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date/time format string. Defaults to <c>"dd. MMMM yyyy, HH:mm:ss"</c> (e.g. "05. März 2026, 14:30:00").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatDateTime(this System.DateTime dateTime, string format = DefaultDateTimeFormat, string culture = DefaultCulture)
    {
        return FormatDateTime(dateTime, format, new CultureInfo(culture));
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date and time.
    /// Unlike the non-converting variants, <c>default(DateTime)</c> does not yield an empty string: it is converted to 0001-01-01 01:05:21 and formatted.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date/time format string. Defaults to <c>"dd. MMMM yyyy, HH:mm:ss"</c> (e.g. "05. März 2026, 14:30:00").</param>
    /// <param name="culture">The culture name used for month names etc. Defaults to <c>"de-DE"</c>.</param>
    /// <exception cref="CultureNotFoundException">Thrown if <paramref name="culture"/> is not a valid culture name.</exception>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDateTime(this System.DateTime dateTime, string format = DefaultDateTimeFormat, string culture = DefaultCulture)
    {
        return FormatUtcAsCetDateTime(dateTime, format, new CultureInfo(culture));
    }

    /// <summary>
    /// Formats the value as date and time, without any time zone conversion.
    /// Returns an empty string for <c>default(DateTime)</c>.
    /// </summary>
    /// <param name="dateTime">The value to format.</param>
    /// <param name="format">A .NET custom or standard date/time format string.</param>
    /// <param name="culture">The culture used for month names etc.</param>
    /// <returns>The formatted string.</returns>
    public static string FormatDateTime(this System.DateTime dateTime, string format, CultureInfo culture)
    {
        return dateTime == default ? "" : dateTime.ToString(format, culture);
    }

    /// <summary>
    /// Converts a UTC value to <c>Europe/Vienna</c> local time (see <see cref="UtcToCet(System.DateTime)"/>) and formats it as date and time.
    /// Unlike the non-converting variants, <c>default(DateTime)</c> does not yield an empty string: it is converted to 0001-01-01 01:05:21 and formatted.
    /// </summary>
    /// <param name="dateTime">The value to format, interpreted as UTC.</param>
    /// <param name="format">A .NET custom or standard date/time format string.</param>
    /// <param name="culture">The culture used for month names etc.</param>
    /// <returns>The formatted string.</returns>
    public static string FormatUtcAsCetDateTime(this System.DateTime dateTime, string format, CultureInfo culture)
    {
        return FormatDateTime(dateTime.UtcToCet(), format, culture);
    }

    #endregion
}
