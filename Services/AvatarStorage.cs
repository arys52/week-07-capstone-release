using StbImageSharp;
using StbImageWriteSharp;
using ReadChannels = StbImageSharp.ColorComponents;
using WriteChannels = StbImageWriteSharp.ColorComponents;

namespace StudentDirectory.Services;

public sealed class AvatarStorage(IWebHostEnvironment environment, IConfiguration config, ILogger<AvatarStorage> logger)
{
    public const int MaxBytes = 2 * 1024 * 1024;
    private const int MaxDimension = 2048;
    private const string InvalidImage = "Файлдың мазмұны JPEG немесе PNG суретіне сәйкес келмейді.";
    private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };
    private static readonly byte[] JpegSignature = { 255, 216, 255 };

    private readonly string root = ResolveRoot(environment, config);

    private static string ResolveRoot(IWebHostEnvironment environment, IConfiguration config)
    {
        var storage = Path.GetFullPath(config["Storage:DataDirectory"] ?? "App_Data", environment.ContentRootPath);
        var path = Path.Combine(storage, "uploads");
        var webRoot = Path.GetFullPath(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"));
        var relative = Path.GetRelativePath(webRoot, path);
        if (!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Avatar storage must be outside wwwroot.");
        return path;
    }

    public async Task<(string? Path, string? Error)> SaveAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
            return (null, null);

        if (file.Length is <= 0 or > MaxBytes)
            return (null, "Сурет бос болмауы керек және өлшемі 2 МБ-тан аспауы тиіс.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var (mediaType, signature) = extension switch
        {
            ".jpg" or ".jpeg" => ("image/jpeg", JpegSignature),
            ".png" => ("image/png", PngSignature),
            _ => ("", Array.Empty<byte>())
        };
        if (signature.Length == 0)
            return (null, "Тек .jpg, .jpeg немесе .png кеңейтімдері қабылданады.");

        using var source = new MemoryStream((int)file.Length);
        await file.CopyToAsync(source, cancellationToken);
        if (!string.Equals(file.ContentType, mediaType, StringComparison.OrdinalIgnoreCase) ||
            !source.GetBuffer().AsSpan(0, (int)source.Length).StartsWith(signature))
            return (null, InvalidImage);

        ImageResult image;
        try
        {
            source.Position = 0;
            var info = ImageInfo.FromStream(source);
            if (info is null)
                return (null, InvalidImage);

            if (info.Value.Width is <= 0 or > MaxDimension || info.Value.Height is <= 0 or > MaxDimension)
                return (null, "Суреттің ені мен биіктігі 2048 пиксельден аспауы керек.");

            source.Position = 0;
            image = ImageResult.FromStream(source, ReadChannels.RedGreenBlueAlpha);
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or IOException or OverflowException or IndexOutOfRangeException)
        {
            logger.LogDebug(exception, "Avatar decoding failed.");
            return (null, InvalidImage);
        }

        Directory.CreateDirectory(root);
        var name = Guid.NewGuid().ToString("N") + ".png";
        var destination = Path.Combine(root, name);
        try
        {
            using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            new ImageWriter().WritePng(image.Data, image.Width, image.Height, WriteChannels.RedGreenBlueAlpha, output);
        }
        catch
        {
            Delete("uploads/" + name);
            throw;
        }

        return ("uploads/" + name, null);
    }

    public string? GetFile(string? relativePath)
    {
        const string prefix = "uploads/";
        if (relativePath is null || !relativePath.StartsWith(prefix, StringComparison.Ordinal))
            return null;

        var name = relativePath[prefix.Length..];
        if (!name.EndsWith(".png", StringComparison.Ordinal) || !Guid.TryParseExact(name[..^4], "N", out _))
            return null;

        return Path.Combine(root, name);
    }

    public void Delete(string? relativePath)
    {
        var path = GetFile(relativePath);
        if (path is null)
            return;

        try
        {
            File.Delete(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Could not remove unused avatar {Name}.", Path.GetFileName(path));
        }
    }
}
