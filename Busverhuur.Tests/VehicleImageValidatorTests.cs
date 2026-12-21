using Busverhuur.Core.Services;

namespace Busverhuur.Tests;

public class VehicleImageValidatorTests
{
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] JpegHeader = [0xFF, 0xD8, 0xFF, 0xE0];

    [Fact]
    public void DetectContentType_recognises_png() =>
        Assert.Equal("image/png", VehicleImageValidator.DetectContentType(PngHeader));

    [Fact]
    public void DetectContentType_recognises_jpeg() =>
        Assert.Equal("image/jpeg", VehicleImageValidator.DetectContentType(JpegHeader));

    [Fact]
    public void DetectContentType_recognises_gif() =>
        Assert.Equal("image/gif", VehicleImageValidator.DetectContentType("GIF89a"u8.ToArray()));

    [Fact]
    public void DetectContentType_recognises_webp() =>
        Assert.Equal("image/webp", VehicleImageValidator.DetectContentType("RIFF\0\0\0\0WEBP"u8.ToArray()));

    [Fact]
    public void DetectContentType_rejects_text_file() =>
        Assert.Null(VehicleImageValidator.DetectContentType("hello world"u8.ToArray()));

    [Fact]
    public async Task ReadAsync_without_files_returns_no_images_and_no_error()
    {
        var (images, error) = await VehicleImageValidator.ReadAsync([]);

        Assert.Empty(images);
        Assert.Null(error);
    }

    [Fact]
    public async Task ReadAsync_converts_valid_image_and_strips_path_from_file_name()
    {
        var (images, error) = await VehicleImageValidator.ReadAsync([Upload("C:\\fotos\\bus.png", PngHeader)]);

        Assert.Null(error);
        var image = Assert.Single(images);
        Assert.Equal("bus.png", image.FileName);
        Assert.Equal("image/png", image.ContentType);
        Assert.Equal(PngHeader, image.Data);
    }

    [Fact]
    public async Task ReadAsync_rejects_file_with_image_extension_but_other_content()
    {
        var (images, error) = await VehicleImageValidator.ReadAsync([Upload("nep.jpg", "not an image"u8.ToArray())]);

        Assert.Empty(images);
        Assert.Contains("nep.jpg", error);
    }

    [Fact]
    public async Task ReadAsync_rejects_more_than_the_maximum_number_of_files()
    {
        var uploads = Enumerable.Range(0, VehicleImageValidator.MaximumFiles + 1)
            .Select(i => Upload($"bus{i}.png", PngHeader));

        var (images, error) = await VehicleImageValidator.ReadAsync(uploads);

        Assert.Empty(images);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task ReadAsync_rejects_file_larger_than_5_mb()
    {
        var upload = new ImageUpload("groot.png", VehicleImageValidator.MaximumFileSize + 1, new MemoryStream(PngHeader));

        var (images, error) = await VehicleImageValidator.ReadAsync([upload]);

        Assert.Empty(images);
        Assert.Contains("5 MB", error);
    }

    private static ImageUpload Upload(string fileName, byte[] content) =>
        new(fileName, content.Length, new MemoryStream(content));
}
