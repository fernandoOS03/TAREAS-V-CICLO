using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;
        private readonly ISupplierService supplierService;

        public ProductController(
                IProductService productService,
                ICategoryService categoryService,
                ISupplierService supplierService
            )
        {
            this.productService = productService;
            this.categoryService = categoryService;
            this.supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            return Ok(await Task.Run(() => productService.listProducts()));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            string mensaje = productService.insertProduct(product);

            return Ok(new { message = mensaje });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Product product)
        {
            string mensaje = productService.updateProduct(product);

            return Ok(new { message = mensaje });
        }

        [HttpDelete("{ProductId:int}")]
        public async Task<IActionResult> Delete(int ProductId)
        {
            string mensaje = productService.deleteProduct(ProductId);

            return Ok(new { message = mensaje });
        }
    }
}
