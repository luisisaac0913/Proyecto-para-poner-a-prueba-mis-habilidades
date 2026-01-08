using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Proyecto_Personal2.Form2;
using static Proyecto_Personal2.Form3;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Image = System.Drawing.Image;
namespace Proyecto_Personal2
{
    public partial class Form2 : Form
    {
        List<Producto> producto = new List<Producto>();
        string conexionn = "server = localhost; database = carniceria pepito´s; user id = root; password = root";
        public Form2()
        {
            InitializeComponent();
            this.TopMost = false;
            CargarProductos();
            CargarCliente();
            ObtenerFactura();
            CargarListViewProductos();
            CargarNombreProducto();
            listView1.View = View.Details;
            listView1.Columns.Add("Nombre", 100);
            listView1.Columns.Add("PrecioKG", 100);
            listView1.Columns.Add("Cantidad total KG", 100);
            listView1.Columns.Add("Categoria", 100);
            listView1.Columns.Add("ID", 100);
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public class Lacteo : Producto
        {
            public string tipo { get; set; }
        }
        public class Carne : Producto
        {
            public string corte { get; set; }
        }
        public class Embutido : Producto
        {
            public string tipo { get; set; }
        }
        public class Producto
        {
            public string nombre { get; set; }
            public decimal precio { get; set; }
            static public int id { get; set; }
            public int cantidad { get; set; }
        }
        public void CargarListViewProductos()
        {
            listView1.Items.Clear();
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                string consulta = "SELECT IDProducto, NombreProd, PrecioProdKG, CantidadKGDispo, CatProd FROM producto;";
                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombre = reader["NombreProd"].ToString();
                            decimal precio = Convert.ToDecimal(reader["PrecioProdKG"]);
                            int cantidad = Convert.ToInt32(reader["CantidadKGDispo"]);
                            int categoria = Convert.ToInt32(reader["CatProd"]);
                            int idProducto = Convert.ToInt32(reader["IDProducto"]);
                            ListViewItem item = new ListViewItem(nombre);
                            item.SubItems.Add(precio.ToString("C"));
                            item.SubItems.Add(cantidad.ToString());
                            item.SubItems.Add(categoria.ToString());
                            item.SubItems.Add(idProducto.ToString());
                            item.Tag = idProducto;
                            listView1.Items.Add(item);
                        }
                    }
                }
            }
        }

        public void AgregarProductos(string nombre, decimal precio, int cantidad, string categoria)
        {
            if (categoria == "Carne")
            {
                producto.Add(new Carne { nombre = nombre, cantidad = cantidad, corte = "Desconocido", precio = precio });
            }
            else if (categoria == "Embutido")
            {
                producto.Add(new Embutido { nombre = nombre, cantidad = cantidad, tipo = "Desconocido", precio = precio });
            }
            else if (categoria == "Lacteos")
            {
                producto.Add(new Lacteo { nombre = nombre, cantidad = cantidad, tipo = "Desconocido", precio = precio });
            }
            ListViewItem item = new ListViewItem(nombre);
            item.SubItems.Add(precio.ToString("C"));
            item.SubItems.Add(cantidad.ToString());
            item.SubItems.Add(categoria.ToString());
            listView1.Items.Add(item);
        }
        public void CargarProductos()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                string consulta = "select idproducto from producto;";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                using (MySqlDataReader leer = comando.ExecuteReader())
                {
                    while (leer.Read())
                    {
                        comboBox1.Items.Add(leer["idproducto"].ToString());
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form3 agregar = new Form3(this);
            agregar.Owner = this;
            agregar.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                errorProvider1.SetError(button2, "Seleccione algo.");
                return;
            }
            else if (listView1.SelectedItems.Count > 0)
            {

                using (MySqlConnection conexion = new MySqlConnection(conexionn))
                {
                    var itemsele = listView1.SelectedItems[0];
                    string nombreborrar = itemsele.Text;
                    string consulta = "delete from producto where nombreprod = @nomprod;";
                    conexion.Open();
                    MySqlCommand comando = new MySqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@nomprod", nombreborrar);
                    int filas = comando.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        listView1.Items.Remove(itemsele);
                        MessageBox.Show("Eliminado Correctamente.");
                        CargarListViewProductos();
                    }
                    else
                    {
                        MessageBox.Show("No se ha encontrado el producto en la BD.");
                        return;
                    }
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        public void CargarCliente()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                string consulta = "select idcliente from cliente;";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                var leer = comando.ExecuteReader();
                while (leer.Read())
                {
                    comboBox2.Items.Add(leer["idcliente"].ToString());
                }
            }
        }
        public void ObtenerFactura()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                string consulta = "select IDFactura from factura;";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                var leer = comando.ExecuteReader();
                while (leer.Read())
                {
                    comboBox4.Items.Add(leer["IDFactura"].ToString());
                }
            }
        }
        public void CargarNombreProducto()
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                MySqlCommand comando = new MySqlCommand("select NombreProd from producto;", conexion);
                var leer = comando.ExecuteReader();
                while (leer.Read())
                {
                    comboBox5.Items.Add(leer["NombreProd"].ToString());
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int kilogramos;
                decimal descuento;
                if (comboBox3.SelectedItem == null || dateTimePicker1.Text.Length == 0 || comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    errorProvider1.SetError(button3, "Rellene todos los campos.");
                    return;
                }
                else if (!int.TryParse(textBox1.Text, out kilogramos) || kilogramos <= 0)
                {
                    MessageBox.Show("Ingrese un numero en kilogramos.");
                    return;
                }

                else if (!Decimal.TryParse(textBox2.Text, out descuento) || descuento < 0)
                {
                    MessageBox.Show("Ingrese un numero en descuento.");
                    return;
                }
                var idcliente = Convert.ToInt32(comboBox2.SelectedItem);
                string venta = $"insert into venta values(NULL, 1, @idcliente, 1)";
                using (MySqlConnection conexion = new MySqlConnection(conexionn))
                {
                    conexion.Open();
                    MySqlCommand comando = new MySqlCommand(venta, conexion);
                    comando.Parameters.AddWithValue("@idcliente", idcliente);
                    int resultado = comando.ExecuteNonQuery();
                    if (resultado > 0)
                    {
                        int idproducto = Convert.ToInt32(comboBox1.SelectedItem);
                        decimal precioKG = 0;
                        using (MySqlCommand comando3 = new MySqlCommand("select PrecioProdKG from producto where IDProducto = @producto;", conexion))
                        {
                            comando3.Parameters.AddWithValue("@producto", idproducto);
                            precioKG = Convert.ToDecimal(comando3.ExecuteScalar());
                        }
                        decimal Subtotal = precioKG * kilogramos;
                        comando.CommandText = "SELECT LAST_INSERT_ID()";
                        int idventaGenerada = Convert.ToInt32(comando.ExecuteScalar());
                        string consulta = $"insert into detalleventa values({idproducto}, {idventaGenerada}, @cantidad, @fecha, @subtotal, @metodo);";
                        MySqlCommand comando2 = new MySqlCommand(consulta, conexion);
                        comando2.Parameters.AddWithValue("@cantidad", kilogramos);
                        comando2.Parameters.AddWithValue("@fecha", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                        comando2.Parameters.AddWithValue("@subtotal", Subtotal);
                        comando2.Parameters.AddWithValue("@metodo", textBox3.Text);
                        int resultado2 = comando2.ExecuteNonQuery();
                        if (resultado2 > 0)
                        {
                            int cantidadnueva = 0;
                            using (MySqlCommand comando4 = new MySqlCommand("select CantidadKGDispo from producto where idproducto = @idprod;", conexion))
                            {
                                comando4.Parameters.AddWithValue("@idprod", idproducto);
                                cantidadnueva = Convert.ToInt32(comando4.ExecuteScalar()) - kilogramos;
                                if (cantidadnueva < 0)
                                {
                                    MessageBox.Show("Cantidad insuficiente.");
                                    return;
                                }
                            }
                            string consult = "update producto set CantidadKGDispo = @nueva where idproducto = @idprod";
                            MySqlCommand comandofinal = new MySqlCommand(consult, conexion);
                            comandofinal.Parameters.AddWithValue("@nueva", cantidadnueva);
                            comandofinal.Parameters.AddWithValue("@idprod", idproducto);
                            int resultado3 = comandofinal.ExecuteNonQuery();
                            if (resultado3 > 0)
                            {
                                descuento = descuento / 100;
                                descuento = descuento * Subtotal;
                                string estado = comboBox3.SelectedItem.ToString();
                                string consulta3 = "insert into factura (IDFactura, IDVenta, MontoFinal, FechaFac, Estado) values " +
                                    "(NULL, @idventa, @Montofinal, @fecha, @estado)";
                                using (MySqlCommand comando5 = new MySqlCommand(consulta3, conexion))
                                {
                                    comando5.Parameters.AddWithValue("@idventa", idventaGenerada);
                                    comando5.Parameters.AddWithValue("@Montofinal", Subtotal - descuento);
                                    comando5.Parameters.AddWithValue("@fecha", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                                    comando5.Parameters.AddWithValue("@estado", estado);
                                    int das = comando5.ExecuteNonQuery();
                                    if (das > 0)
                                    {
                                        MessageBox.Show("Venta realizada exitosamente.", "Venta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                        CargarComboBoxs(comboBox4, "IDFactura", "Factura");
                                        CargarListViewProductos();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al cargar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error en base de datos: " + ex.Message);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int idFactura = Convert.ToInt32(comboBox4.SelectedItem);
                string consulta = "SELECT f.IDFactura, f.FechaFac, f.MontoFinal, f.Estado, v.IDVenta, c.Nombre AS Cliente, e.Nombre AS Empleado, p.NombreProd, d.CantidadKG, d.SubTotal, d.MetodoPago FROM factura f JOIN venta v ON f.IDVenta = v.IDVenta JOIN cliente c ON v.IDCliente = c.IDCliente JOIN empleado e ON v.IDEmpleado = e.IDEmpleado JOIN detalleventa d ON v.IDVenta = d.IDVenta JOIN producto p ON d.IDProducto = p.IDProducto WHERE f.IDFactura = @idFactura;";
                using (MySqlConnection conexion = new MySqlConnection(conexionn))
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idFactura", idFactura);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal monto = reader.GetDecimal("MontoFinal");
                                string fecha = reader.GetDateTime("FechaFac").ToString("yyyy-MM-dd");
                                string estado = reader.GetString("Estado");
                                PrintDocument pd = new PrintDocument();
                                pd.PrintPage += (s, ev) =>
                                {
                                    ev.Graphics.DrawString("Factura #" + idFactura, new System.Drawing.Font("Arial", 14), Brushes.Black, 100, 100);
                                    ev.Graphics.DrawString("Fecha: " + fecha, new System.Drawing.Font("Arial", 12), Brushes.Black, 100, 130);
                                    ev.Graphics.DrawString("Monto: $" + monto, new System.Drawing.Font("Arial", 12), Brushes.Black, 100, 160);
                                    ev.Graphics.DrawString("Estado: " + estado, new System.Drawing.Font("Arial", 12), Brushes.Black, 100, 190);
                                }
                                ;
                                pd.Print();
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error en base de datos: " + ex.Message);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }
        }
        public void CargarComboBoxs(System.Windows.Forms.ComboBox combo, string nombre, string tabla)
        {
            using (MySqlConnection conexion = new MySqlConnection(conexionn))
            {
                conexion.Open();
                string consulta = $"select {nombre} from {tabla};";
                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    var leer = comando.ExecuteReader();
                    while (leer.Read())
                    {
                        combo.Items.Add(leer[$"{nombre}"].ToString());
                    }
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            int stock;
            if (!int.TryParse(textBox4.Text, out stock) || string.IsNullOrWhiteSpace(textBox4.Text) || stock <= 0)
            {
                MessageBox.Show("Ingrese un numero valido");
                return;
            }
            else if (comboBox5.SelectedItem == null)
            {
                MessageBox.Show("Ingrese un producto a actualizar.");
                return;
            }
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(conexionn))
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand("update producto set CantidadKGDispo = @Cantidadnueva where Nombreprod = @Nombre;", conexion))
                    {
                        comando.Parameters.AddWithValue("@Cantidadnueva", stock);
                        comando.Parameters.AddWithValue("@Nombre", comboBox5.SelectedItem.ToString());
                        int resultado = comando.ExecuteNonQuery();
                        if (resultado > 0)
                        {
                            MessageBox.Show("Actualizado correctamente.");
                            textBox4.Clear();
                            comboBox5.SelectedItem = null;
                            CargarListViewProductos();
                        }
                        else
                        {
                            return;
                        }
                    }
                }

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
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            comboBox5.Items.Clear();
            comboBox4.Items.Clear();
            comboBox1.Items.Clear();
            CargarProductos();
            CargarNombreProducto();
            CargarCliente();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
