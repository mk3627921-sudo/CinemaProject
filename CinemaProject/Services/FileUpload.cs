using CinemaProject.Services.IService;

namespace CinemaProject.Services;
 public enum FileType
{
    Img,Pdf,Docs
}
public enum EntityType
{
    Cinema,Actor,ActorSubImages,Moive

}
public class FileUpload : IFileUpload
{
    public string GetFileName(string filename)
    {
        return $"{Guid.NewGuid().ToString()}-{DateTime.UtcNow.ToString("dd-mm-yyyy")}{Path.GetExtension(filename)}";
    }

    public string GetFilePath(string filename,FileType filetype,EntityType entitytype)
    {
        if (filetype == FileType.Img)
        {

            switch (entitytype)
            {
                case EntityType.Cinema:
                   return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Cinema", filename);
                case EntityType.Moive:
                    return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Moive", filename);
                case EntityType.Actor:
                    return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Actor", filename);

                case EntityType.ActorSubImages:
                    return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Actor\\ActorSubImage", filename);
                default:
                    throw new Exception("Invaild Entity Type");
                    
            }
          }

        else
        {
            throw new Exception("Invaild File Type ");
        }
       
    }

    public async Task UploadAsync(string filepath,IFormFile MainImage)
    {

        using (var stream = System.IO.File.Create(filepath))
        {
            await MainImage.CopyToAsync(stream);
        }
      
    }
}
