namespace pryMendezSP4
{
    partial class frmVentas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVentas));
            dgvDatos = new DataGridView();
            colMozos = new DataGridViewTextBoxColumn();
            colComidas = new DataGridViewTextBoxColumn();
            colBebidasAlcohol = new DataGridViewTextBoxColumn();
            colBebidasSinAlcohol = new DataGridViewTextBoxColumn();
            colPostres = new DataGridViewTextBoxColumn();
            lblTitulo = new Label();
            lblMozoDia = new Label();
            btnCerrar = new Button();
            btnValidarDatos = new Button();
            btnMozoDelDia = new Button();
            btnTotales = new Button();
            lblCantidad = new Label();
            lblTotal = new Label();
            lstResultado = new ListBox();
            lblNombreMozo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { colMozos, colComidas, colBebidasAlcohol, colBebidasSinAlcohol, colPostres });
            dgvDatos.Location = new Point(37, 58);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.Size = new Size(522, 184);
            dgvDatos.TabIndex = 0;
            // 
            // colMozos
            // 
            colMozos.HeaderText = "Mozos";
            colMozos.Name = "colMozos";
            // 
            // colComidas
            // 
            colComidas.HeaderText = "Comidas";
            colComidas.Name = "colComidas";
            // 
            // colBebidasAlcohol
            // 
            colBebidasAlcohol.HeaderText = "Bebidas con Alcohol";
            colBebidasAlcohol.Name = "colBebidasAlcohol";
            // 
            // colBebidasSinAlcohol
            // 
            colBebidasSinAlcohol.HeaderText = "Bebidas sin Alcohol";
            colBebidasSinAlcohol.Name = "colBebidasSinAlcohol";
            // 
            // colPostres
            // 
            colPostres.HeaderText = "Postres";
            colPostres.Name = "colPostres";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(37, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(391, 21);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Ingrese los importes de venta por mozo y categoría:";
            // 
            // lblMozoDia
            // 
            lblMozoDia.AutoSize = true;
            lblMozoDia.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMozoDia.Location = new Point(37, 259);
            lblMozoDia.Name = "lblMozoDia";
            lblMozoDia.Size = new Size(110, 21);
            lblMozoDia.TabIndex = 2;
            lblMozoDia.Text = "Mozo del Dia:";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = SystemColors.GradientActiveCaption;
            btnCerrar.Location = new Point(42, 340);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(95, 32);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnValidarDatos
            // 
            btnValidarDatos.BackColor = SystemColors.GradientActiveCaption;
            btnValidarDatos.Location = new Point(188, 340);
            btnValidarDatos.Name = "btnValidarDatos";
            btnValidarDatos.Size = new Size(95, 32);
            btnValidarDatos.TabIndex = 4;
            btnValidarDatos.Text = "Validar Datos";
            btnValidarDatos.UseVisualStyleBackColor = false;
            btnValidarDatos.Click += btnValidarDatos_Click;
            // 
            // btnMozoDelDia
            // 
            btnMozoDelDia.BackColor = SystemColors.GradientActiveCaption;
            btnMozoDelDia.Location = new Point(333, 340);
            btnMozoDelDia.Name = "btnMozoDelDia";
            btnMozoDelDia.Size = new Size(95, 32);
            btnMozoDelDia.TabIndex = 5;
            btnMozoDelDia.Text = "Mozo del Día";
            btnMozoDelDia.UseVisualStyleBackColor = false;
            btnMozoDelDia.Click += btnMozoDelDia_Click;
            // 
            // btnTotales
            // 
            btnTotales.BackColor = SystemColors.GradientActiveCaption;
            btnTotales.Location = new Point(464, 340);
            btnTotales.Name = "btnTotales";
            btnTotales.Size = new Size(95, 32);
            btnTotales.TabIndex = 6;
            btnTotales.Text = "Totales";
            btnTotales.UseVisualStyleBackColor = false;
            btnTotales.Click += btnTotales_Click;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(188, 259);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(22, 21);
            lblCantidad.TabIndex = 7;
            lblCantidad.Text = "...";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(37, 297);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(108, 21);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "total General:";
            // 
            // lstResultado
            // 
            lstResultado.FormattingEnabled = true;
            lstResultado.ItemHeight = 15;
            lstResultado.Location = new Point(151, 297);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(132, 34);
            lstResultado.TabIndex = 9;
            // 
            // lblNombreMozo
            // 
            lblNombreMozo.AutoSize = true;
            lblNombreMozo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreMozo.Location = new Point(151, 259);
            lblNombreMozo.Name = "lblNombreMozo";
            lblNombreMozo.Size = new Size(22, 21);
            lblNombreMozo.TabIndex = 10;
            lblNombreMozo.Text = "...";
            // 
            // frmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(577, 394);
            Controls.Add(lblNombreMozo);
            Controls.Add(lstResultado);
            Controls.Add(lblTotal);
            Controls.Add(lblCantidad);
            Controls.Add(btnTotales);
            Controls.Add(btnMozoDelDia);
            Controls.Add(btnValidarDatos);
            Controls.Add(btnCerrar);
            Controls.Add(lblMozoDia);
            Controls.Add(lblTitulo);
            Controls.Add(dgvDatos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ventas La Milanga";
            Load += frmVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDatos;
        private DataGridViewTextBoxColumn colMozos;
        private DataGridViewTextBoxColumn colComidas;
        private DataGridViewTextBoxColumn colBebidasAlcohol;
        private DataGridViewTextBoxColumn colBebidasSinAlcohol;
        private DataGridViewTextBoxColumn colPostres;
        private Label lblTitulo;
        private Label lblMozoDia;
        private Button btnCerrar;
        private Button btnValidarDatos;
        private Button btnMozoDelDia;
        private Button btnTotales;
        private Label lblCantidad;
        private Label lblTotal;
        private ListBox lstResultado;
        private Label lblNombreMozo;
    }
}
