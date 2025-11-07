namespace Simbelproduct.Services.Interfaces
{
    public interface IFileService
    {
        public Task<string> Upload(IFormFile file, string location);
        public bool DeletePhysicalFile(String? path);

    }
}
