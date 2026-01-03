using AutoMapper;
using Simbelproduct.Models;
using Simbelproduct.ViewModels;

namespace Simbelproduct.Mapping
{
    public class CategoryProfile:Profile
    {
        public CategoryProfile()
        {
             CreateMap<Category, GetCategoryViewModel>()
            .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Localize(src.NameAr, src.NameEn)));
        }
       
    }
}
