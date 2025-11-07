using System.ComponentModel.DataAnnotations;

namespace Simbelproduct.Models
{
    public class Category 
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }

        public ICollection<Product> products { get; set; }= new HashSet<Product>();
       
    }
}
