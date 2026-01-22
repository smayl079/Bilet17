namespace Bilet17.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> ReadFile(string path);
    }
}
