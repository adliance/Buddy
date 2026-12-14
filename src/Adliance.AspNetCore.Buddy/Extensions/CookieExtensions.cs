using System;
using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace Adliance.AspNetCore.Buddy.Extensions;

/// <summary>
/// Typed helpers for reading request cookies and writing response cookies. Cookies written by the <c>Set</c> overloads are
/// <c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c> and marked essential (not blocked by cookie-consent policies).
/// </summary>
public static class CookieExtensions
{
    /// <summary>
    /// Returns the value of the cookie <paramref name="key"/>, or <paramref name="defaultValue"/> if the request has no such cookie.
    /// </summary>
    /// <param name="cookies">The request cookies, e.g. <c>Request.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="defaultValue">The value returned if the cookie is missing.</param>
    /// <returns>The cookie value or <paramref name="defaultValue"/>.</returns>
    public static string? Get(this IRequestCookieCollection cookies, string key, string? defaultValue)
    {
        if (cookies.TryGetValue(key, out var cookieVal))
        {
            return cookieVal;
        }

        return defaultValue;
    }

    /// <summary>
    /// Returns the value of the cookie <paramref name="key"/> parsed as <see cref="int"/> (invariant culture), or <paramref name="defaultValue"/>
    /// if the cookie is missing or not a valid integer.
    /// </summary>
    /// <param name="cookies">The request cookies, e.g. <c>Request.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="defaultValue">The value returned if the cookie is missing or invalid.</param>
    /// <returns>The parsed value or <paramref name="defaultValue"/>.</returns>
    public static int Get(this IRequestCookieCollection cookies, string key, int defaultValue)
    {
        var val = cookies.Get(key, defaultValue.ToString(CultureInfo.InvariantCulture));
        if (int.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var i))
        {
            return i;
        }

        return defaultValue;
    }

    /// <summary>
    /// Returns the value of the cookie <paramref name="key"/> as <see cref="bool"/>: <see langword="true"/> if the value is exactly <c>"1"</c>,
    /// <see langword="false"/> for any other non-blank value, and <paramref name="defaultValue"/> if the cookie is missing or blank.
    /// </summary>
    /// <param name="cookies">The request cookies, e.g. <c>Request.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="defaultValue">The value returned if the cookie is missing or blank.</param>
    /// <returns>The cookie value as boolean.</returns>
    public static bool Get(this IRequestCookieCollection cookies, string key, bool defaultValue)
    {
        var cookieVal = Get(cookies, key, null);
        if (string.IsNullOrWhiteSpace(cookieVal))
        {
            return defaultValue;
        }

        return cookieVal == "1";
    }

    /// <summary>
    /// Appends a cookie with a lifetime of 365 days (<c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c>, essential).
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, string value)
    {
        return Set(cookies, key, value, TimeSpan.FromDays(365));
    }

    /// <summary>
    /// Appends a cookie containing <paramref name="value"/> formatted with the invariant culture, with a lifetime of 365 days
    /// (<c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c>, essential).
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, int value)
    {
        return Set(cookies, key, value, TimeSpan.FromDays(365));
    }

    /// <summary>
    /// Appends a cookie containing <paramref name="value"/> formatted with the invariant culture
    /// (<c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c>, essential).
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <param name="expiration">The lifetime of the cookie, counted from now (UTC).</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, int value, TimeSpan expiration)
    {
        return Set(cookies, key, value.ToString(CultureInfo.InvariantCulture), expiration);
    }

    /// <summary>
    /// Appends a cookie that is <c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c> and essential, expiring after <paramref name="expiration"/>.
    /// All other <c>Set</c> overloads end up here.
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <param name="expiration">The lifetime of the cookie, counted from now (UTC).</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, string value, TimeSpan expiration)
    {
        cookies.Append(key, value, new CookieOptions
        {
            IsEssential = true,
            SameSite = SameSiteMode.Strict,
            Secure = true,
            HttpOnly = true,
            Expires = DateTime.UtcNow.Add(expiration)
        });
        return cookies;
    }

    /// <summary>
    /// Appends a cookie containing <c>"1"</c> (<see langword="true"/>) or <c>"0"</c> (<see langword="false"/>) with a lifetime of 365 days
    /// (<c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c>, essential).
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, bool value)
    {
        return Set(cookies, key, value, TimeSpan.FromDays(365));
    }

    /// <summary>
    /// Appends a cookie containing <c>"1"</c> (<see langword="true"/>) or <c>"0"</c> (<see langword="false"/>)
    /// (<c>Secure</c>, <c>HttpOnly</c>, <c>SameSite=Strict</c>, essential).
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <param name="value">The cookie value.</param>
    /// <param name="expiration">The lifetime of the cookie, counted from now (UTC).</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Set(this IResponseCookies cookies, string key, bool value, TimeSpan expiration)
    {
        return Set(cookies, key, value ? "1" : "0", expiration);
    }

    /// <summary>
    /// Deletes the cookie <paramref name="key"/> (default path and domain) and returns the collection for chaining.
    /// </summary>
    /// <param name="cookies">The response cookies, e.g. <c>Response.Cookies</c>.</param>
    /// <param name="key">The cookie name.</param>
    /// <returns>The <paramref name="cookies"/> for chaining.</returns>
    public static IResponseCookies Delete(this IResponseCookies cookies, string key)
    {
        cookies.Delete(key);
        return cookies;
    }
}
