using InventoryHub.Api.DAL.Data;
using InventoryHub.Api.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Api.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            var result = await _context.Categories.AsNoTracking().ToListAsync();
            return result;
        }
    }
}
