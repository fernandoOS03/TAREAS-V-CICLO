using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface ISupplierService
    {
        IEnumerable<Supplier> listSuppliers();
    }
}
