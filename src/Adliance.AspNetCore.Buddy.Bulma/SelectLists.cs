using System;
using System.Collections.Generic;
using System.Linq;
using Adliance.AspNetCore.Buddy.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Adliance.AspNetCore.Buddy.Bulma;

/// <summary>
/// Factory methods that create <see cref="SelectListItem"/> lists, e.g. for the <c>items</c> attribute of the <c>&lt;field&gt;</c> tag helper
/// (<see cref="TagHelpers.FieldTagHelper.Items"/>) or for <c>asp-items</c>. No item is marked as selected; selection is taken from the model.
/// </summary>
public static class SelectLists
{
    /// <summary>
    /// Creates one item per value of the enum type of <paramref name="enumValue"/> (the value itself is only used to determine the type).
    /// Text is the <c>[Display(Name = ...)]</c> name (see <c>EnumExtensions.GetDisplayName()</c>), value is the member name.
    /// </summary>
    /// <param name="enumValue">Any value of the enum type to list.</param>
    /// <returns>The items in declaration order.</returns>
    public static IList<SelectListItem> For(Enum enumValue)
    {
        return (from Enum e in Enum.GetValues(enumValue.GetType()) select new SelectListItem(e.GetDisplayName(), e.ToString())).ToList();
    }

    /// <summary>
    /// Creates one item per value of the enum <typeparamref name="T"/>. Text is the <c>[Display(Name = ...)]</c> name, value is the member name.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <returns>The items in declaration order.</returns>
    /// <exception cref="Exception">Thrown when <typeparamref name="T"/> is not an enum.</exception>
    public static IList<SelectListItem> For<T>() where T : struct, IConvertible
    {
        if (!typeof(T).IsEnum)
        {
            throw new Exception("T must be an enum.");
        }

        if (!typeof(T).IsEnum)
        {
            throw new Exception("T must be an enum.");
        }

        return (from Enum e in Enum.GetValues(typeof(T)) select new SelectListItem(e.GetDisplayName(), e.ToString())).ToList();
    }

    /// <summary>
    /// Creates a yes/no list with the values <c>"true"</c> and <c>"false"</c>, e.g. for a <see cref="bool"/> or <see cref="Nullable{Boolean}"/> property
    /// rendered as select.
    /// </summary>
    /// <param name="trueText">Text of the <c>"true"</c> item. Defaults to the German <c>"Ja"</c>.</param>
    /// <param name="falseText">Text of the <c>"false"</c> item. Defaults to the German <c>"Nein"</c>.</param>
    /// <returns>The two items, <c>"true"</c> first.</returns>
    public static IList<SelectListItem> For(string trueText = "Ja", string falseText = "Nein")
    {
        return new List<SelectListItem>
        {
            new(trueText, "true"),
            new(falseText, "false")
        };
    }

    /// <summary>
    /// Creates one item per entry: value is the key formatted as GUID string (<c>"D"</c> format), text is the dictionary value.
    /// </summary>
    /// <param name="dict">The entries, e.g. ID → name.</param>
    /// <returns>The items in dictionary enumeration order.</returns>
    public static IList<SelectListItem> For(IDictionary<Guid, string> dict)
    {
        return dict.Select(x => new SelectListItem(x.Value, x.Key.ToString())).ToList();
    }

    /// <summary>
    /// Creates one item per entry: value is the key, text is the dictionary value.
    /// </summary>
    /// <param name="dict">The entries, value → text.</param>
    /// <returns>The items in dictionary enumeration order.</returns>
    public static IList<SelectListItem> For(IDictionary<string, string> dict)
    {
        return dict.Select(x => new SelectListItem(x.Value, x.Key)).ToList();
    }

    /// <summary>
    /// Creates one item per string, using the string as both text and value.
    /// </summary>
    /// <param name="list">The strings.</param>
    /// <returns>The items in enumeration order.</returns>
    public static IList<SelectListItem> For(IEnumerable<string> list)
    {
        return list.Select(x => new SelectListItem(x, x)).ToList();
    }

    /// <summary>
    /// Creates one item per object, using <see cref="object.ToString"/> as both text and value.
    /// </summary>
    /// <param name="list">The objects; must not contain <see langword="null"/>.</param>
    /// <returns>The items in enumeration order.</returns>
    public static IList<SelectListItem> For(IEnumerable<object> list)
    {
        return list.Select(x => new SelectListItem(x.ToString(), x.ToString())).ToList();
    }
}
