namespace GiveAID.Services
{
    public interface IFileUploadService
    {
        Task<string?> UploadImageAsync(IFormFile? file, string subfolder);
        void DeleteFile(string? relativeUrl);
    }
}