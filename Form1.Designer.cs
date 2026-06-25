namespace pruebaventas
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            linkLabel1 = new LinkLabel();
            pictureBox7 = new PictureBox();
            label1 = new Label();
            linkLCerrar = new LinkLabel();
            linkLAgregar = new LinkLabel();
            pictureBox3 = new PictureBox();
            pictureBox5 = new PictureBox();
            linkLVenta = new LinkLabel();
            pictureBox2 = new PictureBox();
            linkLInventario = new LinkLabel();
            label2 = new Label();
            pictureBox6 = new PictureBox();
            panel3 = new Panel();
            panelVentas = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label3 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox4 = new PictureBox();
            linkLReportes = new LinkLabel();
            linkDeudas = new LinkLabel();
            tableLayoutPanel4 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.White;
            linkLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.DisabledLinkColor = Color.LightGray;
            linkLabel1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.ForeColor = Color.LightGray;
            linkLabel1.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLabel1.LinkColor = Color.Silver;
            linkLabel1.Location = new Point(95, 90);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(137, 90);
            linkLabel1.TabIndex = 14;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Cotización";
            linkLabel1.TextAlign = ContentAlignment.MiddleCenter;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // pictureBox7
            // 
            pictureBox7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(3, 92);
            pictureBox7.Margin = new Padding(3, 2, 3, 2);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(86, 86);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 0;
            pictureBox7.TabStop = false;
            pictureBox7.Click += pictureBox7_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(3, 46);
            label1.Name = "label1";
            label1.Size = new Size(230, 50);
            label1.TabIndex = 10;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // linkLCerrar
            // 
            linkLCerrar.AutoSize = true;
            linkLCerrar.BackColor = Color.SteelBlue;
            linkLCerrar.Dock = DockStyle.Fill;
            linkLCerrar.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLCerrar.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLCerrar.LinkColor = Color.FromArgb(0, 0, 0, 0);
            linkLCerrar.Location = new Point(3, 0);
            linkLCerrar.Name = "linkLCerrar";
            linkLCerrar.Size = new Size(234, 30);
            linkLCerrar.TabIndex = 4;
            linkLCerrar.TabStop = true;
            linkLCerrar.Text = "Cerrar Sesión";
            linkLCerrar.TextAlign = ContentAlignment.MiddleCenter;
            linkLCerrar.LinkClicked += linkLCerrar_LinkClicked;
            // 
            // linkLAgregar
            // 
            linkLAgregar.ActiveLinkColor = Color.White;
            linkLAgregar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            linkLAgregar.AutoSize = true;
            linkLAgregar.BackColor = Color.Transparent;
            linkLAgregar.DisabledLinkColor = Color.LightGray;
            linkLAgregar.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLAgregar.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLAgregar.LinkColor = Color.LightGray;
            linkLAgregar.LinkVisited = true;
            linkLAgregar.Location = new Point(95, 30);
            linkLAgregar.Name = "linkLAgregar";
            linkLAgregar.Size = new Size(137, 30);
            linkLAgregar.TabIndex = 1;
            linkLAgregar.TabStop = true;
            linkLAgregar.Text = "Agregar";
            linkLAgregar.TextAlign = ContentAlignment.MiddleCenter;
            linkLAgregar.VisitedLinkColor = Color.LightGray;
            linkLAgregar.LinkClicked += linkLAgregar_LinkClicked;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(86, 84);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 182);
            pictureBox5.Margin = new Padding(3, 2, 3, 2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(86, 86);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            pictureBox5.BackgroundImageChanged += label1_Click;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // linkLVenta
            // 
            linkLVenta.ActiveLinkColor = Color.White;
            linkLVenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            linkLVenta.AutoSize = true;
            linkLVenta.DisabledLinkColor = Color.LightGray;
            linkLVenta.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLVenta.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLVenta.LinkColor = Color.LightGray;
            linkLVenta.Location = new Point(95, 180);
            linkLVenta.Name = "linkLVenta";
            linkLVenta.Size = new Size(137, 90);
            linkLVenta.TabIndex = 3;
            linkLVenta.TabStop = true;
            linkLVenta.Text = "Ventas";
            linkLVenta.TextAlign = ContentAlignment.MiddleCenter;
            linkLVenta.LinkClicked += linkLVenta_LinkClicked;
            // 
            // pictureBox2
            // 
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 363);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(86, 84);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // linkLInventario
            // 
            linkLInventario.ActiveLinkColor = Color.White;
            linkLInventario.AutoSize = true;
            linkLInventario.Cursor = Cursors.Hand;
            linkLInventario.Dock = DockStyle.Fill;
            linkLInventario.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLInventario.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLInventario.LinkColor = Color.LightGray;
            linkLInventario.Location = new Point(95, 360);
            linkLInventario.Name = "linkLInventario";
            linkLInventario.Size = new Size(137, 90);
            linkLInventario.TabIndex = 5;
            linkLInventario.TabStop = true;
            linkLInventario.Text = "Inventario";
            linkLInventario.TextAlign = ContentAlignment.MiddleCenter;
            linkLInventario.LinkClicked += linkLInventario_LinkClicked;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(131, 15);
            label2.Name = "label2";
            label2.Size = new Size(521, 65);
            label2.TabIndex = 3;
            label2.Text = "Novedades Jheremy ";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.BackgroundImage = (Image)resources.GetObject("pictureBox6.BackgroundImage");
            pictureBox6.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox6.Location = new Point(787, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(121, 90);
            pictureBox6.TabIndex = 8;
            pictureBox6.TabStop = false;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel3.BackColor = Color.Transparent;
            panel3.BackgroundImage = Properties.Resources.supermercado;
            panel3.BackgroundImageLayout = ImageLayout.Zoom;
            panel3.Location = new Point(1715, -3);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(102, 67);
            panel3.TabIndex = 4;
            // 
            // panelVentas
            // 
            panelVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelVentas.AutoSize = true;
            panelVentas.BackColor = SystemColors.ControlLightLight;
            panelVentas.Location = new Point(279, 102);
            panelVentas.Name = "panelVentas";
            panelVentas.Size = new Size(1051, 800);
            panelVentas.TabIndex = 2;
            panelVentas.Paint += panelVentas_Paint;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.BackColor = Color.SteelBlue;
            tableLayoutPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 127F));
            tableLayoutPanel1.Controls.Add(pictureBox6, 1, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Location = new Point(279, 3);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(911, 96);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.AutoSize = true;
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel2.BackgroundImageLayout = ImageLayout.Stretch;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label1, 0, 1);
            tableLayoutPanel2.Controls.Add(label3, 0, 0);
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel2.Size = new Size(236, 96);
            tableLayoutPanel2.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGray;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(128, 30);
            label3.TabIndex = 11;
            label3.Text = "Bienvenido";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel3.BackColor = Color.Transparent;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 143F));
            tableLayoutPanel3.Controls.Add(button1, 1, 6);
            tableLayoutPanel3.Controls.Add(pictureBox1, 0, 5);
            tableLayoutPanel3.Controls.Add(pictureBox4, 0, 3);
            tableLayoutPanel3.Controls.Add(linkLReportes, 1, 3);
            tableLayoutPanel3.Controls.Add(pictureBox3, 0, 0);
            tableLayoutPanel3.Controls.Add(pictureBox2, 0, 4);
            tableLayoutPanel3.Controls.Add(pictureBox7, 0, 1);
            tableLayoutPanel3.Controls.Add(linkLInventario, 1, 4);
            tableLayoutPanel3.Controls.Add(linkLVenta, 1, 2);
            tableLayoutPanel3.Controls.Add(pictureBox5, 0, 2);
            tableLayoutPanel3.Controls.Add(linkLAgregar, 1, 0);
            tableLayoutPanel3.Controls.Add(linkLabel1, 1, 1);
            tableLayoutPanel3.Controls.Add(linkDeudas, 1, 5);
            tableLayoutPanel3.Cursor = Cursors.Hand;
            tableLayoutPanel3.Location = new Point(4, 119);
            tableLayoutPanel3.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 7;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.Size = new Size(235, 580);
            tableLayoutPanel3.TabIndex = 11;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.Location = new Point(95, 543);
            button1.Name = "button1";
            button1.Size = new Size(137, 34);
            button1.TabIndex = 13;
            button1.Text = "Cerrar Sesiòn";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Enabled = false;
            pictureBox1.Location = new Point(3, 453);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(86, 84);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Dock = DockStyle.Fill;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(3, 273);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(86, 84);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click_1;
            // 
            // linkLReportes
            // 
            linkLReportes.ActiveLinkColor = Color.White;
            linkLReportes.AutoSize = true;
            linkLReportes.Dock = DockStyle.Fill;
            linkLReportes.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLReportes.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLReportes.LinkColor = Color.LightGray;
            linkLReportes.Location = new Point(95, 270);
            linkLReportes.Name = "linkLReportes";
            linkLReportes.Size = new Size(137, 90);
            linkLReportes.TabIndex = 15;
            linkLReportes.TabStop = true;
            linkLReportes.Text = "Reportes";
            linkLReportes.TextAlign = ContentAlignment.MiddleCenter;
            linkLReportes.LinkClicked += linkLReportes_LinkClicked_1;
            // 
            // linkDeudas
            // 
            linkDeudas.ActiveLinkColor = Color.White;
            linkDeudas.AutoSize = true;
            linkDeudas.BackColor = Color.Transparent;
            linkDeudas.DisabledLinkColor = Color.LightGray;
            linkDeudas.Dock = DockStyle.Fill;
            linkDeudas.Enabled = false;
            linkDeudas.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkDeudas.LinkBehavior = LinkBehavior.NeverUnderline;
            linkDeudas.LinkColor = Color.Transparent;
            linkDeudas.Location = new Point(95, 450);
            linkDeudas.Name = "linkDeudas";
            linkDeudas.Size = new Size(137, 90);
            linkDeudas.TabIndex = 18;
            linkDeudas.TabStop = true;
            linkDeudas.Text = "Deudas";
            linkDeudas.TextAlign = ContentAlignment.MiddleCenter;
            linkDeudas.Visible = false;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            tableLayoutPanel4.AutoSize = true;
            tableLayoutPanel4.BackColor = Color.Transparent;
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(linkLCerrar, 0, 0);
            tableLayoutPanel4.Location = new Point(6, 895);
            tableLayoutPanel4.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(240, 30);
            tableLayoutPanel4.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1192, 749);
            Controls.Add(panelVentas);
            Controls.Add(tableLayoutPanel4);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel3);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Sistema Ventas";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private LinkLabel linkLAgregar;
        private LinkLabel linkLVenta;
        private LinkLabel linkLCerrar;
        private LinkLabel linkLInventario;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private Label label1;
        private PictureBox pictureBox5;
        private Panel panel3;
        private PictureBox pictureBox7;
        private LinkLabel linkLabel1;
        private Label label2;
        private PictureBox pictureBox6;
        private Panel panelVentas;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Label label3;
        private LinkLabel linkDeudas;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private LinkLabel linkLReportes;
        private Button button1;
    }
}
