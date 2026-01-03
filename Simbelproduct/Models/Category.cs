using Simbelproduct.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Simbelproduct.Models
{
    public class Category :LocalizableEntity
    {
        [Key]
        public int Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }

        public ICollection<Product> products { get; set; }= new HashSet<Product>();
       
    }
}
