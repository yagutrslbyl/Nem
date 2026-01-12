using Nem.Models.Base;

namespace Nem.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}
