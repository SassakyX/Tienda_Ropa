namespace pruebaventas
{
    partial class FormEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEditar));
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
            button2 = new Button();
            BttX = new Button();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(64, 220);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(580, 97);
            txtDetalle.TabIndex = 44;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(331, 148);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(125, 27);
            txtCantidad.TabIndex = 43;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(163, 148);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(125, 27);
            txtProducto.TabIndex = 42;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(496, 110);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(125, 27);
            txtUnit.TabIndex = 41;
            // 
            // txtMayo
            // 
            txtMayo.Location = new Point(331, 69);
            txtMayo.Name = "txtMayo";
            txtMayo.Size = new Size(125, 27);
            txtMayo.TabIndex = 40;
            txtMayo.TextChanged += txtMayo_TextChanged;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(163, 69);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 39;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(64, 185);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 38;
            label6.Text = "Detalles";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(331, 113);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 37;
            label5.Text = "Stock:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(163, 113);
            label4.Name = "label4";
            label4.Size = new Size(112, 20);
            label4.TabIndex = 36;
            label4.Text = "Nom. Producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(496, 87);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 35;
            label3.Text = "Precio Unit.:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(331, 34);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 34;
            label2.Text = "Precio May.:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(163, 34);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 33;
            label1.Text = "Codigo:";
            // 
            // button2
            // 
            button2.Location = new Point(636, 346);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 45;
            button2.Text = "Confirmar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // BttX
            // 
            BttX.Location = new Point(21, 346);
            BttX.Name = "BttX";
            BttX.Size = new Size(94, 28);
            BttX.TabIndex = 46;
            BttX.Text = "Cancelar";
            BttX.UseVisualStyleBackColor = true;
            BttX.Click += BttX_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(765, 31);
            panel1.TabIndex = 47;
            // 
            // FormEditar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 395);
            Controls.Add(BttX);
            Controls.Add(button2);
            Controls.Add(txtDetalle);
            Controls.Add(txtCantidad);
            Controls.Add(txtProducto);
            Controls.Add(txtUnit);
            Controls.Add(txtMayo);
            Controls.Add(txtCodigo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormEditar";
            Text = "Editar";
            Load += FormEditar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
        private Button button2;
        private Button BttX;
        private Panel panel1;
    }
}