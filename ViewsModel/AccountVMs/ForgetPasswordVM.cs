using System.ComponentModel.DataAnnotations;

namespace Bilet17.ViewModels.AccountVMs
{
    public class ForgetPasswordVM
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
