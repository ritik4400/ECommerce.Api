// Services/SupabaseImageStorage.cs
using System.Net.Http.Headers;
using ECommerce.Api.Interfaces.Services;
using ECommerce.Api.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Services;

public class SupabaseImageStorage(
    HttpClient http,
    IOptions<SupabaseSettings> options,
    ILogger<SupabaseImageStorage> logger) : IImageStorage
{
    private readonly SupabaseSettings _settings = options.Value;

    private string PublicBase =>
        $"{_settings.Url.TrimEnd('/')}/storage/v1/object/public/{_settings.Bucket}/";

    public async Task<string> UploadAsync(string path, Stream content, string contentType, CancellationToken ct)
    {
        using var body = new StreamContent(content);
        body.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var response = await http.PostAsync($"storage/v1/object/{_settings.Bucket}/{path}", body, ct);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"Storage upload failed: {(int)response.StatusCode} {error}");
        }

        return PublicBase + path;
    }

    // Best effort: a leftover file must not fail the request
    public async Task DeleteAsync(string publicUrl, CancellationToken ct)
    {
        if (!publicUrl.StartsWith(PublicBase, StringComparison.Ordinal)) return;   // external URL

        try
        {
            var path = publicUrl[PublicBase.Length..];
            using var response = await http.DeleteAsync($"storage/v1/object/{_settings.Bucket}/{path}", ct);
            if (!response.IsSuccessStatusCode)
                logger.LogWarning("Could not delete image {Path}: {Status}", path, response.StatusCode);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Could not delete image {Url}", publicUrl);
        }
    }
}