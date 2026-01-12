using Nem.Models;

namespace Nem.ViewModels
{
    public class ProductCreateVM
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public IFormFile ImageUrl { get; set; }
        public int CategoryId { get; set; }

 
    }
}
