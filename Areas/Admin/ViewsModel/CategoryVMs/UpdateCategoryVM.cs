using System.ComponentModel.DataAnnotations;

namespace Bilet17.Areas.Admin.ViewModels.CategoryVMs
{
    public class UpdateCategoryVM
    {
        [Required(ErrorMessage = "Bosh ola bilmez!")]
        public string Name { get; set; }
    }
}
