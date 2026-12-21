using Busverhuur.Core.Services;

namespace Busverhuur.Extensions;

public static class FormFileExtensions
{
    /// <summary>Converts uploaded form files into the HTTP-independent type that Core expects.</summary>
    public static IEnumerable<ImageUpload> ToImageUploads(this IEnumerable<IFormFile>? files) =>
        (files ?? []).Select(file => new ImageUpload(file.FileName, file.Length, file.OpenReadStream()));
}
