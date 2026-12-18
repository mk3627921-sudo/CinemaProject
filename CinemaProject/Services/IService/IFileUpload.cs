namespace CinemaProject.Services.IService;

public interface IFileUpload
{
    string GetFileName(string filename);
    string GetFilePath(string filename, FileType filetype, EntityType entitytype);
    Task UploadAsync(string filepath, IFormFile File);

}
