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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");

        private void button2_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            TxtLoginPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        //Metodo para validar si los campos estan completados
        private bool emptyFields()
        {
            if (TxtLogin.Text == "" || TxtLoginPassword.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(emptyFields())
            {
                MessageBox.Show("All fields are required", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //validamos que no haya una conexion abierta
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        //abrimos la conexion
                        connect.Open();
                        //crear el comando que queremos ejecutar
                        string selectAccount = "SELECT * FROM users WHERE username = @usern AND password = @pass AND status = @status";
                        //debemos crear un objeto de tipo SqlCommand, para poder ejecutar el comando
                        using (SqlCommand comando = new SqlCommand(selectAccount, connect))
                        {
                            //debemos pasar los datos variables al comando
                            comando.Parameters.AddWithValue("@usern", TxtLogin.Text.Trim());
                            comando.Parameters.AddWithValue("@pass", TxtLoginPassword.Text.Trim());
                            comando.Parameters.AddWithValue("@status", "Active");

                            //como queremos traer datos desde la tabla (SELECT)
                            //debemos poder capturar esa informacion
                            SqlDataAdapter adapter = new SqlDataAdapter(comando);
                            //debemos convertir este dataset a un formato que podamos
                            //manipular en C#
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            //debemos verificar si se trajo algo
                            if(table.Rows.Count > 0)
                            {
                                MessageBox.Show("Login Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                //nos movemos al panel principal
                                AdminMainForm frm = new AdminMainForm();
                                frm.Show();
                                //ocultamos el formulario de login
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect username/password or needs Admin Approval", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message + ex.StackTrace);
                    }
                    finally
                    {
                        //siempre debemos cerrar la conexion a la BD
                        connect.Close();
                    }
                }
            }
        }
    }
}
