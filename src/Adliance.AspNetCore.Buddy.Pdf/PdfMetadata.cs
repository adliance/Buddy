using System.Text.Json.Serialization;

namespace Adliance.AspNetCore.Buddy.Pdf;

/// <summary>
/// Metadata of an existing PDF document, as returned by the PDF service's <c>/pdf-metadata</c> endpoint
/// via <see cref="Adliance.AspNetCore.Buddy.Pdf.V2.IPdfer.GetPdfMetadata"/>.
/// </summary>
public class PdfMetadata
{
    /// <summary>
    /// The total number of pages of the PDF (JSON <c>total_pages</c>). <c>0</c> if the service returned an empty response.
    /// </summary>
    [JsonPropertyName("total_pages")] public int TotalPages { get; set; }

    /// <summary>
    /// The top-level entries of the PDF's outline (bookmarks / table of contents), JSON <c>outline</c>.
    /// Empty if the PDF has no outline; never <c>null</c> unless the service explicitly returns <c>null</c>.
    /// </summary>
    [JsonPropertyName("outline")] public OutlineData[] Outline { get; set; } = [];

    /// <summary>
    /// A single entry of the PDF outline, with its nested child entries.
    /// </summary>
    public class OutlineData
    {
        /// <summary>
        /// The display title of the outline entry (JSON <c>title</c>).
        /// </summary>
        [JsonPropertyName("title")] public string Title { get; set; } = "";

        /// <summary>
        /// The page number the outline entry points to (JSON <c>page</c>), as reported by the PDF service.
        /// </summary>
        [JsonPropertyName("page")] public int Page { get; set; }

        /// <summary>
        /// The nested outline entries below this entry (JSON <c>children</c>). Empty for leaf entries.
        /// </summary>
        [JsonPropertyName("children")] public OutlineData[] Children { get; set; } = [];
    }
}
