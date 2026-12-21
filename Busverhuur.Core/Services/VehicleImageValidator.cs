using System.Text;
using Busverhuur.Core.Models;

namespace Busverhuur.Core.Services;

/// <summary>
/// An uploaded file, independent of ASP.NET. The web project converts an
/// <c>IFormFile</c> into this record, so Core does not need to know about HTTP.
/// </summary>
public sealed record ImageUpload(string FileName, long Length, Stream Content);

/// <summary>Checks uploaded files and turns them into <see cref="VehicleImage"/> entities.</summary>
public static class VehicleImageValidator
{
    public const int MaximumFileSize = 5 * 1024 * 1024;
    public const int MaximumFiles = 5;

    public static async Task<(List<VehicleImage> Images, string? Error)> ReadAsync(
        IEnumerable<ImageUpload> uploads)
    {
        var selectedFiles = uploads.Where(upload => upload.Length > 0).ToList();
        if (selectedFiles.Count == 0)
        {
            return ([], null);
        }

        if (selectedFiles.Count > MaximumFiles)
        {
            return ([], $"Je kunt maximaal {MaximumFiles} afbeeldingen tegelijk uploaden.");
        }

        var images = new List<VehicleImage>();
        foreach (var upload in selectedFiles)
        {
            var fileName = GetFileName(upload.FileName);
            if (upload.Length > MaximumFileSize)
            {
                return ([], $"{fileName} is groter dan 5 MB.");
            }

            using var output = new MemoryStream();
            await upload.Content.CopyToAsync(output);
            var data = output.ToArray();
            var contentType = DetectContentType(data);
            if (contentType is null)
            {
                return ([], $"{fileName} is geen ondersteunde JPG-, PNG-, GIF- of WebP-afbeelding.");
            }

            images.Add(new VehicleImage
            {
                FileName = fileName,
                ContentType = contentType,
                Data = data
            });
        }

        return (images, null);
    }

    /// <summary>
    /// Strips any folder path from the name. Some browsers send the full Windows path
    /// (C:\fotos\bus.png), which Path.GetFileName does not split on Linux servers.
    /// </summary>
    private static string GetFileName(string name) => Path.GetFileName(name.Replace('\\', '/'));

    /// <summary>
    /// Determines the image type from the first bytes of the file (the "magic number"),
    /// so a renamed non-image file is rejected even if its extension is .jpg.
    /// </summary>
    public static string? DetectContentType(byte[] data)
    {
        if (data.Length >= 3 && data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
        {
            return "image/jpeg";
        }

        if (data.Length >= 8 &&
            data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47 &&
            data[4] == 0x0D && data[5] == 0x0A && data[6] == 0x1A && data[7] == 0x0A)
        {
            return "image/png";
        }

        if (data.Length >= 6 && Encoding.ASCII.GetString(data, 0, 6) is "GIF87a" or "GIF89a")
        {
            return "image/gif";
        }

        if (data.Length >= 12 &&
            Encoding.ASCII.GetString(data, 0, 4) == "RIFF" &&
            Encoding.ASCII.GetString(data, 8, 4) == "WEBP")
        {
            return "image/webp";
        }

        return null;
    }
}
