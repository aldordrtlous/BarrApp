using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BarApp
{
    public partial class Form1 : Form

    {

        double precioSeleccionado = 0;

        // conexión 
        string conexionString = "Server=.;Database=barBD;Trusted_Connection=True;TrustServerCertificate=True;";

        Dictionary<string, decimal> precios = new Dictionary<string, decimal>()
{
    // CERVEZAS
    { "Modelo 355 ml", 25 },
    { "Modelo 710 ml", 45 },
    { "Tecate 355 ml", 23 },
    { "Tecate 710 ml", 43 },
    { "XX 355 ml", 26 },
    { "XX 710 ml", 46 },

    // BOTELLAS
    { "Tequila 750 ml", 250 },
    { "Tequila 1 L", 320 },
    { "Whisky 750 ml", 300 },
    { "Whisky 1 L", 380 },
    { "Vodka 750 ml", 230 },
    { "Vodka 1 L", 300 },
    { "Ron 750 ml", 220 },
    { "Ron 1 L", 290 },

    // CIGARROS
    { "Marlboro Caja", 80 },
    { "Marlboro Unidad", 5 },
    { "Camel Caja", 75 },
    { "Camel Unidad", 5 },
    { "Palmar Caja", 60 },
    { "Palmar Unidad", 4 },

    // EXTRAS
    { "Cacahuates Bolsa C", 15 },
    { "Cacahuates Bolsa G", 25 },
    { "Papas Bolsa C", 18 },
    { "Papas Bolsa G", 30 },
    { "Chicharrones C", 20 },
    { "Chicharrones G", 35 }


};

        public Form1()
        {
            InitializeComponent();



            comboBoxCategoria.Items.Add("Cerveza");
            comboBoxCategoria.Items.Add("Botellas");
            comboBoxCategoria.Items.Add("Cigarros");
            comboBoxCategoria.Items.Add("Extras");

            comboBoxCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        }


        // INSERTAR
        private void button1_Click(object sender, EventArgs e)
        {

            if (comboBoxCategoria.Text == "" || comboBoxTipo.Text == "" || comboBoxPresentacion.Text == "" || textBoxPrecio.Text == "" || textBoxStock.Text == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }
                using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                conexion.Open();

                string query = @"INSERT INTO dbo.Productos 
        (Nombre, Categoria, Tipo, Presentacion, Precio, Stock) 
        VALUES 
        (@nombre, @categoria, @tipo, @presentacion, @precio, @stock)";

                string nombreProducto = comboBoxTipo.Text + " " + comboBoxPresentacion.Text;

                string checkQuery = "SELECT COUNT(*) FROM Productos WHERE Nombre = @nombre";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conexion);
                checkCmd.Parameters.AddWithValue("@nombre", nombreProducto);

                int existe = (int)checkCmd.ExecuteScalar();

                if (existe > 0)
                {
                    //  SI YA EXISTE → SUMA STOCK
                    string updateQuery = "UPDATE Productos SET stock = stock + @stock WHERE Nombre = @nombre";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conexion);

                    updateCmd.Parameters.AddWithValue("@stock", Convert.ToInt32(textBoxStock.Text));
                    updateCmd.Parameters.AddWithValue("@nombre", nombreProducto);

                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    //  SI NO EXISTE → INSERTA
                    SqlCommand comando = new SqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@nombre", nombreProducto);
                    comando.Parameters.AddWithValue("@categoria", comboBoxCategoria.Text);
                    comando.Parameters.AddWithValue("@tipo", comboBoxTipo.Text);
                    comando.Parameters.AddWithValue("@presentacion", comboBoxPresentacion.Text);
                    comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(textBoxPrecio.Text));
                    comando.Parameters.AddWithValue("@stock", Convert.ToInt32(textBoxStock.Text));

                    comando.ExecuteNonQuery();

                }

                button2_Click(null, null);
            }

            MessageBox.Show("Producto guardado correctamente");

            // Limpiar campos
            comboBoxCategoria.SelectedIndex = -1;
            comboBoxTipo.Items.Clear();
            comboBoxPresentacion.Items.Clear();
            textBoxPrecio.Clear();
            textBoxStock.Clear();
        }

        // MOSTRAR DATOS
        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                conexion.Open();

                string query = "SELECT * FROM dbo.Productos";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();

                adapter.Fill(tabla);

                dataGridView1.DataSource = tabla;

                if (dataGridView1.Columns["Nombre"] != null)
                {
                    dataGridView1.Columns["Nombre"].Visible = false;
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxTipo.Items.Clear();

            if (comboBoxCategoria.Text == "Cerveza")
            {
                comboBoxTipo.Items.Add("Modelo");
                comboBoxTipo.Items.Add("Tecate");
                comboBoxTipo.Items.Add("XX");
            }
            else if (comboBoxCategoria.Text == "Botellas")
            {
                comboBoxTipo.Items.Add("Tequila");
                comboBoxTipo.Items.Add("Whisky");
                comboBoxTipo.Items.Add("Vodka");
                comboBoxTipo.Items.Add("Ron");
            }
            else if (comboBoxCategoria.Text == "Cigarros")
            {
                comboBoxTipo.Items.Add("Marlboro");
                comboBoxTipo.Items.Add("Camel");
                comboBoxTipo.Items.Add("Palmar");
            }
            else if (comboBoxCategoria.Text == "Extras")
            {
                comboBoxTipo.Items.Add("Cacahuates");
                comboBoxTipo.Items.Add("Papas");
                comboBoxTipo.Items.Add("Chicharrones");
            }

            comboBoxTipo.SelectedIndex = -1;
            comboBoxTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 20);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.DefaultCellStyle.Padding = new Padding(5);

            button2_Click(null, null);
        }

        private void comboBoxTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxPresentacion.Items.Clear();

            string tipo = comboBoxTipo.Text;

            // CERVEZAS
            if (tipo == "Modelo" || tipo == "Tecate" || tipo == "XX")
            {
                comboBoxPresentacion.Items.Add("355 ml");
                comboBoxPresentacion.Items.Add("710 ml");
            }

            // BOTELLAS
            else if (tipo == "Tequila" || tipo == "Whisky" || tipo == "Vodka" || tipo == "Ron")
            {
                comboBoxPresentacion.Items.Add("750 ml");
                comboBoxPresentacion.Items.Add("1 L");
            }

            // CIGARROS
            else if (tipo == "Marlboro" || tipo == "Camel" || tipo == "Palmar")
            {
                comboBoxPresentacion.Items.Add("Caja");
                comboBoxPresentacion.Items.Add("Unidad");
            }

            // SNACKS
            else if (tipo == "Cacahuates" || tipo == "Papas" || tipo == "Chicharrones")
            {
                comboBoxPresentacion.Items.Add("Bolsa chica");
                comboBoxPresentacion.Items.Add("Bolsa grande");
            }

            comboBoxPresentacion.SelectedIndex = -1;
            comboBoxPresentacion.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }

            int idProducto = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            int stockActual = Convert.ToInt32(dataGridView1.CurrentRow.Cells["stock"].Value);
            int cantidadVender = Convert.ToInt32(txtCantidadVenta.Text);

            if (cantidadVender <= 0)
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            if (cantidadVender > stockActual)
            {
                MessageBox.Show("No hay suficiente stock");
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                conn.Open();

                string query = "UPDATE Productos SET stock = stock - @cantidad WHERE Id = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cantidad", cantidadVender);
                cmd.Parameters.AddWithValue("@id", idProducto);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Venta realizada");

            // Refrescar tabla
            button2_Click(null, null);

            txtCantidadVenta.Clear();
        }

        private void comboBoxPresentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            string producto = comboBoxTipo.Text + " " + comboBoxPresentacion.Text;

            if (precios.ContainsKey(producto))
            {
                textBoxPrecio.Text = precios[producto].ToString();
            }
        }

        private void txtCantidadVenta_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                precioSeleccionado = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value);
                CalcularTotal();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string producto = dataGridView1.CurrentRow.Cells["nombre"].Value.ToString();
            decimal precio = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["precio"].Value);
            int cantidad = Convert.ToInt32(txtCantidadVenta.Text);

            decimal total = precio * cantidad;

            dataGridViewTicket.Rows.Add(producto, cantidad, precio, total);

            CalcularTotalGeneral();
        }


        private void CalcularTotalGeneral()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridViewTicket.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Total"].Value);
                }
            }

            textBoxTotalGeneral.Text = total.ToString();
        }


        private void CalcularTotal()
        {
            if (double.TryParse(txtCantidadVenta.Text, out double cantidad))
            {
                double total = precioSeleccionado * cantidad;
                textBoxTotal.Text = total.ToString("0.00");
            }
            else
            {
                textBoxTotal.Text = "";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                precioSeleccionado = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value);
                CalcularTotal();
            }
        }
    }
}