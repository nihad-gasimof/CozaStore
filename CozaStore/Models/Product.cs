using CozaStore.Base;
using CozaStore.Models.Enums;
using System.Drawing;

namespace CozaStore.Models
{
    public class Product: BaseEntity 

    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public CozaStore.Models.Enums.Size Size { get; set; }
        public CozaStore.Models.Enums.Color Color { get; set; }
        public List<Category> Category { get; set; }
        public List<ProductImage> Images { get; set; }
    }
}
