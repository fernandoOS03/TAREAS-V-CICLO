using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IProductService
    {
        IEnumerable<Product> listProducts();
        IEnumerable<Product> filterProducts(string ProductName);
        string insertProduct(Product product);
        string updateProduct(Product product);
        string deleteProduct(int ProductId);
    }
}
