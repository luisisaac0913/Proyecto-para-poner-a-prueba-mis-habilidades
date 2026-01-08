using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Personal2
{
    public partial class Form3 : Form
    {
        private Form2 principal;
        string conexionn = "server = localhost; database = carniceria pepito´s; user id = root; password = root";
        public Form3(Form2 formPrincipal)
        {
            InitializeComponent();
            principal = formPrincipal;
            CargarCategoriaProducto();
            CargarInventarioProducto();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inventario = comboBox2.SelectedItem.ToString();
            if (comboBox2.SelectedItem == null || comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                errorProvider1.SetError(button1, "Rellene todos los campos.");
                return;
            }
            if (!int.TryParse(textBox4.Text, out int cantidad))
            {
                MessageBox.Show("Ingrese una cantidad valida");
                return;
            }
            string nombre = textBox2.Text;
            if (!decimal.TryParse(textBox3.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }
            string categoria = comboBox1.SelectedItem.ToString();
            principal.AgregarProductos(nombre, precio, cantidad, categoria);
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                try
                {
                    string consulta = @"INSERT INTO producto (idproducto, nombreinv, catprod, precioprodkg, nombreprod, cantidadkgdispo) VALUES (NULL, @nombreinv, @catprod, @precioprodkg, @nombreprod, @cantidadkgdispo);";
                    MySqlCommand comando = new MySqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@nombreprod", nombre);
                    comando.Parameters.AddWithValue("@precioprodkg", precio);
                    comando.Parameters.AddWithValue("@cantidadkgdispo", cantidad);
                    comando.Parameters.AddWithValue("@catprod", categoria);
                    comando.Parameters.AddWithValue("@nombreinv", inventario);
                    comando.ExecuteNonQuery();
                    principal.CargarListViewProductos();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return;
                }
                MessageBox.Show("Producto agregado exitosamente.");
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBox1.SelectedItem = null;
                comboBox2.SelectedItem = null;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
        public void CargarCategoriaProducto()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                MySqlCommand comando = new MySqlCommand("select CatProd from categoriaproducto;", conexion);
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader["CatProd"].ToString());
                    }
                }
            }
        }
        public void CargarInventarioProducto()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                MySqlCommand comando = new MySqlCommand("select NombreInv from Inventario;", conexion);
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        comboBox2.Items.Add(reader["NombreInv"].ToString());
                    }
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
