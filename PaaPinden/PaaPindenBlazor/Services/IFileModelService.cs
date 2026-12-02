using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace PaaPindenBlazor.Services
{
    public interface IFileModelService
    {
        Task<string> UploadFileAsync(IFormFile formFile);
        Task<string> UploadFileAsync(IBrowserFile browserFile);
        Task UpdateFileAsync(IFormFile formFile, string filePath);
        Task UpdateFileAsync(IBrowserFile browserFile, string filePath);
        Task<string> GetFilePathWithVersionAsync(string filePath);
        Task DeleteFileAsync(string filePath);
    }
}
