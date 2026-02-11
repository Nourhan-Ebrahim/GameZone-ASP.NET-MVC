

using Microsoft.AspNetCore.Http;

namespace GameZone.BLL.Services.Interfaces
{
    public interface IAttachmentService
    {
        //Upload
        public string? Upload(IFormFile file, string FolderName);

        //Delete
        public bool Delete(string Pathfile);
    }
}
