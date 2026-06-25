namespace pruebaventas
{
    partial class FormAgregar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            bttoEliminar = new Button();
            btnGuardar = new Button();
            txtDetalle = new TextBox();
            txtCantidad = new TextBox();
            txtProducto = new TextBox();
            txtUnit = new TextBox();
            txtMayo = new TextBox();
            txtCodigo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // bttoEliminar
            // 
            bttoEliminar.Location = new Point(311, 3);
            bttoEliminar.Name = "bttoEliminar";
            bttoEliminar.Size = new Size(133, 45);
            bttoEliminar.TabIndex = 33;
            bttoEliminar.Text = "Cancelar";
            bttoEliminar.UseVisualStyleBackColor = true;
            bttoEliminar.Click += bttoEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(3, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(301, 45);
            btnGuardar.TabIndex = 32;
            btnGuardar.Text = "Agregar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // txtDetalle
            // 
            txtDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtDetalle.Font = new Font("Segoe UI", 14F);
            txtDetalle.Location = new Point(3, 48);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(837, 238);
            txtDetalle.TabIndex = 30;
            txtDetalle.TextChanged += txtDetalle_TextChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            txtCantidad.Font = new Font("Segoe UI", 14F);
            txtCantidad.Location = new Point(563, 112);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(313, 39);
            txtCantidad.TabIndex = 29;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            // 
            // txtProducto
            // 
            txtProducto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtProducto.Font = new Font("Segoe UI", 14F);
            txtProducto.Location = new Point(3, 112);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(495, 39);
            txtProducto.TabIndex = 28;
            txtProducto.TextChanged += txtProducto_TextChanged;
            // 
            // txtUnit
            // 
            txtUnit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtUnit.Font = new Font("Segoe UI", 14F);
            txtUnit.Location = new Point(882, 35);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(161, 39);
            txtUnit.TabIndex = 27;
            txtUnit.TextChanged += txtUnit_TextChanged;
            // 
            // txtMayo
            // 
            txtMayo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtMayo.Font = new Font("Segoe UI", 14F);
            txtMayo.Location = new Point(563, 35);
            txtMayo.Name = "txtMayo";
            txtMayo.Size = new Size(215, 39);
            txtMayo.TabIndex = 26;
            // 
            // txtCodigo
            // 
            txtCodigo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtCodigo.Font = new Font("Segoe UI", 14F);
            txtCodigo.Location = new Point(3, 35);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(365, 39);
            txtCodigo.TabIndex = 25;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(138, 45);
            label6.TabIndex = 24;
            label6.Text = "Descripción";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(563, 77);
            label5.Name = "label5";
            label5.Size = new Size(313, 32);
            label5.TabIndex = 23;
            label5.Text = "Stock:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(3, 77);
            label4.Name = "label4";
            label4.Size = new Size(180, 32);
            label4.TabIndex = 22;
            label4.Text = "Nom. Producto:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(882, 0);
            label3.Name = "label3";
            label3.Size = new Size(185, 32);
            label3.TabIndex = 21;
            label3.Text = "Precio de Venta:";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(563, 0);
            label2.Name = "label2";
            label2.Size = new Size(195, 32);
            label2.TabIndex = 20;
            label2.Text = "Precio Mayorista:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(96, 32);
            label1.TabIndex = 19;
            label1.Text = "Codigo:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63.67764F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.32236F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 251F));
            tableLayoutPanel1.Controls.Add(txtCodigo, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtProducto, 0, 3);
            tableLayoutPanel1.Controls.Add(label4, 0, 2);
            tableLayoutPanel1.Controls.Add(txtMayo, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 1, 0);
            tableLayoutPanel1.Controls.Add(label3, 2, 0);
            tableLayoutPanel1.Controls.Add(txtUnit, 2, 1);
            tableLayoutPanel1.Controls.Add(label5, 1, 2);
            tableLayoutPanel1.Controls.Add(txtCantidad, 1, 3);
            tableLayoutPanel1.Location = new Point(71, 16);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(1131, 237);
            tableLayoutPanel1.TabIndex = 34;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Right;
            tableLayoutPanel2.AutoSize = true;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 139F));
            tableLayoutPanel2.Controls.Add(btnGuardar, 0, 0);
            tableLayoutPanel2.Controls.Add(bttoEliminar, 1, 0);
            tableLayoutPanel2.Location = new Point(498, 573);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(447, 53);
            tableLayoutPanel2.TabIndex = 35;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label6, 0, 0);
            tableLayoutPanel3.Controls.Add(txtDetalle, 0, 1);
            tableLayoutPanel3.Location = new Point(74, 276);
            tableLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 244F));
            tableLayoutPanel3.Size = new Size(869, 289);
            tableLayoutPanel3.TabIndex = 36;
            // 
            // FormAgregar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1238, 788);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAgregar";
            Text = "FormAgregar";
            Load += FormAgregar_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bttoEliminar;
        private Button btnGuardar;
        private TextBox txtDetalle;
        private TextBox txtCantidad;
        private TextBox txtProducto;
        private TextBox txtUnit;
        private TextBox txtMayo;
        private TextBox txtCodigo;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
    }
}