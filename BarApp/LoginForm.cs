using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BarApp
{
    public partial class LoginForm : Form
    {
        string connectionString = "Server=localhost;Database=BarBD;Trusted_Connection=True;";
        public LoginForm()
        {
            InitializeComponent();

            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = cmbUsuario.Text;
            string password = txtPassword.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Rol FROM Usuarios WHERE Usuario = @usuario AND Password = @password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@password", password);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null)
                {
                    string rol = resultado.ToString();

                    MessageBox.Show("Login exitoso como: " + rol);

                    if (rol == "Administrador")
                    {
                        Form1 adminForm = new Form1();
                        adminForm.Show();
                    }
                    else if (rol == "Cajero")
                    {
                        CajeroForm cajeroForm = new CajeroForm();
                        cajeroForm.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                } 
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Usuario FROM Usuarios";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbUsuario.Items.Add(reader["Usuario"].ToString());
                }
            }
        }

    }

}
