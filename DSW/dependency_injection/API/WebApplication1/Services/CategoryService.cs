using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Repositories;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class CategoryService: ICategoryService
    {
        private readonly IConfiguration _configuration;

        public CategoryService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IEnumerable<Category> listCategories()
        {
            List<Category> temporal = new List<Category>();

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlCommand command = new SqlCommand("sp_list_categories", con);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Category
                    {
                        CategoryID = reader.GetInt32(0),
                        CategoryName = reader.GetString(1)
                    });
                }
                reader.Close();
            }

            return temporal;
        }
    }
}
