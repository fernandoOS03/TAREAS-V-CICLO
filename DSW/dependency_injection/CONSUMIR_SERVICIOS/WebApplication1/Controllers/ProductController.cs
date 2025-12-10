using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using WebApplication1.Models;
using System.Text;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private readonly string urlBase = "https://localhost:7262/api/Product";

        async Task<List<Product>> listProducts()
        {
            List<Product> list = new List<Product>();
            using(var client = new HttpClient()) {
                client.BaseAddress = new Uri(urlBase);
                HttpResponseMessage response = await client.GetAsync("");
                string apiResponse = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Product>>(apiResponse).ToList();
            }

            return list;
        }

        async Task<List<Category>> listCategories()
        {
            List<Category> list = new List<Category>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                HttpResponseMessage response = await client.GetAsync("Product/ListCategories");
                string apiResponse = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Category>>(apiResponse).ToList();
            }

            return list;
        }

        async Task<List<Supplier>> listSuppliers()
        {
            List<Supplier> list = new List<Supplier>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                HttpResponseMessage response = await client.GetAsync("Product/ListSuppliers");
                string apiResponse = await response.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<Supplier>>(apiResponse).ToList();
            }

            return list;
        }

        async Task<Product> findProduct(int ProductId)
        {
            Product product = new Product();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                HttpResponseMessage response = await client.GetAsync("Product/FindProduct/"+ProductId);
                string apiResponse = await response.Content.ReadAsStringAsync();
                product = JsonConvert.DeserializeObject<Product>(apiResponse);
            }

            return product;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> temporal = await listProducts();

            return View(await Task.Run(() => temporal));
        }

        public async Task<IActionResult> Create()
        {
            var suppliers = await listSuppliers();
            var categories = await listCategories();

            ViewBag.suppliers = new SelectList(suppliers, "SupplierID", "CompanyName", "");
            ViewBag.categories = new SelectList(categories, "CategoryID", "CategoryName", "");

            return View(await Task.Run(() => new Product()));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            string mensaje = "";

            using(var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                StringContent content = new StringContent(
                    JsonConvert.SerializeObject(product).ToString(),
                    Encoding.UTF8, 
                    "application/json"
                );
                HttpResponseMessage response = await client.PostAsync("", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                Response resp = JsonConvert.DeserializeObject<Response>(apiResponse);
                mensaje = resp.message;
            }

            ViewBag.mensaje = mensaje;
            return View(await Task.Run(() => product));
        }

        public async Task<IActionResult> Edit(int ProductId)
        {
            var product = await findProduct(ProductId);
            var suppliers = await listSuppliers();
            var categories = await listCategories();

            ViewBag.suppliers = new SelectList(suppliers, "SupplierID", "CompanyName", product.SupplierID);
            ViewBag.categories = new SelectList(categories, "CategoryID", "CategoryName", product.CategoryID);

            return View(await Task.Run(() => product));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                StringContent content = new StringContent(
                    JsonConvert.SerializeObject(product).ToString(),
                    Encoding.UTF8,
                    "application/json"
                );
                HttpResponseMessage response = await client.PutAsync("", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                Response resp = JsonConvert.DeserializeObject<Response>(apiResponse);
                mensaje = resp.message;
            }

            ViewBag.mensaje = mensaje;
            return View(await Task.Run(() => product));
        }

        public async Task<IActionResult> Delete(int ProductId)
        {
            var product = await findProduct(ProductId);
            return View(await Task.Run(() => product));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Product product)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(urlBase);
                HttpResponseMessage response = await client.DeleteAsync("Product/" + product.ProductId);
                string apiResponse = await response.Content.ReadAsStringAsync();
                Response resp = JsonConvert.DeserializeObject<Response>(apiResponse);
                mensaje = resp.message;
            }

            TempData["mensaje"] = mensaje;
            return RedirectToAction("Index");
        }
  
    
    }
}
