using MySql.Data.MySqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proyecto_Personal2
{
    public partial class Form1 : Form
    {
        string conexionn = "server = localhost; database = carniceria pepito´s; user id = root; password = root";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuarios = textBox2.Text;
            string contraseña = textBox1.Text;
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Rellene todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexionn))
                {
                    con.Open();
                    string comando = "select count(*) from usuario where NombreUser = @usuario and ContraseñaUser = @contraseña;";
                    MySqlCommand comando2 = new MySqlCommand(comando, con);
                    comando2.Parameters.AddWithValue("@usuario", usuarios);
                    comando2.Parameters.AddWithValue("@contraseña", contraseña);
                    int resultado = Convert.ToInt32(comando2.ExecuteScalar());
                    if (resultado > 0)
                    {
                        Form2 principal = new Form2();
                        principal.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Usuario/Contraseña incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch(MySqlException ex)
            {
                MessageBox.Show("Error en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
