using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Build.Framework;

[assembly: InternalsVisibleTo("Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.Test")]

namespace Adliance.AspNetCore.Buddy.GuiKit.BuildTasks;

/// <summary>
/// MSBuild task that concatenates and minifies CSS files into one or more bundle files.
/// Normally not used directly: the package's <c>build/Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.targets</c> runs it after
/// <c>Build</c> for all <c>CssBundle</c> items.
/// </summary>
/// <remarks>
/// Minification is a simple text-based approach (not a CSS parser): <c>/* */</c> comments, tabs and line breaks are removed,
/// runs of spaces are collapsed, and spaces after <c>:</c> and around <c>{</c>/<c>}</c> are removed.
/// Line breaks are removed without inserting a space, so tokens that are only separated by a line break are joined.
/// </remarks>
public class BundleAndMinifyCss : Microsoft.Build.Utilities.Task
{
    /// <summary>
    /// The CSS files to bundle. Each item needs the metadata <c>OutputFile</c> (the bundle path; relative paths are used as-is,
    /// i.e. relative to the working directory of the build, normally the project directory). Items are grouped by <c>OutputFile</c>
    /// and concatenated in item order.
    /// </summary>
    [Required] public ITaskItem[] Files { get; set; } = [];

    /// <summary>
    /// Base directory used to resolve relative paths in OutputFile metadata. Currently never set, so relative paths are not resolved.
    /// </summary>
    private string BaseDirectory { get; set; } = "";

    /// <summary>
    /// Writes one minified bundle per distinct <c>OutputFile</c>, creating its directory if needed and overwriting an existing file.
    /// The bundle is rewritten on every run.
    /// </summary>
    /// <returns><c>false</c> if an item has no <c>OutputFile</c> metadata (an error is logged); otherwise <c>true</c>.
    /// A missing or unreadable input file fails the task with an exception.</returns>
    public override bool Execute()
    {
        var success = true;

        // Group by OutputFile, preserving declaration order within each bundle.
        var bundles = Files.GroupBy(f => Resolve(f.GetMetadata("OutputFile")));
        foreach (var bundle in bundles)
        {
            success &= ProcessBundle(bundle.Key, [.. bundle]);
        }

        return success;
    }

    private bool ProcessBundle(string outputFile, ITaskItem[] inputFiles)
    {
        if (string.IsNullOrWhiteSpace(outputFile))
        {
            Log.LogError("A CssBundle item is missing required OutputFile metadata.");
            return false;
        }

        var sb = new StringBuilder();
        foreach (var file in inputFiles)
        {
            var content = File.ReadAllText(file.GetMetadata("FullPath"));
            sb.Append(MinifyCss(content));
        }

        var dir = Path.GetDirectoryName(outputFile);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.WriteAllText(outputFile, sb.ToString());

        Log.LogMessage(MessageImportance.Normal, $"CSS bundle written to \"{outputFile}\".");
        return true;
    }

    private string Resolve(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "";
        }

        if (Path.IsPathRooted(path) || string.IsNullOrEmpty(BaseDirectory))
        {
            return path;
        }

        return Path.GetFullPath(Path.Combine(BaseDirectory, path));
    }

    internal static string MinifyCss(string css) =>
        Regex.Replace(css, @"/\*.*?\*/", "", RegexOptions.Singleline)
            .Replace("\t", "")
            .Replace("\n", "")
            .Replace("\r", "")
            .Replace("   ", " ")
            .Replace("  ", " ")
            .Replace(": ", ":")
            .Replace(" {", "{")
            .Replace("{ ", "{")
            .Replace(" }", "}")
            .Replace("} ", "}");
}
