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
    public partial class AdminAddProducs : UserControl
    {
        public AdminAddProducs()
        {
            InitializeComponent();
        }
        SqlConnection connect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Miguel\\Documents\\cafemanejo.mdf;Integrated Security=True;Connect Timeout=30");
        string imagePath = "";
        private int id = 0;
        string prevName = "";
        //validar que los campos esten completos
        private bool EmptyFields()
        {
            if (TxtProduct.Text == "" || TxtProductName.Text == "" || CbxType.Text == "" || CbxStatus.Text == "" || TxtPrice.Text == "" || TxtStock.Text == "")
            {
                return true;
            }
            return false;
        }

        private void DisplayProductsData()
        {
            AdminProductData productData = new AdminProductData();
            List<AdminProductData> listData = productData.GetProductList();

            //mostramos la lista de productos en el DataGridView
            DgvProducts.DataSource = listData;
            DgvProducts.Columns[5].Width = 150;
        }

        private void setDefaultImage()
        {
            //obtener el directorio donde se está ejecutando la aplicación
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            //obtenemos una ruta donde está guardada la imagen dentro de nuestro proyecto ejecutable
            imagePath = Path.Combine(currentDirectory, "no-image-available.png");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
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
                        //abrimos la coneccion
                        connect.Open();
                        //Query para traer un producto con el productId proporcionado
                        //SELECT * FROM product WHERE product_id = @prodId
                        string selectProduct = "SELECT * FROM products WHERE product_id = @prodID";
                        using (SqlCommand comando = new SqlCommand(selectProduct, connect))
                        {
                            //pasamos el parametro al comando
                            comando.Parameters.AddWithValue("@prodID", TxtProduct.Text.Trim());
                            //ejecutamos el comando
                            SqlDataReader reader = comando.ExecuteReader();
                            if (reader.HasRows)
                            {
                                //el producto ya existe
                                MessageBox.Show("The product already exists", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                //validar si existe, de lo contrario inserte el producto
                                //el producto no existe, procedemos a insertarlo
                                reader.Close(); //cerramos el reader antes de ejecutar otro comando
                                                //query pra insertar el producto
                                                //INSERT INTO products (product_id, product_name, product_stock, product_price, product_status, product_image,date_inserted, date_update, date_deleted ) values (@prodId, @prodName, @prodStock, @prodPrice, @prodStatus, @prodImage, @dateInserted, NULL, NULL)
                                string insertProduct = "INSERT INTO products (product_id, product_name, product_type, product_price, product_stock, product_status, product_image, date_inserted, date_update, date_deleted) VALUES (@prodId, @prodName, @prodType, @prodPrice, @prodStock, @prodStatus, @prodImage, @dateInserted, NULL, NULL)";
                                using (SqlCommand insertComando = new SqlCommand(insertProduct, connect))
                                {
                                    insertComando.Parameters.AddWithValue("@prodId", TxtProduct.Text.Trim());
                                    insertComando.Parameters.AddWithValue("@prodName", TxtProductName.Text.Trim());
                                    insertComando.Parameters.AddWithValue("@prodType", CbxType.Text.Trim());
                                    insertComando.Parameters.AddWithValue("@prodPrice", decimal.Parse(TxtPrice.Text.Trim()));
                                    insertComando.Parameters.AddWithValue("@prodStock", int.Parse(TxtStock.Text.Trim()));
                                    insertComando.Parameters.AddWithValue("@prodStatus", CbxStatus.Text.Trim());
                                    insertComando.Parameters.AddWithValue("@prodImage", imagePath);
                                    insertComando.Parameters.AddWithValue("@dateInserted", DateTime.Now);
                                    //ejecutamos el comando de insercion
                                    int result = insertComando.ExecuteNonQuery();
                                    if (result > 0)
                                    {
                                        MessageBox.Show("Product added successfully", "Success Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Failed to add product", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                    //limpiar los campos para una nueva entrada
                                    TxtProduct.Clear();
                                    TxtProductName.Clear();
                                    CbxType.SelectedIndex = -1;
                                    TxtPrice.Clear();
                                    TxtStock.Clear();
                                    CbxStatus.SelectedIndex = -1;
                                    PtbPhotos.Image = null;
                                    //actualizamos la vista en el DataGridView
                                    DisplayProductsData();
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
        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Obtenemos la fila (row) en el cual el usuario hizo el clic
            DataGridViewRow row = DgvProducts.Rows[e.RowIndex];
            //cargamos los datos correspondientes a esa fila en la interfaz
            id = Convert.ToInt32(row.Cells[0].Value);
            TxtProduct.Text = row.Cells[1].Value.ToString();
            prevName = row.Cells[1].Value.ToString();
            TxtProductName.Text = row.Cells[2].Value.ToString();
            CbxType.Text = row.Cells[3].Value.ToString();
            CbxStatus.Text = row.Cells[4].Value.ToString();

            //tenemos que validar si existe una imagen de usuario
            if (row.Cells[5].Value.ToString() == "")
            {
                //setea la imagen por defecto
                setDefaultImage();
                PtbPhotos.Image = Image.FromFile(imagePath);
            }
            else
            {
                //selecciona imagen de la ruta del datagridview
                PtbPhotos.ImageLocation = row.Cells[5].Value.ToString();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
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
                            comando.Parameters.AddWithValue("@prodId", TxtProduct.Text.Trim());
                            comando.Parameters.AddWithValue("@prodName", TxtProductName.Text.Trim());
                            comando.Parameters.AddWithValue("@prodType", CbxType.Text.Trim());
                            comando.Parameters.AddWithValue("@prodPrice", decimal.Parse(TxtPrice.Text.Trim()));
                            comando.Parameters.AddWithValue("@prodStock", int.Parse(TxtStock.Text.Trim()));
                            comando.Parameters.AddWithValue("@prodStatus", CbxStatus.Text.Trim());
                            comando.Parameters.AddWithValue("@prodImage", imagePath);
                            comando.Parameters.AddWithValue("@dateInserted", DateTime.Now);

                            //ejecutar el comando, es decir, grabar el usuario en la BD
                            comando.ExecuteNonQuery();

                            MessageBox.Show("Product Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //limpiar los campos para una nueva entrada
                            TxtProduct.Clear();
                            TxtProductName.Clear();
                            CbxType.SelectedIndex = -1;
                            TxtPrice.Clear();
                            TxtStock.Clear();
                            CbxStatus.SelectedIndex = -1;
                            PtbPhotos.Image = null;

                            //actualizamos la vista en el DataGridView
                            DisplayProductsData();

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

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (connect.State == ConnectionState.Closed)
            {
                if (MessageBox.Show("Are you sure you want to delete this Product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        //abrimos la conexion a la BD
                        connect.Open();

                        string deleteProduct = "DELETE FROM users WHERE id = @id";

                        using (SqlCommand comando = new SqlCommand(deleteProduct, connect))
                        {
                            comando.Parameters.AddWithValue("@id", id);

                            //ejecutar el comando, es decir, grabar el usuario en la BD
                            comando.ExecuteNonQuery();

                            MessageBox.Show("Product deleted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //limpiar los campos para una nueva entrada
                            TxtProductName.Clear();
                            TxtPrice.Clear();
                            CbxType.SelectedIndex = -1;
                            CbxStatus.SelectedIndex = -1;
                            PtbPhotos.Image = null;

                            //actualizamos la vista en el DataGridView
                            DisplayProductsData();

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
    }
 }

