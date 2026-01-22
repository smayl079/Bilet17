using Bilet17.Models;

namespace Bilet17.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
