// Services/ImageValidator.cs
using ECommerce.Api.Exceptions;

namespace ECommerce.Api.Services;

public static class ImageValidator
{
    private const long MaxBytes = 5 * 1024 * 1024;

    // Checks the real file bytes, not the name or the type sent by the client
    public static async Task<(string Extension, string ContentType)> ValidateAsync(
        Stream content, long length, CancellationToken ct)
    {
        if (length is 0 or > MaxBytes)
            throw new BadRequestException("Image must be between 1 byte and 5 MB.");

        var header = new byte[12];
        await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        content.Position = 0;

        if (header.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }))
            return ("jpg", "image/jpeg");
        if (header.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }))
            return ("png", "image/png");
        if (header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            return ("webp", "image/webp");

        throw new BadRequestException("Only JPG, PNG and WEBP images are allowed.");
    }
}