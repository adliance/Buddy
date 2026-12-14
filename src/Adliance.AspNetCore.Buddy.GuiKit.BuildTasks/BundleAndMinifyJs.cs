using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Build.Framework;
using NUglify;
using NUglify.JavaScript;

namespace Adliance.AspNetCore.Buddy.GuiKit.BuildTasks;

/// <summary>
/// MSBuild task that minifies JavaScript files with NUglify and concatenates them into one or more bundle files.
/// Normally not used directly: the package's <c>build/Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.targets</c> runs it after
/// <c>Build</c> for all <c>JsBundle</c> items.
/// </summary>
/// <remarks>
/// Each file is minified separately with NUglify's default settings plus a terminating semicolon. If NUglify reports errors for a
/// file, a warning is logged per error and that file is added unminified.
/// </remarks>
public class BundleAndMinifyJs : Microsoft.Build.Utilities.Task
{
    /// <summary>
    /// The JavaScript files to bundle. Each item needs the metadata <c>OutputFile</c> (the bundle path; relative paths are used as-is,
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
    /// <returns><c>false</c> if an item has no <c>OutputFile</c> metadata (an error is logged); otherwise <c>true</c>, also when
    /// files had minification errors. A missing or unreadable input file fails the task with an exception.</returns>
    public override bool Execute()
    {
        var success = true;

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
            Log.LogError("A JsBundle item is missing required OutputFile metadata.");
            return false;
        }

        var sb = new StringBuilder();
        foreach (var file in inputFiles)
        {
            var content = File.ReadAllText(file.GetMetadata("FullPath"));
            var minified = Uglify.Js(content, new CodeSettings
            {
                TermSemicolons = true
            });
            if (minified.HasErrors)
            {
                foreach (var error in minified.Errors)
                {
                    Log.LogWarning($"JS error in {Path.GetFileName(file.GetMetadata("FullPath"))} ({error.StartLine}:{error.StartColumn}) - using unminified content: {error.Message}");
                }

                sb.Append(content);
            }
            else
            {
                sb.Append(minified.Code);
            }
        }

        var dir = Path.GetDirectoryName(outputFile);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.WriteAllText(outputFile, sb.ToString());

        Log.LogMessage(MessageImportance.Normal, $"JS bundle written to \"{outputFile}\".");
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
}
