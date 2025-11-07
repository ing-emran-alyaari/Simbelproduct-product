using Microsoft.AspNetCore.Mvc;
using Simbelproduct.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simbelproduct.ViewModels
{
    public class AddProductViewModl
    {
       

        [Required]
        [Remote("IsProductNameExist", "Product", HttpMethod = "Post", ErrorMessage = "Name is already Exist")]
        public required string Name { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Min valiu is 1 and max value is 50000 ")]
        //[Remote("IsProductNameExist", "Product", HttpMethod = "Post", ErrorMessage = "praice is already Exist")]
        public int Praice { get; set; }
        [NotMapped]
        public List<IFormFile>? Files { get; set; }

        public int CategoryId { get; set; }

        //[ForeignKey(nameof(CategoryId))]
        //public Category? Category { get; set; }
    }
}
