using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace PaaPindenBlazor.Services
{
    public class FileModelService : IFileModelService
    {
        private readonly IWebHostEnvironment _webHostEnviroment;
        private string? _folderPath = "";
        private string _folderName = "images";

        public FileModelService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnviroment = webHostEnvironment;
            _folderPath = Path.Combine(_webHostEnviroment.WebRootPath, _folderName);
        }

        private string SetFilePath(IFormFile formFile)
        {
            Directory.CreateDirectory(_folderPath);

            int imageNameNum = 1;
            string imageName = $"{imageNameNum}";
            List<List<string>> splitImageFilePath = Directory.GetFiles(_folderPath)
                .Select(s => s.Split('.').ToList())
                .ToList(); 
            List<string> imageNames = splitImageFilePath
                .Select(s => {
                    int count = s.Count;
                    return s[s.Count - 2];
                })//got rid of the file extension. 
                .Select(s => s.Split('\\').Last()) //got rid of the path thereto. 
                .ToList();
            while (imageNames.Contains(imageName))
            {
                imageNameNum++;
                imageName = $"{imageNameNum}";
            }

            string fileExtension = formFile.FileName.Split('.').Last();
            return Path.Combine(_folderPath, $"{imageName}.{fileExtension}");
        }

        private string SetFilePath(IBrowserFile browserFile)
        {
            Directory.CreateDirectory(_folderPath);

            int imageNameNum = 1;
            string imageName = $"{imageNameNum}";
            List<List<string>> splitImageFilePath = Directory.GetFiles(_folderPath)
                .Select(s => s.Split('.').ToList())
                .ToList();
            List<string> imageNames = splitImageFilePath
                .Select(s => {
                    int count = s.Count;
                    return s[s.Count - 2];
                })//got rid of the file extension. 
                .Select(s => s.Split('\\').Last()) //got rid of the path thereto. 
                .ToList();
            while (imageNames.Contains(imageName))
            {
                imageNameNum++;
                imageName = $"{imageNameNum}";
            }

            string fileExtension = browserFile.Name.Split('.').Last();
            return Path.Combine(_folderPath, $"{imageName}.{fileExtension}");
        }

        public async Task<string> UploadFileAsync(IFormFile formFile)
        {
            string filePath = SetFilePath(formFile);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(stream);

            return filePath;
        }

        public async Task<string> UploadFileAsync(IBrowserFile browserFile)
        {
            string filePath = SetFilePath(browserFile);

            await using var browserStream = browserFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await browserStream.CopyToAsync(stream);

            return filePath;
        }

        public async Task UpdateFileAsync(IFormFile formFile, string filePath)
        {
            Directory.CreateDirectory(_folderPath);

            File.Delete(filePath);
            await using FileStream stream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(stream);
        }

        public async Task UpdateFileAsync(IBrowserFile browserFile, string filePath)
        {
            Directory.CreateDirectory(_folderPath);

            File.Delete(filePath);
            await using var browserStream = browserFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await browserStream.CopyToAsync(stream);
        }

        public async Task<string> GetFilePathWithVersionAsync(string filePath)
        {
            var version = File.GetLastWriteTimeUtc(filePath).Ticks;
            string fileName = filePath.Split('\\').Last();
            return $"/{_folderName}/{fileName}?v={version}";
        }

        public async Task DeleteFileAsync(string filePath)
        {
            Directory.CreateDirectory(_folderPath);
            File.Delete(filePath);
        }
    }
}
