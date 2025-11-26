using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagement
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private readonly SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");

        private void BtnRegisterToLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            TxtRegisterPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
            TxtRegisterConfirmPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        //metodo para validar que los campos esten completos
        private bool emptyFields()
        {
            if(TxtRegisterPassword.Text == "" || TxtRegisterConfirmPassword.Text == "" || TxtuserName.Text == "")
            {
                return true;
            }
            return false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //validamos si la conexion esta cerrada
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        //abrir la conexion
                        connect.Open();
                        //validar si ya hay un usuario con ese username
                        string selectUserName = "SELECT * FROM users WHERE username = @usern";
                        using (SqlCommand checkUser = new SqlCommand(selectUserName, connect))  
                        {
                            checkUser.Parameters.AddWithValue("@usern", TxtuserName.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if(table.Rows.Count > 0) //si trajo un usuario con ese username
                            {
                                MessageBox.Show("This username already exists", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(TxtRegisterPassword.Text != TxtRegisterConfirmPassword.Text)
                            {
                                MessageBox.Show("Password doesn't match", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(TxtRegisterPassword.Text.Length < 8)
                            {
                                MessageBox.Show("Password must be at least 8 characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                //registrar el usuario
                                string insertUser = "INSERT INTO users (username, password, profile_image, rol, status, date_reg)" +
                                    " VALUES (@usern, @pass, @image, @rol, @status, @date)";

                                using (SqlCommand comando = new SqlCommand(insertUser, connect))
                                {
                                    comando.Parameters.AddWithValue("@usern", TxtuserName.Text.Trim());
                                    comando.Parameters.AddWithValue("@pass", TxtRegisterPassword.Text.Trim());
                                    comando.Parameters.AddWithValue("@image", "");
                                    comando.Parameters.AddWithValue("@rol", "Cashier");
                                    comando.Parameters.AddWithValue("@status", "Approval");
                                    comando.Parameters.AddWithValue("@date", DateTime.Today);

                                    //para escribir en la tabla usamos lo siguiente
                                    string answer = comando.ExecuteNonQuery() == 1 ? "OK" : "Error, cannot insert user";

                                    if(answer == "OK")
                                    {
                                        MessageBox.Show("Registration Completed!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        LoginForm loginForm = new LoginForm();
                                        loginForm.Show();
                                        this.Hide();
                                    }
                                    else
                                    {
                                        MessageBox.Show(answer, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message + ex.StackTrace);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }
    }
}
