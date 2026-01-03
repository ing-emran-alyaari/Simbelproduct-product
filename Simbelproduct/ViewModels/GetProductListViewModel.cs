using Microsoft.Extensions.Localization;

namespace Simbelproduct.ViewModels
{
    public class GetProductListViewModel: LocalizationOptions
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Praice { get; set; }
    }
}
