namespace pruebaventas
{
    partial class FormInventario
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
            bttEliminar = new Button();
            bttEditar = new Button();
            txtBusqueda = new TextBox();
            Datainven = new DataGridView();
            bttActu = new Button();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            comboBox1 = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)Datainven).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // bttEliminar
            // 
            bttEliminar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            bttEliminar.Font = new Font("Segoe UI", 12F);
            bttEliminar.Location = new Point(127, 21);
            bttEliminar.Name = "bttEliminar";
            bttEliminar.Size = new Size(118, 53);
            bttEliminar.TabIndex = 8;
            bttEliminar.Text = "Eliminar";
            bttEliminar.UseVisualStyleBackColor = true;
            bttEliminar.Click += bttEliminar_Click;
            // 
            // bttEditar
            // 
            bttEditar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            bttEditar.Font = new Font("Segoe UI", 12F);
            bttEditar.Location = new Point(251, 21);
            bttEditar.Name = "bttEditar";
            bttEditar.Size = new Size(114, 53);
            bttEditar.TabIndex = 7;
            bttEditar.Text = "Editar";
            bttEditar.UseVisualStyleBackColor = true;
            bttEditar.Click += bttEditar_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Font = new Font("Segoe UI", 13F);
            txtBusqueda.Location = new Point(3, 69);
            txtBusqueda.Multiline = true;
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(386, 47);
            txtBusqueda.TabIndex = 6;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // Datainven
            // 
            Datainven.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            Datainven.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Datainven.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datainven.Location = new Point(3, 3);
            Datainven.Name = "Datainven";
            Datainven.RowHeadersWidth = 51;
            Datainven.Size = new Size(1147, 501);
            Datainven.TabIndex = 5;
            Datainven.CellContentClick += Datainven_CellContentClick;
            // 
            // bttActu
            // 
            bttActu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            bttActu.Font = new Font("Segoe UI", 12F);
            bttActu.Location = new Point(3, 20);
            bttActu.Name = "bttActu";
            bttActu.Size = new Size(118, 55);
            bttActu.TabIndex = 10;
            bttActu.Text = "Actualizar";
            bttActu.UseVisualStyleBackColor = true;
            bttActu.Click += bttActu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(101, 32);
            label1.TabIndex = 11;
            label1.Text = "Buscar:";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button1.Location = new Point(409, 69);
            button1.Name = "button1";
            button1.Size = new Size(111, 48);
            button1.TabIndex = 14;
            button1.Text = "Limpiar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(204, 13);
            button2.Name = "button2";
            button2.Size = new Size(196, 43);
            button2.TabIndex = 15;
            button2.Text = "Reactivar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 13F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(3, 15);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(195, 38);
            comboBox1.TabIndex = 16;
            comboBox1.DropDown += comboBox1_DropDown;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(Datainven, 0, 0);
            tableLayoutPanel1.Location = new Point(42, 179);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1153, 507);
            tableLayoutPanel1.TabIndex = 17;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 119F));
            tableLayoutPanel2.Controls.Add(bttEliminar, 1, 0);
            tableLayoutPanel2.Controls.Add(bttActu, 0, 0);
            tableLayoutPanel2.Controls.Add(bttEditar, 2, 0);
            tableLayoutPanel2.Location = new Point(856, 693);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(368, 96);
            tableLayoutPanel2.TabIndex = 18;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(comboBox1, 0, 0);
            tableLayoutPanel3.Controls.Add(button2, 1, 0);
            tableLayoutPanel3.Location = new Point(789, 64);
            tableLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(403, 69);
            tableLayoutPanel3.TabIndex = 19;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61.37931F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.62069F));
            tableLayoutPanel4.Controls.Add(txtBusqueda, 0, 1);
            tableLayoutPanel4.Controls.Add(button1, 1, 1);
            tableLayoutPanel4.Controls.Add(label1, 0, 0);
            tableLayoutPanel4.Location = new Point(46, 16);
            tableLayoutPanel4.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(663, 133);
            tableLayoutPanel4.TabIndex = 20;
            // 
            // FormInventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1238, 788);
            Controls.Add(tableLayoutPanel4);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormInventario";
            Text = " ";
            Load += FormInventario_Load;
            ((System.ComponentModel.ISupportInitialize)Datainven).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button bttEliminar;
        private Button bttEditar;
        private TextBox txtBusqueda;
        private DataGridView Datainven;
        private Button bttActu;
        private Label label1;
        private Button button1;
        private Button button2;
        private ComboBox comboBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
    }
}