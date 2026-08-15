using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesafioBanco
{
    public partial class Form1 : Form
    {
        // Lista en memoria con los clientes del banco.
        private List<Cliente> clientes;
        private BindingSource bindingSource;

        public Form1()
        {
            InitializeComponent();
            CargarClientesDePrueba();
            ConfigurarGrid();
        }

        
        private void CargarClientesDePrueba()
        {
            clientes = new List<Cliente>
            {
                new Cliente("Ana Martínez", "Col. Escalón, San Salvador", "7000-1111",
                    "ana.martinez@correo.com", 1200.00m, "001-2026"),
                new Cliente("Carlos Pérez", "Santa Tecla, La Libertad", "7000-2222",
                    "carlos.perez@correo.com", 850.50m, "002-2026"),
                new Cliente("Lucía Hernández", "San Miguel Centro", "7000-3333",
                    "lucia.hernandez@correo.com", 300.00m, "003-2026")
            };
        }

        
        private void ConfigurarGrid()
        {
            bindingSource = new BindingSource();
            bindingSource.DataSource = clientes;

            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.DataSource = bindingSource;
            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NumeroCuenta",
                HeaderText = "N° Cuenta",
                Width = 90
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                Width = 150
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Direccion",
                HeaderText = "Dirección",
                Width = 170
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono",
                Width = 90
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CorreoElectronico",
                HeaderText = "Correo",
                Width = 150
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Saldo",
                HeaderText = "Saldo",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        
        private Cliente ObtenerClienteSeleccionado()
        {
            if (dgvClientes.CurrentRow == null)
                return null;

            return dgvClientes.CurrentRow.DataBoundItem as Cliente;
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (var formNuevo = new FormNuevoCliente(clientes))
            {
                DialogResult resultado = formNuevo.ShowDialog(this);

                if (resultado == DialogResult.OK && formNuevo.ClienteCreado != null)
                {
                    clientes.Add(formNuevo.ClienteCreado);
                    bindingSource.ResetBindings(false);

                    MessageBox.Show(
                        $"Cliente \"{formNuevo.ClienteCreado.Nombre}\" registrado con éxito.",
                        "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            Cliente cliente = ObtenerClienteSeleccionado();

            if (cliente == null)
            {
                MessageBox.Show("Seleccione un cliente de la lista antes de depositar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido mayor a cero.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal bono = cliente.Depositar(monto);

            bindingSource.ResetBindings(false);

            string mensaje = $"Depósito de ${monto:N2} realizado con éxito.";
            if (bono > 0)
                mensaje += $"\n¡Felicidades! Ganó un bono de ${bono:N2} por su depósito.";
            mensaje += $"\nNuevo saldo: ${cliente.Saldo:N2}";

            MessageBox.Show(mensaje, "Depósito exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtMonto.Clear();

            
            if (!string.IsNullOrEmpty(rtbEstadoCuenta.Text))
                rtbEstadoCuenta.Text = cliente.MostrarEstadoCuenta();
        }

        private void btnEstadoCuenta_Click(object sender, EventArgs e)
        {
            Cliente cliente = ObtenerClienteSeleccionado();

            if (cliente == null)
            {
                MessageBox.Show("Seleccione un cliente de la lista para ver su estado de cuenta.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            rtbEstadoCuenta.Text = cliente.MostrarEstadoCuenta();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
