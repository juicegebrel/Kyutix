using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Forms;

namespace Kyutix.Services;

public class ImageUploadService(HttpClient http, IConfiguration config, ILogger<ImageUploadService> log)
{
    public const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    public async Task<(string? Url, string? Error)> SaveAsync(IBrowserFile file)
    {
        if (file.Size > MaxBytes)
            return (null, "That photo is too big - please keep it under 5 MB.");

        byte[] bytes;
        try
        {
            await using var stream = file.OpenReadStream(MaxBytes);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            bytes = ms.ToArray();
        }
        catch (IOException)
        {
            return (null, "We couldn't read that file. Please try another photo.");
        }

        var type = Detect(bytes);
        if (type is null)
            return (null, "Please upload a JPG, PNG or WebP photo.");

        var baseUrl = config["Supabase:Url"]?.TrimEnd('/');
        var key = config["Supabase:SecretKey"];
        var bucket = config["Supabase:Bucket"] ?? "design-images";
        if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(key))
            return (null, "Image storage isn't configured yet.");

        var name = $"{Guid.NewGuid():N}{type.Value.Ext}";
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/storage/v1/object/{bucket}/{name}");
        request.Headers.Add("apikey", key);
        if (key.StartsWith("eyJ")) // legacy JWT-style keys also expect a Bearer header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Content = new ByteArrayContent(bytes);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(type.Value.ContentType);

        try
        {
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                log.LogError("Supabase upload failed: {Status} {Body}", (int)response.StatusCode, await response.Content.ReadAsStringAsync());
                return (null, "We couldn't upload that photo right now. Please try again.");
            }
        }
        catch (HttpRequestException ex)
        {
            log.LogError(ex, "Supabase upload failed");
            return (null, "We couldn't reach image storage. Please try again.");
        }

        return ($"{baseUrl}/storage/v1/object/public/{bucket}/{name}", null);
    }

    private static (string Ext, string ContentType)? Detect(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return (".jpg", "image/jpeg");
        if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return (".png", "image/png");
        if (b.Length >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
                           && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return (".webp", "image/webp");
        return null;
    }
}