using Microsoft.AspNetCore.Mvc;
using Simbelproduct.Helpers;
using Simbelproduct.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simbelproduct.ViewModels
{
    public class AddProductViewModl : LocalizableEntity
    {
       

        [Required(ErrorMessage = "NameEnIsRequired") ]
        [Remote("IsProductNameEnNameArPraiceExist", "Product", HttpMethod = "Post", ErrorMessage = "NameEnIsAlreadyExist")]
        public required string NameEn { get; set; }

        [Required(ErrorMessage = "NameArIsRequired") ]
        [Remote("IsProductNameEnNameArPraiceExist", "Product", HttpMethod = "Post", ErrorMessage = "NameArIsAlreadyExist")]
        public required string NameAr { get; set; }
        [Required(ErrorMessage = "PraiceIsRequired")]
        [Range(1, double.MaxValue, ErrorMessage = "RingPraice")]
        //[Remote("IsProductNameEnNameArPraiceExist", "Product", HttpMethod = "Post", ErrorMessage = "praice is already Exist")]
        public int Praice { get; set; }
        [NotMapped]
        public List<IFormFile>? Files { get; set; }

        public int CategoryId { get; set; }

        //[ForeignKey(nameof(CategoryId))]
        //public Category? Category { get; set; }
    }
}
