namespace DesafioBanco
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            btnNuevoCliente = new System.Windows.Forms.Button();
            dgvClientes = new System.Windows.Forms.DataGridView();
            grpDeposito = new System.Windows.Forms.GroupBox();
            lblAyudaBono = new System.Windows.Forms.Label();
            btnDepositar = new System.Windows.Forms.Button();
            txtMonto = new System.Windows.Forms.TextBox();
            lblMonto = new System.Windows.Forms.Label();
            grpEstadoCuenta = new System.Windows.Forms.GroupBox();
            rtbEstadoCuenta = new System.Windows.Forms.RichTextBox();
            btnEstadoCuenta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            grpDeposito.SuspendLayout();
            grpEstadoCuenta.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 51, 102);
            lblTitulo.Location = new System.Drawing.Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(700, 35);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Clientes - Banco UDB";
            // 
            // btnNuevoCliente
            // 
            btnNuevoCliente.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            btnNuevoCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevoCliente.ForeColor = System.Drawing.Color.White;
            btnNuevoCliente.Location = new System.Drawing.Point(600, 20);
            btnNuevoCliente.Name = "btnNuevoCliente";
            btnNuevoCliente.Size = new System.Drawing.Size(160, 28);
            btnNuevoCliente.TabIndex = 4;
            btnNuevoCliente.Text = "+ Nuevo cliente";
            btnNuevoCliente.UseVisualStyleBackColor = false;
            btnNuevoCliente.Click += btnNuevoCliente_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = System.Drawing.Color.White;
            dgvClientes.Location = new System.Drawing.Point(20, 60);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new System.Drawing.Size(740, 180);
            dgvClientes.TabIndex = 1;
            // 
            // grpDeposito
            // 
            grpDeposito.Controls.Add(lblAyudaBono);
            grpDeposito.Controls.Add(btnDepositar);
            grpDeposito.Controls.Add(txtMonto);
            grpDeposito.Controls.Add(lblMonto);
            grpDeposito.Location = new System.Drawing.Point(20, 255);
            grpDeposito.Name = "grpDeposito";
            grpDeposito.Size = new System.Drawing.Size(355, 130);
            grpDeposito.TabIndex = 2;
            grpDeposito.TabStop = false;
            grpDeposito.Text = "Realizar depósito";
            // 
            // lblAyudaBono
            // 
            lblAyudaBono.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            lblAyudaBono.ForeColor = System.Drawing.Color.DimGray;
            lblAyudaBono.Location = new System.Drawing.Point(15, 90);
            lblAyudaBono.Name = "lblAyudaBono";
            lblAyudaBono.Size = new System.Drawing.Size(320, 32);
            lblAyudaBono.TabIndex = 3;
            lblAyudaBono.Text = "Depósitos mayores a $500.00 generan un bono\r\nde $0.10 por cada $10.00 depositados.";
            // 
            // btnDepositar
            // 
            btnDepositar.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            btnDepositar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDepositar.ForeColor = System.Drawing.Color.White;
            btnDepositar.Location = new System.Drawing.Point(180, 52);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new System.Drawing.Size(150, 26);
            btnDepositar.TabIndex = 2;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = false;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // txtMonto
            // 
            txtMonto.Location = new System.Drawing.Point(18, 53);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new System.Drawing.Size(150, 23);
            txtMonto.TabIndex = 1;
            // 
            // lblMonto
            // 
            lblMonto.Location = new System.Drawing.Point(15, 30);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new System.Drawing.Size(150, 20);
            lblMonto.TabIndex = 0;
            lblMonto.Text = "Monto a depositar ($):";
            // 
            // grpEstadoCuenta
            // 
            grpEstadoCuenta.Controls.Add(rtbEstadoCuenta);
            grpEstadoCuenta.Controls.Add(btnEstadoCuenta);
            grpEstadoCuenta.Location = new System.Drawing.Point(390, 255);
            grpEstadoCuenta.Name = "grpEstadoCuenta";
            grpEstadoCuenta.Size = new System.Drawing.Size(370, 220);
            grpEstadoCuenta.TabIndex = 3;
            grpEstadoCuenta.TabStop = false;
            grpEstadoCuenta.Text = "Estado de cuenta del cliente";
            // 
            // rtbEstadoCuenta
            // 
            rtbEstadoCuenta.Font = new System.Drawing.Font("Consolas", 9.5F);
            rtbEstadoCuenta.Location = new System.Drawing.Point(15, 60);
            rtbEstadoCuenta.Name = "rtbEstadoCuenta";
            rtbEstadoCuenta.ReadOnly = true;
            rtbEstadoCuenta.Size = new System.Drawing.Size(340, 145);
            rtbEstadoCuenta.TabIndex = 1;
            rtbEstadoCuenta.Text = "";
            // 
            // btnEstadoCuenta
            // 
            btnEstadoCuenta.BackColor = System.Drawing.Color.FromArgb(0, 153, 76);
            btnEstadoCuenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEstadoCuenta.ForeColor = System.Drawing.Color.White;
            btnEstadoCuenta.Location = new System.Drawing.Point(15, 25);
            btnEstadoCuenta.Name = "btnEstadoCuenta";
            btnEstadoCuenta.Size = new System.Drawing.Size(340, 28);
            btnEstadoCuenta.TabIndex = 0;
            btnEstadoCuenta.Text = "Ver estado de cuenta del cliente seleccionado";
            btnEstadoCuenta.UseVisualStyleBackColor = false;
            btnEstadoCuenta.Click += btnEstadoCuenta_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.WhiteSmoke;
            ClientSize = new System.Drawing.Size(784, 500);
            Controls.Add(grpEstadoCuenta);
            Controls.Add(grpDeposito);
            Controls.Add(dgvClientes);
            Controls.Add(btnNuevoCliente);
            Controls.Add(lblTitulo);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "POO104 - Desafío Práctico 1 - Banco";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            grpDeposito.ResumeLayout(false);
            grpDeposito.PerformLayout();
            grpEstadoCuenta.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnNuevoCliente;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.GroupBox grpDeposito;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Button btnDepositar;
        private System.Windows.Forms.Label lblAyudaBono;
        private System.Windows.Forms.GroupBox grpEstadoCuenta;
        private System.Windows.Forms.Button btnEstadoCuenta;
        private System.Windows.Forms.RichTextBox rtbEstadoCuenta;
    }
}
