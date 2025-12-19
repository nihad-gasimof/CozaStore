using CozaStore.Base;

namespace CozaStore.Models
{
    public class ProductImage: BaseEntity
    {
        public string ImagePath { get; set; }

        public string ProductId { get; set; }
        public Product Product { get; set; }
    }
}
