using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;

/// <summary>
/// Extension methods for <see cref="IHealthChecksBuilder"/> to monitor the PDF service V2.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds the V2 <see cref="PdferHealthCheck"/> under the name <c>"PDFer"</c>. The check resolves
    /// <see cref="IPdferConfiguration"/>, so register it with <see cref="BuddyServiceCollectionExtensions"/>.<c>AddPdf</c> first.
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <returns>The <paramref name="builder"/> so that additional calls can be chained.</returns>
    public static IHealthChecksBuilder AddPdfCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<PdferHealthCheck>("PDFer");
    }
}
