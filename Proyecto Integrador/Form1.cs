using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Integrador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contraseña = txtContraseña.Text.Trim();

            if (correo == "" || contraseña == "")
            {
                MessageBox.Show("Ingrese correo y contraseña para registrar.");
                return;
            }

            try
            {
                MySqlConnection conexion = new MySqlConnection(
                    "Server=localhost;Database=merca_link;Uid=root;Pwd=;"
                );

                conexion.Open();

                // Insert básico solo para pruebas de login
                string insert = "INSERT INTO admin (Nombre, Apell_paterno, Apell_materno, Num_telefono, RFC, Correo, Contraseña) " +
                                "VALUES ('Nuevo', 'Admin', 'Test', '0000000000', 'XXXX000000', @correo, @contraseña)";

                MySqlCommand cmd = new MySqlCommand(insert, conexion);

                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Cuenta creada correctamente.");

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Crear conexion a la base de datos
            Database db = new Database();
            db.OpenConnection();

            string query = "SELECT * FROM admin WHERE Correo=@correo AND Contraseña=@pass";

            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@pass", txtContraseña.Text);

            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                MessageBox.Show("Inicio de sesión exitoso.");

                // Para entrar al lobby del administrador
                            
                LobiAdmin admin = new LobiAdmin();
                admin.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos.");
            }

            reader.Close();
            db.CloseConnection();
        }
    }
}



