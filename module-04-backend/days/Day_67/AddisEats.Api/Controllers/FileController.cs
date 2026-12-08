using AddisEats.Api.DTOs;
using AddisEats.Api.Services.FileService;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileStorage _storage;

    public FileController(IFileStorage fileStorage)
    {
        _storage = fileStorage;
    }
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)] // Limit file size to 5 MB  
    public async Task<IActionResult> UploadFile(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Please select a file to upload.");
        }
        if (file.Length > 5 * 1024 * 1024) // Check if file size exceeds 5 MB
        {
            return BadRequest("File size exceeds the limit of 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Only JPG, JPEG, PNG, and WebP files are allowed.");
        }

        var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/webp" };

        if (!allowedMimeTypes.Contains(file.ContentType))
        {
            return BadRequest("Only JPG, JPEG, PNG, and WebP files are allowed.");
        }

        await using var stream = file.OpenReadStream();

        var header = new byte[12];

        var bytesRead = await stream.ReadAsync(header.AsMemory(), cancellationToken);  

        var isValidImage = extension switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 && header.Take(3).SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF }),
            ".png" => bytesRead >= 4 && header.Take(4).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
            ".webp" => bytesRead >= 12 && header.Take(4).SequenceEqual(new byte[] { 0x52, 0x49, 0x46, 0x46 }) && header.Skip(8).Take(4).SequenceEqual(new byte[] { 0x57, 0x45, 0x42, 0x50 }),
            _ => false
        };

        if (!isValidImage)
        {
            return BadRequest("The uploaded file is not a valid image.");
        }

        var strongFileName = $"{Guid.NewGuid()}{extension}";

        stream.Position = 0;

        await _storage.SaveAsync(stream, strongFileName, cancellationToken);

        var response = new UploadFileResponseDTO
        {
            FileName = strongFileName
        };

        return CreatedAtAction(nameof(DownloadFile), new { fileName = strongFileName }, response);
    }

    [HttpGet("{fileName}")]
    public async Task<IActionResult> DownloadFile(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

        if(Path.GetFileName(fileName) != fileName || !Guid.TryParse(nameWithoutExtension, out _) || !allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file name.");
        }

        var stream = await _storage.OpenAsync(fileName, HttpContext.RequestAborted);

        if(stream == null)
        {
            return NotFound();
        }

        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

        Response.Headers.CacheControl = "public, max-age=604800";

        return File(stream, contentType);
    }
}