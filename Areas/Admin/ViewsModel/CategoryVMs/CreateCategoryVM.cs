using System.ComponentModel.DataAnnotations;

namespace Bilet17.Areas.Admin.ViewModels.CategoryVMs
{
    public class CreateCategoryVM
    {
        [Required(ErrorMessage = "Bosh ola bilmez")]
        public string Name { get; set; }
    }
}
