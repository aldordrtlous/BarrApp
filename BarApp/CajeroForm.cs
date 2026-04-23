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

namespace BarApp
{
    public partial class CajeroForm : Form
    {
        string conexionString = "Server=.;Database=barBD;Trusted_Connection=True;TrustServerCertificate=True;";
        double precioSeleccionado = 0;

        public CajeroForm()
        {
            InitializeComponent();
        }

        private void dataGridViewProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CajeroForm_Load(object sender, EventArgs e)
        {
            dataGridViewProductos.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewProductos.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dataGridViewProductos.DefaultCellStyle.ForeColor = Color.White;

            dataGridViewProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 20);
            dataGridViewProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridViewProductos.EnableHeadersVisualStyles = false;
            dataGridViewProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridViewProductos.RowTemplate.Height = 35;
                dataGridViewProductos.DefaultCellStyle.Padding = new Padding(5);

                using (SqlConnection conexion = new SqlConnection(conexionString))
                {
                    conexion.Open();

                    string query = "SELECT Tipo + ' ' + Presentacion AS Nombre, Precio, Stock FROM Productos";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                    DataTable tabla = new DataTable();

                    adapter.Fill(tabla);

                    dataGridViewProductos.DataSource = tabla;
                }
            
        }

        private void dataGridViewProductos_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                precioSeleccionado = Convert.ToDouble(dataGridViewProductos.Rows[e.RowIndex].Cells["Precio"].Value);
                CalcularTotal();
            }
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            if (double.TryParse(txtCantidad.Text, out double cantidad))
            {
                double total = precioSeleccionado * cantidad;
                textBoxTotal.Text = total.ToString("0.00");
            }
            else
            {
                textBoxTotal.Text = "";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dataGridViewProductos.CurrentRow == null) return;

            string producto = dataGridViewProductos.CurrentRow.Cells["Nombre"].Value.ToString();
            decimal precio = Convert.ToDecimal(dataGridViewProductos.CurrentRow.Cells["Precio"].Value);
            int cantidad = Convert.ToInt32(txtCantidad.Text);

            int stock = Convert.ToInt32(dataGridViewProductos.CurrentRow.Cells["Stock"].Value);
            if (stock == 0)
            {
                MessageBox.Show("Producto agotado");
                return;
            }

            if (cantidad > stock)
            {
                MessageBox.Show("No hay suficiente stock");
                return;
            }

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

            textBoxTotal.Text = total.ToString();
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Venta realizada");

            dataGridViewTicket.Rows.Clear();
            textBoxTotal.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
              dataGridViewTicket.Rows.Clear();
              textBoxTotal.Clear();
        
        }
    }

}

