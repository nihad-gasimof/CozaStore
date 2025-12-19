using CozaStore.Base;

namespace CozaStore.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }


    }
}
