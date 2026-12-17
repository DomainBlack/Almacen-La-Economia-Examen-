using System;
using System.Windows.Forms;

namespace Almacen_La_Economia_Examen_
{
    public partial class Form1 : Form
    {
        bool registrado = false;
        double costo = 0;
        int existencia = 0;
        int minimo = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hayError = false;

            if (txtCodigo.Text == "")
            {
                errorProvider1.SetError(txtCodigo, "Escriba el codigo.");
                hayError = true;
            }
            else if (txtCodigo.Text.Length != 3)
            {
                errorProvider1.SetError(txtCodigo, "Debe tener 3 digitos.");
                hayError = true;
            }

            if (txtProducto.Text == "")
            {
                errorProvider1.SetError(txtProducto, "Escriba el producto.");
                hayError = true;
            }

            if (txtCosto.Text == "")
            {
                errorProvider1.SetError(txtCosto, "Escriba el costo.");
                hayError = true;
            }
            else
            {
                costo = Convert.ToDouble(txtCosto.Text);
                if (costo <= 0)
                {
                    errorProvider1.SetError(txtCosto, "Debe ser mayor que 0.");
                    hayError = true;
                }
            }

            if (txtExistencia.Text == "")
            {
                errorProvider1.SetError(txtExistencia, "Escriba la existencia.");
                hayError = true;
            }
            else
            {
                existencia = Convert.ToInt32(txtExistencia.Text);
                if (existencia < 0)
                {
                    errorProvider1.SetError(txtExistencia, "Debe ser 0 o mayor.");
                    hayError = true;
                }
            }

            if (txtMinimo.Text == "")
            {
                errorProvider1.SetError(txtMinimo, "Escriba el minimo.");
                hayError = true;
            }
            else
            {
                minimo = Convert.ToInt32(txtMinimo.Text);
                if (minimo <= 0)
                {
                    errorProvider1.SetError(txtMinimo, "Debe ser mayor que 0.");
                    hayError = true;
                }
            }

            if (hayError == true)
            {
                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            registrado = true;

            txtCodigo.Enabled = false;
            txtProducto.Enabled = false;
            txtCosto.Enabled = false;
            txtExistencia.Enabled = false;
            txtMinimo.Enabled = false;

            double valor = existencia * costo;
            label7.Text = "Existencia actual: " + existencia + " | Valor del inventario: RD$" + valor.ToString("N2");

            MessageBox.Show("Producto registrado.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show("Producto por reponer.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (registrado == false)
            {
                MessageBox.Show("Debe registrar un producto primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMovimiento.Text == "")
            {
                errorProvider1.SetError(txtMovimiento, "Escriba el movimiento.");
                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int cantidad = Convert.ToInt32(txtMovimiento.Text);

            if (cantidad <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "Debe ser mayor que 0.");
                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbtEntrada.Checked == true)
            {
                existencia = existencia + cantidad;
            }
            else if (rbtSalida.Checked == true)
            {
                if (cantidad > existencia)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida supera la existencia.");
                    MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                existencia = existencia - cantidad;
            }
            else
            {
                MessageBox.Show("Hay campos invalidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtExistencia.Text = existencia.ToString();
            txtMovimiento.Text = "";

            double valor = existencia * costo;
            label7.Text = "Existencia actual: " + existencia + " | Valor del inventario: RD$" + valor.ToString("N2");

            MessageBox.Show("Movimiento aplicado.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show("Producto por reponer.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnProductoNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            registrado = false;
            costo = 0;
            existencia = 0;
            minimo = 0;

            txtCodigo.Enabled = true;
            txtProducto.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;

            txtCodigo.Text = "";
            txtProducto.Text = "";
            txtCosto.Text = "";
            txtExistencia.Text = "";
            txtMinimo.Text = "";
            txtMovimiento.Text = "";
            rbtEntrada.Checked = false;
            rbtSalida.Checked = false;
            label7.Text = "";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}