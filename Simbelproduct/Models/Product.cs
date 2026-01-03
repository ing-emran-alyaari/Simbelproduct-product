
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Simbelproduct.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simbelproduct.Models
{
    public class Product: LocalizableEntity
    {
       
        public int Id { get; set; }

        [Required]
        //[Remote("IsProductNameExist", "Product", HttpMethod = "Post", ErrorMessage = "Name is already Exist")]
        public required string NameAr { get; set; }
        public required string NameEn { get; set; }

        //[Range(1, double.MaxValue, ErrorMessage = "Min valiu is 1 and max value is 50000 ")]
        //[Remote("IsProductNameExist", "Product", HttpMethod = "Post", ErrorMessage = "praice is already Exist")]
        public int Praice { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public virtual ICollection<ProductImagescs> ProductsImagescs { get; set; }=new HashSet<ProductImagescs>();
    }
}
