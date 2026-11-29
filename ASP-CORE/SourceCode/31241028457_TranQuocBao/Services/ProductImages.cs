namespace _31241028457_TranQuocBao.Services;

public class ProductImages(IWebHostEnvironment environment, ILogger<ProductImages> logger)
{
    public const string Placeholder = "/images/no-image.jpg";
    public const int MaximumBytes = 4 * 1024 * 1024;

    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file.Length is < 12 or > MaximumBytes)
            throw new InvalidDataException("Ảnh phải có dung lượng tối đa 4 MB.");
        await using var input = file.OpenReadStream();
        var header = new byte[12];
        await input.ReadExactlyAsync(header);
        var ext = header switch
        {
            [0xFF, 0xD8, 0xFF, ..] => ".jpg",
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] => ".png",
            [(byte)'R', (byte)'I', (byte)'F', (byte)'F', _, _, _, _, (byte)'W', (byte)'E', (byte)'B', (byte)'P'] => ".webp",
            _ => throw new InvalidDataException("Chỉ nhận ảnh JPG, PNG hoặc WebP.")
        };
        var folder = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{ext}";
        var url = $"/uploads/{name}";
        try
        {
            await using var output = File.Create(Path.Combine(folder, name));
            await output.WriteAsync(header);
            await input.CopyToAsync(output);
        }
        catch
        {
            DeleteUpload(url);
            throw;
        }
        return url;
    }

    public void DeleteUpload(string? url)
    {
        if (url is null || !url.StartsWith("/uploads/", StringComparison.Ordinal)) return;
        var name = url["/uploads/".Length..];
        if (name != Path.GetFileName(name) || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _)) return;
        try { File.Delete(Path.Combine(environment.WebRootPath, "uploads", name)); }
        catch (IOException) { logger.LogWarning("Could not remove an unused product image."); }
        catch (UnauthorizedAccessException) { logger.LogWarning("Could not remove an unused product image."); }
    }
}
