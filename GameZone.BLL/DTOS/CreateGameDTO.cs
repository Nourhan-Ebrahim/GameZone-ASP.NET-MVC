

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GameZone.BLL.DTOS
{
    public class CreateGameDTO
    {
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please upload a cover image")]
        public IFormFile Cover { get; set; } = default!;
        [Display (Name ="Category")]
        public int CategoryId { get; set; }
        [Display(Name ="SupportedDevices")]
       public List<int> SelectedDevices { get; set; }=new List<int>();
      public  IEnumerable<SelectListItem> Categories { get; set; }=Enumerable.Empty<SelectListItem>();
      public  IEnumerable<SelectListItem> Devices { get; set;} =Enumerable.Empty<SelectListItem>();


    }
}
