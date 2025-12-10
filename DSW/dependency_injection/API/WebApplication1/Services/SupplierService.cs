using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Repositories;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class SupplierService: ISupplierService
    {
        private readonly IConfiguration _configuration;

        public SupplierService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IEnumerable<Supplier> listSuppliers()
        {
            List<Supplier> temporal = new List<Supplier>();

            using (SqlConnection con = new SqlConnection(_configuration["ConnectionStrings:conexion1"]))
            {
                con.Open();
                SqlCommand command = new SqlCommand("sp_list_suppliers", con);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Supplier
                    {
                        SupplierID = reader.GetInt32(0),
                        CompanyName = reader.GetString(1)
                    });
                }
                reader.Close();
            }

            return temporal;
        }
    }
}
