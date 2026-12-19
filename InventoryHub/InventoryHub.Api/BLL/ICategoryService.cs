using InventoryHub.Api.DAL.Model;

namespace InventoryHub.Api.BLL
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}
