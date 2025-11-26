using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace CafeManagement
{
    internal class AdminUserData
    {
        SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");
        
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public DateTime DateRegistered { get; set; }

        //listar los usuarios de la base de datos tabla users
        public List<AdminUserData> UserListData()
        {
            List<AdminUserData> listData = new List<AdminUserData>();

            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM users";

                    using (SqlCommand comando = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = comando.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminUserData userData = new AdminUserData();
                            userData.ID = reader.GetInt32(0);
                            userData.UserName = reader.GetString(1);
                            userData.Password = reader.GetString(2);
                            userData.Image = reader.GetString(3);
                            userData.Role = reader.GetString(4);
                            userData.Status = reader.GetString(5);
                            userData.DateRegistered = reader.GetDateTime(6);

                            listData.Add(userData);
                        }
                    }

                }
                catch (Exception ex)
                {

                    throw;
                }
                finally
                {
                    connect.Close();
                }

                
            }
            return listData;
        }
    }
}
