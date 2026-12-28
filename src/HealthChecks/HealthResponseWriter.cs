// HealthChecks/HealthResponseWriter.cs
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ECommerce.Api.HealthChecks;

public static class HealthResponseWriter
{
    public static Task WriteAsync(HttpContext context, HealthReport report) =>
        context.Response.WriteAsJsonAsync(new
        {
            Status = report.Status.ToString(),
            Checks = report.Entries.Select(e => new
            {
                Name = e.Key,
                Status = e.Value.Status.ToString(),
                e.Value.Description,
                DurationMs = e.Value.Duration.TotalMilliseconds
            })
        });
}