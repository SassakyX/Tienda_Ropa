namespace pruebaventas
{
    partial class FormCredito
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCredito));
            dgvCredito = new DataGridView();
            colEliminarCredito = new DataGridViewButtonColumn();
            ColProducto = new DataGridViewTextBoxColumn();
            colCant = new DataGridViewTextBoxColumn();
            colSAntes = new DataGridViewTextBoxColumn();
            colDespues = new DataGridViewTextBoxColumn();
            colPGeneral = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            txtTotalCredito = new TextBox();
            lblTotalCredito = new Label();
            lbTelCredito = new Label();
            txtNumTeleCredito = new TextBox();
            txtDNICredito = new TextBox();
            txtApellidoCredito = new TextBox();
            txtNombreCredito = new TextBox();
            lbDNICredito = new Label();
            lbApellidoCredito = new Label();
            lbNombreCredito = new Label();
            dateTimePicker1 = new DateTimePicker();
            btCerrarCredito = new Button();
            btConfCredito = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCredito).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCredito
            // 
            dgvCredito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCredito.Columns.AddRange(new DataGridViewColumn[] { colEliminarCredito, ColProducto, colCant, colSAntes, colDespues, colPGeneral });
            dgvCredito.Location = new Point(147, 284);
            dgvCredito.Margin = new Padding(3, 4, 3, 4);
            dgvCredito.Name = "dgvCredito";
            dgvCredito.ReadOnly = true;
            dgvCredito.RowHeadersWidth = 51;
            dgvCredito.Size = new Size(550, 279);
            dgvCredito.TabIndex = 3;
            dgvCredito.CellContentClick += dgvCredito_CellContentClick;
            // 
            // colEliminarCredito
            // 
            colEliminarCredito.HeaderText = "Eliminar";
            colEliminarCredito.MinimumWidth = 6;
            colEliminarCredito.Name = "colEliminarCredito";
            colEliminarCredito.ReadOnly = true;
            colEliminarCredito.Visible = false;
            colEliminarCredito.Width = 60;
            // 
            // ColProducto
            // 
            ColProducto.HeaderText = "Producto";
            ColProducto.MinimumWidth = 6;
            ColProducto.Name = "ColProducto";
            ColProducto.ReadOnly = true;
            ColProducto.Width = 65;
            // 
            // colCant
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCant.DefaultCellStyle = dataGridViewCellStyle1;
            colCant.HeaderText = "Cant";
            colCant.MinimumWidth = 6;
            colCant.Name = "colCant";
            colCant.ReadOnly = true;
            colCant.Width = 40;
            // 
            // colSAntes
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSAntes.DefaultCellStyle = dataGridViewCellStyle2;
            colSAntes.HeaderText = "Stock antes de venta";
            colSAntes.MinimumWidth = 6;
            colSAntes.Name = "colSAntes";
            colSAntes.ReadOnly = true;
            colSAntes.Width = 125;
            // 
            // colDespues
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDespues.DefaultCellStyle = dataGridViewCellStyle3;
            colDespues.HeaderText = "Stock despues de venta";
            colDespues.MinimumWidth = 6;
            colDespues.Name = "colDespues";
            colDespues.ReadOnly = true;
            colDespues.Width = 125;
            // 
            // colPGeneral
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPGeneral.DefaultCellStyle = dataGridViewCellStyle4;
            colPGeneral.HeaderText = "P general";
            colPGeneral.MinimumWidth = 6;
            colPGeneral.Name = "colPGeneral";
            colPGeneral.ReadOnly = true;
            colPGeneral.Width = 82;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtTotalCredito);
            groupBox1.Controls.Add(lblTotalCredito);
            groupBox1.Controls.Add(lbTelCredito);
            groupBox1.Controls.Add(txtNumTeleCredito);
            groupBox1.Controls.Add(txtDNICredito);
            groupBox1.Controls.Add(txtApellidoCredito);
            groupBox1.Controls.Add(txtNombreCredito);
            groupBox1.Controls.Add(lbDNICredito);
            groupBox1.Controls.Add(lbApellidoCredito);
            groupBox1.Controls.Add(lbNombreCredito);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Location = new Point(147, 40);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(550, 219);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Informacion de Credito";
            // 
            // txtTotalCredito
            // 
            txtTotalCredito.Enabled = false;
            txtTotalCredito.Location = new Point(418, 173);
            txtTotalCredito.Margin = new Padding(3, 4, 3, 4);
            txtTotalCredito.Name = "txtTotalCredito";
            txtTotalCredito.Size = new Size(71, 27);
            txtTotalCredito.TabIndex = 10;
            // 
            // lblTotalCredito
            // 
            lblTotalCredito.AutoSize = true;
            lblTotalCredito.Location = new Point(405, 149);
            lblTotalCredito.Name = "lblTotalCredito";
            lblTotalCredito.Size = new Size(125, 20);
            lblTotalCredito.TabIndex = 9;
            lblTotalCredito.Text = "Total de la deuda";
            // 
            // lbTelCredito
            // 
            lbTelCredito.AutoSize = true;
            lbTelCredito.Location = new Point(7, 123);
            lbTelCredito.Name = "lbTelCredito";
            lbTelCredito.Size = new Size(67, 20);
            lbTelCredito.TabIndex = 8;
            lbTelCredito.Text = "Telefono";
            // 
            // txtNumTeleCredito
            // 
            txtNumTeleCredito.Location = new Point(73, 119);
            txtNumTeleCredito.Margin = new Padding(3, 4, 3, 4);
            txtNumTeleCredito.Name = "txtNumTeleCredito";
            txtNumTeleCredito.Size = new Size(125, 27);
            txtNumTeleCredito.TabIndex = 7;
            txtNumTeleCredito.KeyPress += txtNumTeleCredito_KeyPress;
            // 
            // txtDNICredito
            // 
            txtDNICredito.Location = new Point(429, 39);
            txtDNICredito.Margin = new Padding(3, 4, 3, 4);
            txtDNICredito.Name = "txtDNICredito";
            txtDNICredito.Size = new Size(114, 27);
            txtDNICredito.TabIndex = 6;
            txtDNICredito.KeyPress += txtDNICredito_KeyPress;
            // 
            // txtApellidoCredito
            // 
            txtApellidoCredito.Location = new Point(271, 39);
            txtApellidoCredito.Margin = new Padding(3, 4, 3, 4);
            txtApellidoCredito.Name = "txtApellidoCredito";
            txtApellidoCredito.Size = new Size(114, 27);
            txtApellidoCredito.TabIndex = 5;
            txtApellidoCredito.TextChanged += txtApellidoCredito_TextChanged;
            txtApellidoCredito.KeyPress += txtApellidoCredito_KeyPress;
            // 
            // txtNombreCredito
            // 
            txtNombreCredito.Location = new Point(72, 39);
            txtNombreCredito.Margin = new Padding(3, 4, 3, 4);
            txtNombreCredito.Name = "txtNombreCredito";
            txtNombreCredito.Size = new Size(126, 27);
            txtNombreCredito.TabIndex = 4;
            txtNombreCredito.TextChanged += txtNombreCredito_TextChanged;
            txtNombreCredito.KeyPress += txtNombreCredito_KeyPress;
            // 
            // lbDNICredito
            // 
            lbDNICredito.AutoSize = true;
            lbDNICredito.Location = new Point(392, 43);
            lbDNICredito.Name = "lbDNICredito";
            lbDNICredito.Size = new Size(35, 20);
            lbDNICredito.TabIndex = 3;
            lbDNICredito.Text = "DNI";
            // 
            // lbApellidoCredito
            // 
            lbApellidoCredito.AutoSize = true;
            lbApellidoCredito.Location = new Point(206, 43);
            lbApellidoCredito.Name = "lbApellidoCredito";
            lbApellidoCredito.Size = new Size(66, 20);
            lbApellidoCredito.TabIndex = 2;
            lbApellidoCredito.Text = "Apellido";
            // 
            // lbNombreCredito
            // 
            lbNombreCredito.AutoSize = true;
            lbNombreCredito.Location = new Point(7, 44);
            lbNombreCredito.Name = "lbNombreCredito";
            lbNombreCredito.Size = new Size(64, 20);
            lbNombreCredito.TabIndex = 1;
            lbNombreCredito.Text = "Nombre";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(21, 173);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(243, 27);
            dateTimePicker1.TabIndex = 0;
            // 
            // btCerrarCredito
            // 
            btCerrarCredito.Location = new Point(768, 517);
            btCerrarCredito.Margin = new Padding(3, 4, 3, 4);
            btCerrarCredito.Name = "btCerrarCredito";
            btCerrarCredito.Size = new Size(91, 31);
            btCerrarCredito.TabIndex = 5;
            btCerrarCredito.Text = "Cerrar";
            btCerrarCredito.UseVisualStyleBackColor = true;
            btCerrarCredito.Click += btCerrarCredito_Click;
            // 
            // btConfCredito
            // 
            btConfCredito.Location = new Point(727, 284);
            btConfCredito.Margin = new Padding(3, 4, 3, 4);
            btConfCredito.Name = "btConfCredito";
            btConfCredito.Size = new Size(162, 31);
            btConfCredito.TabIndex = 6;
            btConfCredito.Text = "Confirmar Credito";
            btConfCredito.UseVisualStyleBackColor = true;
            btConfCredito.Click += btConfCredito_Click;
            // 
            // button1
            // 
            button1.Location = new Point(768, 408);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(91, 31);
            button1.TabIndex = 7;
            button1.Text = "Editar ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormCredito
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(button1);
            Controls.Add(btConfCredito);
            Controls.Add(btCerrarCredito);
            Controls.Add(groupBox1);
            Controls.Add(dgvCredito);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormCredito";
            Text = "Credito";
            FormClosing += FormCredito_FormClosing;
            Load += FormCredito_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCredito).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCredito;
        private DataGridViewButtonColumn colEliminarCredito;
        private DataGridViewTextBoxColumn ColProducto;
        private DataGridViewTextBoxColumn colCant;
        private DataGridViewTextBoxColumn colSAntes;
        private DataGridViewTextBoxColumn colDespues;
        private DataGridViewTextBoxColumn colPGeneral;
        private GroupBox groupBox1;
        private TextBox txtApellidoCredito;
        private TextBox txtNombreCredito;
        private Label lbDNICredito;
        private Label lbApellidoCredito;
        private Label lbNombreCredito;
        private DateTimePicker dateTimePicker1;
        private Label lbTelCredito;
        private TextBox txtNumTeleCredito;
        private TextBox txtDNICredito;
        private Button btCerrarCredito;
        private Button btConfCredito;
        private TextBox txtTotalCredito;
        private Label lblTotalCredito;
        private Button button1;
    }
}