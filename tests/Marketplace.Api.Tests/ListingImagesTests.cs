using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Marketplace.Api.Contracts;
using Xunit;

namespace Marketplace.Api.Tests;

public class ListingImagesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Uploading_png_creates_image_that_can_be_downloaded()
    {
        var response = await PostFileAsync(1, "pic.png", PngBytes, "image/png");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var image = await response.Content.ReadFromJsonAsync<ListingImageDto>();
        Assert.NotNull(image);

        var download = await _client.GetAsync(image!.Url);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("image/png", download.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Uploading_non_image_is_rejected()
    {
        var response = await PostFileAsync(1, "notes.txt", "hello"u8.ToArray(), "text/plain");

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task Uploading_to_missing_listing_returns_not_found()
    {
        var response = await PostFileAsync(9999, "pic.png", PngBytes, "image/png");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<HttpResponseMessage> PostFileAsync(int listingId, string name, byte[] bytes, string mediaType)
    {
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
        content.Add(file, "file", name);

        return await _client.PostAsync($"/api/listings/{listingId}/images", content);
    }
}
