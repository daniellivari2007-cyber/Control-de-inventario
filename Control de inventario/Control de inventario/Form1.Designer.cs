using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Control_de_inventario
{
    partial class frmInventario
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblCodigo = new Label();
            lblProducto = new Label();
            lblCosto = new Label();
            lblExistencia = new Label();
            lblMinimo = new Label();
            lblMovimiento = new Label();
            lblResultado = new Label();
            txtCodigo = new TextBox();
            txtProducto = new TextBox();
            txtCosto = new TextBox();
            txtExistencia = new TextBox();
            txtMinimo = new TextBox();
            txtMovimiento = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(20, 23);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(235, 23);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(59, 15);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Producto:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(20, 63);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(41, 15);
            lblCosto.TabIndex = 2;
            lblCosto.Text = "Costo:";
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Location = new Point(235, 63);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(61, 15);
            lblExistencia.TabIndex = 3;
            lblExistencia.Text = "Existencia:";
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(440, 63);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(52, 15);
            lblMinimo.TabIndex = 4;
            lblMinimo.Text = "Mínimo:";
            // 
            // lblMovimiento
            // 
            lblMovimiento.AutoSize = true;
            lblMovimiento.Location = new Point(20, 103);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(75, 15);
            lblMovimiento.TabIndex = 5;
            lblMovimiento.Text = "Movimiento:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(20, 148);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(272, 15);
            lblResultado.TabIndex = 8;
            lblResultado.Text = "Existencia actual: 0     Valor del inventario: RD$ 0.00";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(110, 20);
            txtCodigo.MaxLength = 3;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 0;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(320, 20);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(290, 23);
            txtProducto.TabIndex = 1;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(110, 60);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(100, 23);
            txtCosto.TabIndex = 2;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(320, 60);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(90, 23);
            txtExistencia.TabIndex = 3;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(510, 60);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(100, 23);
            txtMinimo.TabIndex = 4;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(110, 100);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(100, 23);
            txtMovimiento.TabIndex = 5;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Checked = true;
            rbtEntrada.Location = new Point(240, 101);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(65, 19);
            rbtEntrada.TabIndex = 6;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(330, 101);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(56, 19);
            rbtSalida.TabIndex = 7;
            rbtSalida.Text = "Salida";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(20, 190);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(120, 35);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(150, 190);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(120, 35);
            btnAplicar.TabIndex = 9;
            btnAplicar.Text = "Aplicar";
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(280, 190);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(120, 35);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(490, 190);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 35);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 250);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblProducto);
            Controls.Add(txtProducto);
            Controls.Add(lblCosto);
            Controls.Add(txtCosto);
            Controls.Add(lblExistencia);
            Controls.Add(txtExistencia);
            Controls.Add(lblMinimo);
            Controls.Add(txtMinimo);
            Controls.Add(lblMovimiento);
            Controls.Add(txtMovimiento);
            Controls.Add(rbtEntrada);
            Controls.Add(rbtSalida);
            Controls.Add(lblResultado);
            Controls.Add(btnRegistrar);
            Controls.Add(btnAplicar);
            Controls.Add(btnNuevo);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmInventario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Almacén La Económica - Inventario (frmInventario)";
            FormClosing += frmInventario_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblProducto;
        private Label lblCosto;
        private Label lblExistencia;
        private Label lblMinimo;
        private Label lblMovimiento;
        private Label lblResultado;
        private TextBox txtCodigo;
        private TextBox txtProducto;
        private TextBox txtCosto;
        private TextBox txtExistencia;
        private TextBox txtMinimo;
        private TextBox txtMovimiento;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
    }
}