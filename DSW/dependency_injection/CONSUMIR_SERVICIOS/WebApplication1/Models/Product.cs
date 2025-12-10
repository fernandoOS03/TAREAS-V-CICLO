using System.ComponentModel;

namespace WebApplication1.Models
{
    public class Product
    {
		[DisplayName("Id")]
        public int ProductId { get; set; }

		[DisplayName("Product")]
		public string ProductName { get; set; }

        [DisplayName("Quantity per Unit")]
        public string QuantityPerUnit { get; set; }

        [DisplayName("Unit Price")]
        public decimal UnitPrice { get; set; }

        [DisplayName("Units in Stock")]
        public int UnitsInStock { get; set; }

        [DisplayName("Units on Order")]
        public int UnitsOnOrder { get; set; }
		public int SupplierID { get; set; }
		public int CategoryID { get; set; }
    }
}
