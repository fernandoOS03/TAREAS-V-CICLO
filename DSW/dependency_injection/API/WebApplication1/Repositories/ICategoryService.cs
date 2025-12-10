using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface ICategoryService
    {
        IEnumerable<Category> listCategories();
    }
}
