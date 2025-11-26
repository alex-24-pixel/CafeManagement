using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeManagement
{
    internal class AdminProductData
    {
        //obtener la caadena de la conexion de la base de datos
        SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");
        //Estructura de nuestro producto (modelo)
        public int Id { get; set; }
        public string productId { get; set; }
        public string productName { get; set; }
        public string ProductType { get; set; }
        public string Status { get; set; }
        public decimal ProductPrice { get; set; }
        public int Stock { get; set; }
        public string Image { get; set; }
        public DateTime DateInserted { get; set; }
        public DateTime DateUpdated { get; set; }

        //obtener una lista de productos desde la base de datos
        public List<AdminProductData> GetProductList()
        {
            List<AdminProductData> listData = new List<AdminProductData>();

            //query para traer todos los productos
            if (connect.State == System.Data.ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM Products";
                    using (SqlCommand comando = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = comando.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminProductData productData = new AdminProductData();
                            productData.Id = reader.GetInt32(0);
                            productData.productId = reader.GetString(1);
                            productData.productName = reader.GetString(2);
                            productData.ProductType = reader.GetString(3);
                            productData.ProductPrice = reader.GetDecimal(4);
                            productData.Stock = reader.GetInt32(5);
                            productData.Image = reader.GetString(6);
                            productData.DateInserted = reader.GetDateTime(7);
                            productData.DateUpdated = reader.GetDateTime(8);

                            listData.Add(productData);
                        }
                    }

                }
                catch (Exception)
                {
                    throw;
                }
            }
            return listData;
        }
    }
}   
