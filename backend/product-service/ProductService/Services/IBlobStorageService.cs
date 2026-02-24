namespace ProductService.Services;

public interface IBlobStorageService
{
    Task<string> UploadImageAsync(Stream imageStream, string fileName);
    Task DeleteImageAsync(string blobName);
    Task<string> GetImageUrlAsync(string blobName);
}
