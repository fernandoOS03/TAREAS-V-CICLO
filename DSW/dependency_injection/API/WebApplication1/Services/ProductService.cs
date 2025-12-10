using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Repositories;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class ProductService : IProductService
    {
        private readonly IConfiguration _configuration;

        public ProductService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string deleteProduct(int ProductId)
        {
            string resp = "";

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    SqlCommand command = new SqlCommand("sp_delete_product", con);
                    command.Transaction = transaction;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductId);

                    int filas = command.ExecuteNonQuery();
                    resp = filas > 0 ? "Se eliminó producto con éxito!" : "Hubo un problema en la eliminación!";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    resp = ex.Message;
                    transaction.Rollback();
                    throw;
                }
            }
            return resp;
        }

        public IEnumerable<Product> filterProducts(string ProductName)
        {
            List<Product> temporal = new List<Product>();

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlCommand command = new SqlCommand("sp_filter_products", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductName", ProductName);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Product
                    {
                        ProductId = reader.GetInt32(0),
                        ProductName = reader.GetString(1),
                        QuantityPerUnit = reader.GetString(2),
                        UnitPrice = reader.GetDecimal(3),
                        UnitsInStock = reader.GetInt16(4),
                        UnitsOnOrder = reader.GetInt16(5),
                        SupplierID = reader.GetInt32(6),
                        CategoryID = reader.GetInt32(7)
                    });
                }
                reader.Close();
            }

            return temporal;
        }

        public string insertProduct(Product product)
        {
            string resp = "";

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    SqlCommand command = new SqlCommand("sp_insert_product", con);
                    command.Transaction = transaction;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@QuantityPerUnit", product.QuantityPerUnit);
                    command.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                    command.Parameters.AddWithValue("@UnitsInStock", product.UnitsInStock);
                    command.Parameters.AddWithValue("@UnitsOnOrder", product.UnitsOnOrder);
                    command.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);

                    int filas = command.ExecuteNonQuery();
                    resp = filas > 0 ? "Se registró producto con éxito!" : "Hubo un problema en el registro!";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    resp = ex.Message;
                    transaction.Rollback();
                    throw;
                }
            }
            return resp;
        }

        public IEnumerable<Product> listProducts()
        {
            List<Product> temporal = new List<Product>();

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlCommand command = new SqlCommand("sp_list_products", con);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Product
                    {
                        ProductId = reader.GetInt32(0),
                        ProductName = reader.GetString(1),
                        QuantityPerUnit = reader.GetString(2),
                        UnitPrice = reader.GetDecimal(3),
                        UnitsInStock = reader.GetInt16(4),
                        UnitsOnOrder = reader.GetInt16(5),
                        SupplierID = reader.GetInt32(6),
                        CategoryID = reader.GetInt32(7)
                    });
                }
                reader.Close();
            }

            return temporal;
        }

        public string updateProduct(Product product)
        {
            string resp = "";

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    SqlCommand command = new SqlCommand("sp_update_product", con);
                    command.Transaction = transaction;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", product.ProductId);
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@QuantityPerUnit", product.QuantityPerUnit);
                    command.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                    command.Parameters.AddWithValue("@UnitsInStock", product.UnitsInStock);
                    command.Parameters.AddWithValue("@UnitsOnOrder", product.UnitsOnOrder);
                    command.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);

                    int filas = command.ExecuteNonQuery();
                    resp = filas > 0 ? "Se actualizó producto con éxito!" : "Hubo un problema en la actualización!";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    resp = ex.Message;
                    transaction.Rollback();
                    throw;
                }
            }
            return resp;
        }
    }
}
