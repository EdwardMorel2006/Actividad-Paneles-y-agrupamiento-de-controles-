using System.Globalization;

namespace Paneles_y_agrupacion_de_controles
{
    public partial class Form1 : Form
    {
        private static readonly CultureInfo CulturaRD =
            CultureInfo.GetCultureInfo("es-DO");

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;
        }

        // Configuración inicial cuando se carga el formulario.
        private void Form1_Load(object? sender, EventArgs e)
        {
            // rango de edad.
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = nudEdad.Minimum;

            // Los servicios se habilitan al seleccionar un plan
            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            MostrarResultados(0, 0, 0, 0);
        }

        private void Plan_CheckedChanged(object? sender, EventArgs e)
        {
            bool hayPlan =
                rbBasico.Checked ||
                rbEstandar.Checked ||
                rbPremium.Checked;

            grpServicios.Enabled = hayPlan;
            pnlResumen.Visible = false;
        }
        // Calcula el precio cuando se pulsa el botón Calcular
        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            pnlResumen.Visible = false;

            // Verifica que se hayan escrito los datos requeridos

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "Escribe el nombre del cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    "Escribe el teléfono del cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTelefono.Focus();
                return;
            }

            decimal precioPlan;

            if (rbBasico.Checked)
                precioPlan = 1200m;
            else if (rbEstandar.Checked)
                precioPlan = 1800m;
            else if (rbPremium.Checked)
                precioPlan = 2500m;
            else
            {
                MessageBox.Show(
                    "Selecciona un plan.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                grpPlan.Focus();
                return;
            }

            if (!rbEfectivo.Checked &&
                !rbTarjeta.Checked &&
                !rbTransferencia.Checked)
            {
                MessageBox.Show(
                    "Selecciona una forma de pago.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                grpPago.Focus();
                return;
            }

            decimal costoServicios = 0m;

            if (chkEntrenador.Checked)
                costoServicios += 1000m;

            if (chkCasillero.Checked)
                costoServicios += 300m;

            if (chkSpinning.Checked)
                costoServicios += 500m;

            decimal subtotal = precioPlan + costoServicios;
            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            MostrarResultados(subtotal, descuento, recargo, total);
            pnlResumen.Visible = true;
        }

        private void MostrarResultados(
            decimal subtotal,
            decimal descuento,
            decimal recargo,
            decimal total)
        {
            lblSubtotal.Text = FormatearDinero(subtotal);
            lblDescuento.Text = FormatearDinero(descuento);
            lblRecargo.Text = FormatearDinero(recargo);
            lblTotal.Text = FormatearDinero(total);
        }

        private static string FormatearDinero(decimal cantidad)
        {
            return "RD$ " + cantidad.ToString("N2", CulturaRD);
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = nudEdad.Minimum;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            MostrarResultados(0, 0, 0, 0);
            txtNombre.Focus();
        }

        // Pregunta al usuario si desea cerrar la aplicación.
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas cerrar la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }
    }
}
