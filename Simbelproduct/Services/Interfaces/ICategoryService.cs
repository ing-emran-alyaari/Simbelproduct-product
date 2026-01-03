using Simbelproduct.Data;
using Simbelproduct.Models;

using Simbelproduct.Services.Interfaces;

namespace Simbelproduct.Services.Interfaces
{
   

    public interface ICategoryService
    {

        public Task<List<Category?>> GetCategoriesAsync();
    }
}
