using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Pdf.V1.Extensions;

/// <summary>
/// Extension methods for <see cref="IHealthChecksBuilder"/> to monitor the PDF service V1.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds the V1 <see cref="PdferHealthCheck"/> under the name <c>"PDFer"</c>. The check resolves
    /// <see cref="IPdfer"/>, so register it with <see cref="BuddyServiceCollectionExtensions"/>.<c>AddPdf</c> first.
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <returns>The <paramref name="builder"/> so that additional calls can be chained.</returns>
    public static IHealthChecksBuilder AddPdfCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<PdferHealthCheck>("PDFer");
    }
}
