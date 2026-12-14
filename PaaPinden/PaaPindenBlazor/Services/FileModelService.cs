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

        private string SetFileName(IFormFile formFile)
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

            while (imageNames.Contains($"{formFile.FileName.Split('.').First()}{imageName}"))
            {
                imageNameNum++;
                imageName = $"{imageNameNum}";
            }

            string finalImageName = $"{formFile.FileName.Split('.').First()}{imageName}";
            string fileExtension = formFile.FileName.Split('.').Last();
            return Path.Combine($"{finalImageName}.{fileExtension}");
        }

        private string SetFileName(IBrowserFile browserFile)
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

            while (imageNames.Contains($"{browserFile.Name.Split('.').First()}{imageName}"))
            {
                imageNameNum++;
                imageName = $"{imageNameNum}";
            }

            string finalImageName = $"{browserFile.Name.Split('.').First()}{imageName}";
            string fileExtension = browserFile.Name.Split('.').Last();
            return Path.Combine($"{finalImageName}.{fileExtension}");
        }

        public async Task<string> UploadFileAsync(IFormFile formFile)
        {
            string fileName = SetFileName(formFile);
            string filePath = Path.Combine(_folderPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(stream);

            return fileName;
        }

        public async Task<string> UploadFileAsync(IBrowserFile browserFile)
        {
            string fileName = SetFileName(browserFile);
            string filePath = Path.Combine(_folderPath, fileName);

            await using var browserStream = browserFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await browserStream.CopyToAsync(stream);

            return fileName;
        }

        public async Task UpdateFileAsync(IFormFile formFile, string fileName)
        {
            Directory.CreateDirectory(_folderPath);
            string filePath = Path.Combine(_folderPath, fileName);

            File.Delete(filePath);
            await using FileStream stream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(stream);
        }

        public async Task UpdateFileAsync(IBrowserFile browserFile, string fileName)
        {
            Directory.CreateDirectory(_folderPath);
            string filePath = Path.Combine(_folderPath, fileName);

            File.Delete(filePath);
            await using var browserStream = browserFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await browserStream.CopyToAsync(stream);
        }

        public async Task<string> GetFilePathWithVersionAsync(string fileName)
        {
            if (fileName == null) {
                return string.Empty;
            }
            string filePath = Path.Combine(_folderPath, fileName);

            var version = File.GetLastWriteTimeUtc(filePath).Ticks;
            return $"/{_folderName}/{fileName}?v={version}";
        }

        public async Task DeleteFileAsync(string fileName)
        {
            Directory.CreateDirectory(_folderPath);
            string filePath = Path.Combine(_folderPath, fileName);

            File.Delete(filePath);
        }
    }
}
