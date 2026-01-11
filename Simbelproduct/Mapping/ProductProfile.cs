using AutoMapper;
using Simbelproduct.Models;
using Simbelproduct.ViewModels;

namespace Simbelproduct.Mapping
{
    public class ProductProfile:Profile
    {
        public ProductProfile() {

            CreateMap<AddProductViewModl, Product>()
            //.ForMember(des => des.ProductsImagescs, opt => opt.MapFrom(src => src.Name))
            //.ForMember(des => des.Praice, opt => opt.MapFrom(src => src.Name))
            ;
        
        }

    }
}
