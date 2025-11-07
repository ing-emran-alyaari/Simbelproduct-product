using Microsoft.AspNetCore.Hosting;
using Simbelproduct.Models;
using Simbelproduct.Services.Interfaces;
using System.IO;

namespace Simbelproduct.Services.Implementations
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        public FileService(IWebHostEnvironment webHostEnvironment)
        {
               _webHostEnvironment= webHostEnvironment ;
        }

        public async Task<string> Upload(IFormFile file ,string location)
            {
            try {
            var path= _webHostEnvironment.WebRootPath + "/" + location;
            var extention=Path.GetExtension(file.FileName);
            var fileName=Guid.NewGuid().ToString().Replace("-",string.Empty)+extention;
                    if(!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path); 
                    }
              using (FileStream fileStream = File.Create(path + fileName)) 
              {        
                await file.CopyToAsync(fileStream);
                fileStream.Flush();
                        return $"{location}/{fileName}";

              }           
            }
            catch(Exception ex) {
                return ex.Message +"--"+ ex.InnerException;
            }
        }

        public bool DeletePhysicalFile(string? path)
        { 
            var DirectoryPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot"+ path);
            if (File.Exists(DirectoryPath)) { 
            
            File.Delete(DirectoryPath);
                return true;
            }
         return false;
        }
    }
}
