namespace AddisEats.Api.Services.FileService;

public interface IFileStorage
{
    Task SaveAsync(Stream content, string fileName,CancellationToken cancellationToken);
    Task<Stream?> OpenAsync(string fileName, CancellationToken cancellationToken);
}