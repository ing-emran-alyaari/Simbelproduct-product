using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Simbelproduct.Helpers;
using Simbelproduct.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simbelproduct.ViewModels
{
    public class AddCategoryViewModel : LocalizableEntity
    {

        [Required(ErrorMessage = "NameEnIsRequired")]
        [Remote("IsProductNameEnNameArPraiceExist", "Product", HttpMethod = "Post", ErrorMessage = "NameEnIsAlreadyExist")]
        public required string NameEn { get; set; }

        [Required(ErrorMessage = "NameArIsRequired")]
        [Remote("IsProductNameEnNameArPraiceExist", "Product", HttpMethod = "Post", ErrorMessage = "NameArIsAlreadyExist")]
        public required string NameAr { get; set; }
       
    }
}
