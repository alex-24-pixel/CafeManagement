using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagement
{
    public partial class AdminUser : UserControl
    {
        public AdminUser()
        {
            InitializeComponent();
            //queremos que inmediatamente se cargue el formulario se carguen los registros
            DisplayUsersData();
        }

        //creamos cadena de conexion a la BD
        SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");
        //crear variables para gestionar la imagen del usuario
        string imagePath = "";
        private int id = 0;
        string prevName = "";


        //metodo para crgar una imagen por defecto, en caso de que el usuario no tenga
        private void setDefaultImage()
        {
            //obtener el directorio donde se está ejecutando la aplicación
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            //obtenemos una ruta donde está guardada la imagen dentro de nuestro proyecto ejecutable
            imagePath = Path.Combine(currentDirectory, "no-image-available.png");
        }

        //metodo para traer todos los usuarios de la tabla users
        private void DisplayUsersData()
        {
            AdminUserData userData = new AdminUserData();
            List<AdminUserData> listData = userData.UserListData();

            //mostramos la lista de usuarios en el DataGridView
            DgvUserList.DataSource = listData;
            DgvUserList.Columns[5].Width = 150;
        }

        private void BtnBrowseUserImage_Click(object sender, EventArgs e)
        {
            try
            {
                //abre un cuadro de dialogo para buscar y seleccionar archivos
                OpenFileDialog openFileDialog = new OpenFileDialog();
                //como solo queremos imagenes, vamos a ponerle un filtro
                openFileDialog.Filter = "Image Files (*.jpg, *.png, *.jpeg)| *.jpg; *.png; *.jpeg";
                //abrimos el cuadro de dialogo y validamos que se seleccionó una foto
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //si seleccionó una imagen, la asignamos a la variable que almacena
                    //la ruta de la foto
                    imagePath = openFileDialog.FileName;
                    //asignamos la foto al pictureBox
                    pictureBox1.ImageLocation = imagePath;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        //metodo para validar que todos los campos contengan informacion
        private bool EmptyFields()
        {
            if (TxtUserName.Text == "" || TxtUserPassword.Text == "" || CbxUserRole.Text == "" || CbxUserStatus.Text == "")
            {
                return true;
            }
            return false;
        }
        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            if (EmptyFields())
            {
                MessageBox.Show("All fields are required", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        //abrimos la conexion a la BD
                        connect.Open();
                        //crear el comando que queremos ejecutar. Lo que queremos es
                        //validar que no exista un usuario con el username que se 
                        //quiere agregar
                        string selectUser = "SELECT * FROM users WHERE username = @usern";
                        //vamos a ejecutar la sentencia
                        using (SqlCommand checkUser = new SqlCommand(selectUser, connect))
                        {
                            //debemos agregar el parametro que recibe el comando
                            checkUser.Parameters.AddWithValue("@usern", TxtUserName.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count > 0)
                            {
                                //significa que ya hay un usuario con ese username
                                MessageBox.Show("Username already exists", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                //la tabla está vacía, no existe el username, por tanto vamos a insertarlo en le BD
                                //crear el comando para insertarlo
                                string insertUser = "INSERT INTO users (username, password, profile_image, role, status, date_reg) " +
                                    "VALUES (@usern, @pass, @image, @role, @status, @date)";

                                using (SqlCommand comando = new SqlCommand(insertUser, connect))
                                {
                                    comando.Parameters.AddWithValue("@usern", TxtUserName.Text.Trim());
                                    comando.Parameters.AddWithValue("@pass", TxtUserPassword.Text.Trim());
                                    comando.Parameters.AddWithValue("@image", imagePath);
                                    comando.Parameters.AddWithValue("@role", CbxUserRole.Text);
                                    comando.Parameters.AddWithValue("@status", CbxUserStatus.Text);
                                    comando.Parameters.AddWithValue("@date", DateTime.Today);

                                    //ejecutar el comando, es decir, grabar el usuario en la BD
                                    comando.ExecuteNonQuery();

                                    MessageBox.Show("User Added Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    //limpiar los campos para una nueva entrada
                                    TxtUserName.Clear();
                                    TxtUserPassword.Clear();
                                    CbxUserRole.SelectedIndex = -1;
                                    CbxUserStatus.SelectedIndex = -1;
                                    pictureBox1.Image = null;

                                    //actualizamos la vista en el DataGridView
                                    DisplayUsersData();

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
                        //cerramos la conexion a la BD
                        connect.Close();
                    }
                }
            }
        }

        private void DgvUserList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Obtenemos la fila (row) en el cual el usuario hizo el clic
            DataGridViewRow row = DgvUserList.Rows[e.RowIndex];
            //cargamos los datos correspondientes a esa fila en la interfaz
            id = Convert.ToInt32(row.Cells[0].Value);
            TxtUserName.Text = row.Cells[1].Value.ToString();
            prevName = row.Cells[1].Value.ToString();
            TxtUserPassword.Text = row.Cells[2].Value.ToString();
            CbxUserRole.Text = row.Cells[3].Value.ToString();
            CbxUserStatus.Text = row.Cells[4].Value.ToString();

            //tenemos que validar si existe una imagen de usuario
            if (row.Cells[5].Value.ToString() == "")
            {
                //setea la imagen por defecto
                setDefaultImage();
                pictureBox1.Image = Image.FromFile(imagePath);
            }
            else
            {
                //selecciona imagen de la ruta del datagridview
                pictureBox1.ImageLocation = row.Cells[5].Value.ToString();
            }
        }

        private void BtnUpdateUser_Click(object sender, EventArgs e)
        {
            if (EmptyFields())
            {
                MessageBox.Show("All fields are required", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {

                        //abrimos la conexion a la BD
                        connect.Open();

                        string updateUser = "UPDATE users SET username = @usern, password = @pass, profile_image = @image, role = @role, status = @status WHERE id = @id";

                        using (SqlCommand comando = new SqlCommand(updateUser, connect))
                        {
                            comando.Parameters.AddWithValue("@id", id);
                            comando.Parameters.AddWithValue("@usern", TxtUserName.Text.Trim());
                            comando.Parameters.AddWithValue("@pass", TxtUserPassword.Text.Trim());
                            comando.Parameters.AddWithValue("@image", imagePath);
                            comando.Parameters.AddWithValue("@role", CbxUserRole.Text);
                            comando.Parameters.AddWithValue("@status", CbxUserStatus.Text);


                            //ejecutar el comando, es decir, grabar el usuario en la BD
                            comando.ExecuteNonQuery();

                            MessageBox.Show("User Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //limpiar los campos para una nueva entrada
                            TxtUserName.Clear();
                            TxtUserPassword.Clear();
                            CbxUserRole.SelectedIndex = -1;
                            CbxUserStatus.SelectedIndex = -1;
                            pictureBox1.Image = null;

                            //actualizamos la vista en el DataGridView
                            DisplayUsersData();

                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message + ex.StackTrace);
                    }
                    finally
                    {
                        //cerramos la conexion a la BD
                        connect.Close();
                    }
                }
            }
        }

        private void BtnDeleteUser_Click(object sender, EventArgs e)
        {

            if (connect.State == ConnectionState.Closed)
            {
                if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        //abrimos la conexion a la BD
                        connect.Open();

                        string deleteUser = "DELETE FROM users WHERE id = @id";

                        using (SqlCommand comando = new SqlCommand(deleteUser, connect))
                        {
                            comando.Parameters.AddWithValue("@id", id);

                            //ejecutar el comando, es decir, grabar el usuario en la BD
                            comando.ExecuteNonQuery();

                            MessageBox.Show("User deleted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //limpiar los campos para una nueva entrada
                            TxtUserName.Clear();
                            TxtUserPassword.Clear();
                            CbxUserRole.SelectedIndex = -1;
                            CbxUserStatus.SelectedIndex = -1;
                            pictureBox1.Image = null;

                            //actualizamos la vista en el DataGridView
                            DisplayUsersData();

                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message + ex.StackTrace);
                    }
                    finally
                    {
                        //cerramos la conexion a la BD
                        connect.Close();
                    }
                }




            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            //limpiar los campos para una nueva entrada
            TxtUserName.Clear();
            TxtUserPassword.Clear();
            CbxUserRole.SelectedIndex = -1;
            CbxUserStatus.SelectedIndex = -1;
            pictureBox1.Image = null;
        }

        private void DgvUserList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
