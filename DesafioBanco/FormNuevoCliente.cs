using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DesafioBanco
{
    public partial class FormNuevoCliente : Form
    {
        // Lista de clientes existentes, solo para validar que no se repita el N° de cuenta.
        private readonly List<Cliente> clientesExistentes;

        /// <summary>
        /// Cliente creado al presionar "Guardar". Es null si el usuario canceló.
        /// </summary>
        public Cliente ClienteCreado { get; private set; }

        public FormNuevoCliente(List<Cliente> clientesExistentes)
        {
            InitializeComponent();
            this.clientesExistentes = clientesExistentes;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string error = ValidarCampos(out decimal saldoInicial);

            if (!string.IsNullOrEmpty(error))
            {
                lblError.Text = error;
                return;
            }

            ClienteCreado = new Cliente(
                txtNombre.Text.Trim(),
                txtDireccion.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtCorreo.Text.Trim(),
                saldoInicial,
                txtNumeroCuenta.Text.Trim()
            );

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Valida que todos los campos obligatorios estén completos y sean correctos.
        /// Devuelve un mensaje de error (o cadena vacía si todo está bien).
        /// </summary>
        private string ValidarCampos(out decimal saldoInicial)
        {
            saldoInicial = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                return "El nombre es obligatorio.";

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
                return "La dirección es obligatoria.";

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                return "El teléfono es obligatorio.";

            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !txtCorreo.Text.Contains("@"))
                return "Ingrese un correo electrónico válido.";

            if (string.IsNullOrWhiteSpace(txtNumeroCuenta.Text))
                return "El número de cuenta es obligatorio.";

            bool cuentaRepetida = clientesExistentes
                .Any(c => c.NumeroCuenta.Equals(txtNumeroCuenta.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (cuentaRepetida)
                return "Ya existe un cliente con ese número de cuenta.";

            if (!decimal.TryParse(txtSaldoInicial.Text, out saldoInicial) || saldoInicial < 0)
                return "El saldo inicial debe ser un número mayor o igual a cero.";

            return string.Empty;
        }
    }
}
