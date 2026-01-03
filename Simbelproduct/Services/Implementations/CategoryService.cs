using Microsoft.EntityFrameworkCore;
using Simbelproduct.Data;
using Simbelproduct.Models;

using Simbelproduct.Services.Interfaces;

namespace Simbelproduct.Services.Implementations
{

    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            
            return await _context.Category.ToListAsync();
        }

    }
}
