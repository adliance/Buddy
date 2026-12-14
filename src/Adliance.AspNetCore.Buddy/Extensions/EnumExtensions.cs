using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Adliance.AspNetCore.Buddy.Extensions;

/// <summary>
/// Extension methods for enums.
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Returns the display name of an enum value from its <see cref="DisplayAttribute"/> (<see cref="DisplayAttribute.GetName"/>, so
    /// <see cref="DisplayAttribute.ResourceType"/> localization is honored). Falls back to <see cref="Enum.ToString()"/> if the member has no
    /// <see cref="DisplayAttribute"/> or no name.
    /// </summary>
    /// <param name="enumValue">The enum value.</param>
    /// <returns>The display name or the member name.</returns>
    /// <exception cref="InvalidOperationException">Thrown for values that don't correspond to a single declared member
    /// (e.g. undefined values or combined <see cref="FlagsAttribute"/> values).</exception>
    public static string GetDisplayName(this Enum enumValue)
    {
        var attribute = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .First()
            .GetCustomAttribute<DisplayAttribute>();

        if (attribute == null)
        {
            return enumValue.ToString();
        }

        return attribute.GetName() ?? enumValue.ToString();
    }
}
