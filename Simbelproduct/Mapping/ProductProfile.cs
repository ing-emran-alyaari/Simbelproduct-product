using AutoMapper;
using Simbelproduct.Models;
using Simbelproduct.ViewModels;

namespace Simbelproduct.Mapping
{
    public class ProductProfile:Profile
    {
        public ProductProfile() {

            CreateMap<AddProductViewModl, Product>();

            CreateMap<Product, GetProductListViewModel>()
            .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Localize(src.NameAr, src.NameEn)));

           
            //.ForMember(des => des.Praice, opt => opt.MapFrom(src => src.Name))
            
        
        }

    }
}
