using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simbelproduct.Models
{
    public class ProductImagescs
    {
        [Key] 
        public int Id { get; set; }
        public string Path { get; set; }
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
    }
}
