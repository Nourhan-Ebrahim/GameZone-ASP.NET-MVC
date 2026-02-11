
using GameZone.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace GameZone.BLL.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
      

        public string? Upload(IFormFile file, string FolderName)
        {
            //Check Extention

            List<string> allowedExtentions = [".jpg", ".jpeg", ".png"];
            //Check size ==>2MB
            const int  maxSize=2*1024*1024;
         var extension=   Path.GetExtension(file.FileName);//Split 
            if (!allowedExtentions.Contains(extension)) return null;
            if (file.Length > maxSize ||file.Length==0) return null;
            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", FolderName);
            var fileName=$"{Guid.NewGuid()}-{file.FileName}";
            var filePath= Path.Combine(FolderPath, fileName);
            using FileStream FS = new FileStream(filePath, FileMode.Create);
            file.CopyTo(FS);
            return fileName;
        }
        public bool Delete(string Pathfile)
        {
            if (File.Exists(Pathfile))
            {
                File.Delete(Pathfile);
                return true;
            }
            return false;
        }
    }
}
