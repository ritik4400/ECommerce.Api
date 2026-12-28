// Interfaces/Services/IImageStorage.cs
namespace ECommerce.Api.Interfaces.Services;

public interface IImageStorage
{
    Task<string> UploadAsync(string path, Stream content, string contentType, CancellationToken ct);
    Task DeleteAsync(string publicUrl, CancellationToken ct);
}