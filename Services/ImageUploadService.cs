using Microsoft.AspNetCore.Components.Forms;

namespace Kyutix.Services;

/// <summary>Saves artist photo uploads to the /uploads folder (outside wwwroot) after basic validation.</summary>
public class ImageUploadService(IWebHostEnvironment env)
{
    public const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    public string UploadsPath => Path.Combine(env.ContentRootPath, "uploads");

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

        var ext = DetectExtension(bytes);
        if (ext is null)
            return (null, "Please upload a JPG, PNG or WebP photo.");

        Directory.CreateDirectory(UploadsPath);
        var name = $"{Guid.NewGuid():N}{ext}";
        await File.WriteAllBytesAsync(Path.Combine(UploadsPath, name), bytes);
        return ($"/uploads/{name}", null);
    }

    /// <summary>Checks the real file signature (not the client-supplied name or content type).</summary>
    private static string? DetectExtension(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b.Length >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
                           && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return ".webp";
        return null;
    }
}
