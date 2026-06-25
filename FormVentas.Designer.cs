namespace pruebaventas
{
    partial class FormVentas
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
            groupBoxConVentas = new GroupBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            lbVuel = new Label();
            txtDescuento = new TextBox();
            txtbCant = new TextBox();
            lblDescuento = new Label();
            lbCantidad = new Label();
            txtbStock = new TextBox();
            lbPrecio = new Label();
            lbStock = new Label();
            lbVuelto = new Label();
            lbTotal = new Label();
            lbTot = new Label();
            txtbPrecio = new TextBox();
            lbSimS = new Label();
            btCredito = new Button();
            btEditar = new Button();
            btAgregarVenta = new Button();
            tableLayoutPanel3 = new TableLayoutPanel();
            label1 = new Label();
            textcod = new TextBox();
            lbNombreProducto = new Label();
            txtbNombre = new TextBox();
            lblCel = new Label();
            txtTelefono = new TextBox();
            txtbPagaCon = new TextBox();
            CbTipoDePago = new ComboBox();
            lbPagaCon = new Label();
            lbTipoPago = new Label();
            lblDni = new Label();
            txtDniCliente = new TextBox();
            txtNomCliente = new TextBox();
            lblCliente = new Label();
            btImprimir = new Button();
            dgvInfo = new DataGridView();
            btEliminar = new DataGridViewButtonColumn();
            ColProducto = new DataGridViewTextBoxColumn();
            colCant = new DataGridViewTextBoxColumn();
            colSAntes = new DataGridViewTextBoxColumn();
            colDespues = new DataGridViewTextBoxColumn();
            colPGeneral = new DataGridViewTextBoxColumn();
            Descuento = new DataGridViewTextBoxColumn();
            btCerrar = new Button();
            btTerminar = new Button();
            btCancelarV = new Button();
            button1 = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            groupBoxConVentas.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInfo).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxConVentas
            // 
            groupBoxConVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxConVentas.BackColor = Color.WhiteSmoke;
            groupBoxConVentas.Controls.Add(tableLayoutPanel4);
            groupBoxConVentas.Controls.Add(tableLayoutPanel3);
            groupBoxConVentas.Font = new Font("Segoe UI", 13F);
            groupBoxConVentas.Location = new Point(296, 15);
            groupBoxConVentas.Name = "groupBoxConVentas";
            groupBoxConVentas.Size = new Size(643, 277);
            groupBoxConVentas.TabIndex = 0;
            groupBoxConVentas.TabStop = false;
            groupBoxConVentas.Text = "Venta de productos";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel4.BackColor = Color.WhiteSmoke;
            tableLayoutPanel4.ColumnCount = 7;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.082409F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.0554676F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.6801157F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.6628246F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.8184433F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5360231F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.1037464F));
            tableLayoutPanel4.Controls.Add(lbVuel, 6, 2);
            tableLayoutPanel4.Controls.Add(txtDescuento, 4, 1);
            tableLayoutPanel4.Controls.Add(txtbCant, 2, 1);
            tableLayoutPanel4.Controls.Add(lblDescuento, 4, 0);
            tableLayoutPanel4.Controls.Add(lbCantidad, 2, 0);
            tableLayoutPanel4.Controls.Add(txtbStock, 3, 1);
            tableLayoutPanel4.Controls.Add(lbPrecio, 1, 0);
            tableLayoutPanel4.Controls.Add(lbStock, 3, 0);
            tableLayoutPanel4.Controls.Add(lbVuelto, 5, 2);
            tableLayoutPanel4.Controls.Add(lbTotal, 5, 1);
            tableLayoutPanel4.Controls.Add(lbTot, 6, 1);
            tableLayoutPanel4.Controls.Add(txtbPrecio, 1, 1);
            tableLayoutPanel4.Controls.Add(lbSimS, 0, 1);
            tableLayoutPanel4.Controls.Add(btCredito, 3, 2);
            tableLayoutPanel4.Controls.Add(btEditar, 2, 2);
            tableLayoutPanel4.Controls.Add(btAgregarVenta, 1, 2);
            tableLayoutPanel4.Location = new Point(6, 169);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20.6896534F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 32.6923065F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 47.1153831F));
            tableLayoutPanel4.Size = new Size(631, 108);
            tableLayoutPanel4.TabIndex = 32;
            // 
            // lbVuel
            // 
            lbVuel.AutoSize = true;
            lbVuel.Font = new Font("Segoe UI", 12F);
            lbVuel.Location = new Point(556, 57);
            lbVuel.Name = "lbVuel";
            lbVuel.Size = new Size(25, 21);
            lbVuel.TabIndex = 24;
            lbVuel.Text = ".....";
            // 
            // txtDescuento
            // 
            txtDescuento.Font = new Font("Segoe UI", 12F);
            txtDescuento.Location = new Point(296, 25);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(83, 29);
            txtDescuento.TabIndex = 29;
            txtDescuento.TextChanged += txtDescuento_TextChanged;
            txtDescuento.KeyPress += txtDescuento_KeyPress;
            txtDescuento.Leave += txtDescuento_Leave;
            // 
            // txtbCant
            // 
            txtbCant.Font = new Font("Segoe UI", 12F);
            txtbCant.Location = new Point(149, 25);
            txtbCant.Name = "txtbCant";
            txtbCant.Size = new Size(71, 29);
            txtbCant.TabIndex = 8;
            txtbCant.TextChanged += txtbCant_TextChanged;
            txtbCant.KeyPress += txtbCant_KeyPress;
            txtbCant.Leave += txtbCant_Leave_1;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 12F);
            lblDescuento.Location = new Point(296, 0);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(83, 21);
            lblDescuento.TabIndex = 28;
            lblDescuento.Text = "Descuento";
            lblDescuento.Click += label2_Click;
            // 
            // lbCantidad
            // 
            lbCantidad.AutoSize = true;
            lbCantidad.Font = new Font("Segoe UI", 12F);
            lbCantidad.Location = new Point(149, 0);
            lbCantidad.Name = "lbCantidad";
            lbCantidad.Size = new Size(72, 21);
            lbCantidad.TabIndex = 3;
            lbCantidad.Text = "Cantidad";
            // 
            // txtbStock
            // 
            txtbStock.Enabled = false;
            txtbStock.Font = new Font("Segoe UI", 12F);
            txtbStock.Location = new Point(229, 25);
            txtbStock.Name = "txtbStock";
            txtbStock.Size = new Size(60, 29);
            txtbStock.TabIndex = 9;
            txtbStock.TextChanged += txtbStock_TextChanged;
            txtbStock.KeyPress += txtbStock_KeyPress_1;
            txtbStock.Leave += txtbStock_Leave_1;
            // 
            // lbPrecio
            // 
            lbPrecio.AutoSize = true;
            lbPrecio.Font = new Font("Segoe UI", 12F);
            lbPrecio.Location = new Point(54, 0);
            lbPrecio.Name = "lbPrecio";
            lbPrecio.Size = new Size(53, 21);
            lbPrecio.TabIndex = 2;
            lbPrecio.Text = "Precio";
            // 
            // lbStock
            // 
            lbStock.AutoSize = true;
            lbStock.Font = new Font("Segoe UI", 12F);
            lbStock.Location = new Point(229, 0);
            lbStock.Name = "lbStock";
            lbStock.Size = new Size(47, 21);
            lbStock.TabIndex = 4;
            lbStock.Text = "Stock";
            // 
            // lbVuelto
            // 
            lbVuelto.AutoSize = true;
            lbVuelto.Font = new Font("Segoe UI", 12F);
            lbVuelto.Location = new Point(477, 57);
            lbVuelto.Name = "lbVuelto";
            lbVuelto.Size = new Size(72, 21);
            lbVuelto.TabIndex = 20;
            lbVuelto.Text = "Vuelto s/";
            // 
            // lbTotal
            // 
            lbTotal.AutoSize = true;
            lbTotal.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTotal.Location = new Point(477, 22);
            lbTotal.Name = "lbTotal";
            lbTotal.Size = new Size(72, 25);
            lbTotal.TabIndex = 19;
            lbTotal.Text = "Total s/";
            // 
            // lbTot
            // 
            lbTot.AutoSize = true;
            lbTot.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTot.Location = new Point(556, 22);
            lbTot.Name = "lbTot";
            lbTot.Size = new Size(25, 21);
            lbTot.TabIndex = 23;
            lbTot.Text = ".....";
            lbTot.Click += lbTot_Click;
            // 
            // txtbPrecio
            // 
            txtbPrecio.Enabled = false;
            txtbPrecio.Font = new Font("Segoe UI", 12F);
            txtbPrecio.Location = new Point(54, 25);
            txtbPrecio.Name = "txtbPrecio";
            txtbPrecio.Size = new Size(64, 29);
            txtbPrecio.TabIndex = 7;
            txtbPrecio.TextChanged += txtbPrecio_TextChanged;
            txtbPrecio.KeyPress += txtbPrecio_KeyPress;
            txtbPrecio.Leave += txtbPrecio_Leave;
            // 
            // lbSimS
            // 
            lbSimS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lbSimS.AutoSize = true;
            lbSimS.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbSimS.Location = new Point(21, 22);
            lbSimS.Name = "lbSimS";
            lbSimS.Size = new Size(27, 35);
            lbSimS.TabIndex = 6;
            lbSimS.Text = "s/";
            lbSimS.TextAlign = ContentAlignment.MiddleRight;
            lbSimS.Click += lbSimS_Click;
            // 
            // btCredito
            // 
            btCredito.Font = new Font("Segoe UI", 12F);
            btCredito.Location = new Point(229, 60);
            btCredito.Name = "btCredito";
            btCredito.Size = new Size(60, 41);
            btCredito.TabIndex = 22;
            btCredito.Text = "Credito";
            btCredito.UseVisualStyleBackColor = true;
            btCredito.Visible = false;
            btCredito.Click += btCredito_Click;
            // 
            // btEditar
            // 
            btEditar.Font = new Font("Segoe UI", 12F);
            btEditar.Location = new Point(149, 60);
            btEditar.Name = "btEditar";
            btEditar.Size = new Size(65, 41);
            btEditar.TabIndex = 25;
            btEditar.Text = "Editar";
            btEditar.UseVisualStyleBackColor = true;
            btEditar.Click += btEditar_Click_1;
            // 
            // btAgregarVenta
            // 
            btAgregarVenta.Font = new Font("Segoe UI", 12F);
            btAgregarVenta.Location = new Point(54, 60);
            btAgregarVenta.Name = "btAgregarVenta";
            btAgregarVenta.Size = new Size(89, 41);
            btAgregarVenta.TabIndex = 5;
            btAgregarVenta.Text = "Agregar";
            btAgregarVenta.UseVisualStyleBackColor = true;
            btAgregarVenta.Click += btAgregarVenta_Click;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel3.BackColor = Color.WhiteSmoke;
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.01681F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.098671F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.9658432F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 103F));
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Controls.Add(textcod, 0, 1);
            tableLayoutPanel3.Controls.Add(lbNombreProducto, 0, 2);
            tableLayoutPanel3.Controls.Add(txtbNombre, 0, 3);
            tableLayoutPanel3.Controls.Add(lblCel, 3, 2);
            tableLayoutPanel3.Controls.Add(txtTelefono, 3, 3);
            tableLayoutPanel3.Controls.Add(txtbPagaCon, 3, 0);
            tableLayoutPanel3.Controls.Add(CbTipoDePago, 3, 1);
            tableLayoutPanel3.Controls.Add(lbPagaCon, 2, 0);
            tableLayoutPanel3.Controls.Add(lbTipoPago, 2, 1);
            tableLayoutPanel3.Controls.Add(lblDni, 1, 2);
            tableLayoutPanel3.Controls.Add(txtDniCliente, 1, 3);
            tableLayoutPanel3.Controls.Add(txtNomCliente, 2, 3);
            tableLayoutPanel3.Controls.Add(lblCliente, 2, 2);
            tableLayoutPanel3.Location = new Point(6, 30);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25.5813961F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 18.60465F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 29.457365F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(631, 138);
            tableLayoutPanel3.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(152, 21);
            label1.TabIndex = 26;
            label1.Text = "Código del producto";
            // 
            // textcod
            // 
            textcod.Font = new Font("Segoe UI", 12F);
            textcod.Location = new Point(3, 36);
            textcod.Margin = new Padding(3, 2, 3, 2);
            textcod.Name = "textcod";
            textcod.Size = new Size(215, 29);
            textcod.TabIndex = 27;
            textcod.TextChanged += textBox1_TextChanged;
            textcod.KeyPress += textcod_KeyPress;
            // 
            // lbNombreProducto
            // 
            lbNombreProducto.AutoSize = true;
            lbNombreProducto.Font = new Font("Segoe UI", 12F);
            lbNombreProducto.Location = new Point(3, 69);
            lbNombreProducto.Name = "lbNombreProducto";
            lbNombreProducto.Size = new Size(160, 21);
            lbNombreProducto.TabIndex = 0;
            lbNombreProducto.Text = "Nombre del producto";
            // 
            // txtbNombre
            // 
            txtbNombre.Font = new Font("Segoe UI", 12F);
            txtbNombre.Location = new Point(3, 98);
            txtbNombre.Name = "txtbNombre";
            txtbNombre.Size = new Size(215, 29);
            txtbNombre.TabIndex = 1;
            txtbNombre.TextChanged += txtbNombre_TextChanged;
            txtbNombre.KeyPress += txtbNombre_KeyPress_1;
            // 
            // lblCel
            // 
            lblCel.AutoSize = true;
            lblCel.Font = new Font("Segoe UI", 12F);
            lblCel.Location = new Point(530, 69);
            lblCel.Name = "lblCel";
            lblCel.Size = new Size(68, 21);
            lblCel.TabIndex = 32;
            lblCel.Text = "Telefono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 12F);
            txtTelefono.Location = new Point(530, 98);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(98, 29);
            txtTelefono.TabIndex = 33;
            txtTelefono.KeyPress += txtTelefono_KeyPress;
            // 
            // txtbPagaCon
            // 
            txtbPagaCon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtbPagaCon.Font = new Font("Segoe UI", 12F);
            txtbPagaCon.Location = new Point(530, 3);
            txtbPagaCon.Name = "txtbPagaCon";
            txtbPagaCon.Size = new Size(98, 29);
            txtbPagaCon.TabIndex = 18;
            txtbPagaCon.TextChanged += txtbPagaCon_TextChanged;
            txtbPagaCon.KeyPress += txtbPagaCon_KeyPress;
            txtbPagaCon.Leave += txtbPagaCon_Leave;
            // 
            // CbTipoDePago
            // 
            CbTipoDePago.DropDownStyle = ComboBoxStyle.DropDownList;
            CbTipoDePago.Font = new Font("Segoe UI", 12F);
            CbTipoDePago.FormattingEnabled = true;
            CbTipoDePago.Items.AddRange(new object[] { "Efectivo", "Plin", "Yape" });
            CbTipoDePago.Location = new Point(530, 37);
            CbTipoDePago.Name = "CbTipoDePago";
            CbTipoDePago.Size = new Size(98, 29);
            CbTipoDePago.TabIndex = 16;
            // 
            // lbPagaCon
            // 
            lbPagaCon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbPagaCon.AutoSize = true;
            lbPagaCon.Font = new Font("Segoe UI", 12F);
            lbPagaCon.Location = new Point(351, 6);
            lbPagaCon.Name = "lbPagaCon";
            lbPagaCon.Size = new Size(173, 21);
            lbPagaCon.TabIndex = 10;
            lbPagaCon.Text = "Paga con:  s/";
            lbPagaCon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbTipoPago
            // 
            lbTipoPago.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbTipoPago.AutoSize = true;
            lbTipoPago.Font = new Font("Segoe UI", 12F);
            lbTipoPago.Location = new Point(351, 41);
            lbTipoPago.Name = "lbTipoPago";
            lbTipoPago.Size = new Size(173, 21);
            lbTipoPago.TabIndex = 17;
            lbTipoPago.Text = "Tipo de pago";
            lbTipoPago.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Segoe UI", 12F);
            lblDni.Location = new Point(224, 69);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(108, 21);
            lblDni.TabIndex = 30;
            lblDni.Text = "Dni del cliente";
            // 
            // txtDniCliente
            // 
            txtDniCliente.Font = new Font("Segoe UI", 12F);
            txtDniCliente.Location = new Point(224, 98);
            txtDniCliente.Name = "txtDniCliente";
            txtDniCliente.Size = new Size(121, 29);
            txtDniCliente.TabIndex = 31;
            txtDniCliente.KeyPress += txtDniCliente_KeyPress;
            // 
            // txtNomCliente
            // 
            txtNomCliente.Font = new Font("Segoe UI", 12F);
            txtNomCliente.Location = new Point(351, 98);
            txtNomCliente.Name = "txtNomCliente";
            txtNomCliente.Size = new Size(173, 29);
            txtNomCliente.TabIndex = 29;
            txtNomCliente.TextChanged += txtNomCliente_TextChanged;
            txtNomCliente.KeyPress += txtNomCliente_KeyPress;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 12F);
            lblCliente.Location = new Point(351, 69);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(142, 21);
            lblCliente.TabIndex = 28;
            lblCliente.Text = "Nombre del cliente";
            lblCliente.Click += label2_Click_1;
            // 
            // btImprimir
            // 
            btImprimir.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btImprimir.Font = new Font("Segoe UI", 14F);
            btImprimir.Location = new Point(3, 385);
            btImprimir.Name = "btImprimir";
            btImprimir.Size = new Size(272, 56);
            btImprimir.TabIndex = 21;
            btImprimir.Text = "Imprimir";
            btImprimir.UseVisualStyleBackColor = true;
            btImprimir.Click += btImprimir_Click;
            // 
            // dgvInfo
            // 
            dgvInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInfo.BackgroundColor = Color.White;
            dgvInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInfo.Columns.AddRange(new DataGridViewColumn[] { btEliminar, ColProducto, colCant, colSAntes, colDespues, colPGeneral, Descuento });
            dgvInfo.Location = new Point(3, 3);
            dgvInfo.Name = "dgvInfo";
            dgvInfo.ReadOnly = true;
            dgvInfo.RowHeadersWidth = 51;
            dgvInfo.Size = new Size(640, 279);
            dgvInfo.TabIndex = 2;
            dgvInfo.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btEliminar
            // 
            btEliminar.HeaderText = "Eliminar";
            btEliminar.MinimumWidth = 6;
            btEliminar.Name = "btEliminar";
            btEliminar.ReadOnly = true;
            // 
            // ColProducto
            // 
            ColProducto.HeaderText = "Producto";
            ColProducto.MinimumWidth = 6;
            ColProducto.Name = "ColProducto";
            ColProducto.ReadOnly = true;
            // 
            // colCant
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCant.DefaultCellStyle = dataGridViewCellStyle1;
            colCant.HeaderText = "Cant";
            colCant.MinimumWidth = 6;
            colCant.Name = "colCant";
            colCant.ReadOnly = true;
            // 
            // colSAntes
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSAntes.DefaultCellStyle = dataGridViewCellStyle2;
            colSAntes.HeaderText = "Stock antes de venta";
            colSAntes.MinimumWidth = 6;
            colSAntes.Name = "colSAntes";
            colSAntes.ReadOnly = true;
            // 
            // colDespues
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDespues.DefaultCellStyle = dataGridViewCellStyle3;
            colDespues.HeaderText = "Stock despues de venta";
            colDespues.MinimumWidth = 6;
            colDespues.Name = "colDespues";
            colDespues.ReadOnly = true;
            // 
            // colPGeneral
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPGeneral.DefaultCellStyle = dataGridViewCellStyle4;
            colPGeneral.HeaderText = "P general";
            colPGeneral.MinimumWidth = 6;
            colPGeneral.Name = "colPGeneral";
            colPGeneral.ReadOnly = true;
            // 
            // Descuento
            // 
            Descuento.HeaderText = "Descuento";
            Descuento.MinimumWidth = 6;
            Descuento.Name = "Descuento";
            Descuento.ReadOnly = true;
            // 
            // btCerrar
            // 
            btCerrar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btCerrar.Font = new Font("Segoe UI", 14F);
            btCerrar.Location = new Point(3, 504);
            btCerrar.Name = "btCerrar";
            btCerrar.Size = new Size(272, 54);
            btCerrar.TabIndex = 22;
            btCerrar.Text = "Cerrar";
            btCerrar.UseVisualStyleBackColor = true;
            btCerrar.Click += btCerrar_Click;
            // 
            // btTerminar
            // 
            btTerminar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btTerminar.Font = new Font("Segoe UI", 14F);
            btTerminar.Location = new Point(3, 31);
            btTerminar.Name = "btTerminar";
            btTerminar.Size = new Size(272, 56);
            btTerminar.TabIndex = 23;
            btTerminar.Text = "Confirmar Venta";
            btTerminar.UseVisualStyleBackColor = true;
            btTerminar.Click += btTerminar_Click;
            // 
            // btCancelarV
            // 
            btCancelarV.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btCancelarV.Font = new Font("Segoe UI", 14F);
            btCancelarV.Location = new Point(3, 267);
            btCancelarV.Name = "btCancelarV";
            btCancelarV.Size = new Size(272, 56);
            btCancelarV.TabIndex = 24;
            btCancelarV.Text = "Cancelar Venta";
            btCancelarV.UseVisualStyleBackColor = true;
            btCancelarV.Click += btCancelarV_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button1.Font = new Font("Segoe UI", 14F);
            button1.Location = new Point(3, 149);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(272, 56);
            button1.TabIndex = 25;
            button1.Text = "Previsualizar Boleta";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.BackColor = Color.WhiteSmoke;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btTerminar, 0, 0);
            tableLayoutPanel1.Controls.Add(button1, 0, 1);
            tableLayoutPanel1.Controls.Add(btCerrar, 0, 4);
            tableLayoutPanel1.Controls.Add(btImprimir, 0, 3);
            tableLayoutPanel1.Controls.Add(btCancelarV, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Left;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(278, 591);
            tableLayoutPanel1.TabIndex = 26;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(dgvInfo, 0, 0);
            tableLayoutPanel2.Location = new Point(293, 295);
            tableLayoutPanel2.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(646, 285);
            tableLayoutPanel2.TabIndex = 30;
            // 
            // FormVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 591);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(groupBoxConVentas);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVentas";
            Text = "Form2";
            Load += FormVentas_Load;
            groupBoxConVentas.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInfo).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxConVentas;
        private Label lbSimS;
        private Button btAgregarVenta;
        private Label lbStock;
        private Label lbCantidad;
        private Label lbPrecio;
        private TextBox txtbNombre;
        private Label lbNombreProducto;
        private TextBox txtbStock;
        private TextBox txtbCant;
        private TextBox txtbPrecio;
        private Label lbPagaCon;
        private ComboBox CbTipoDePago;
        private TextBox txtbPagaCon;
        private Label lbTipoPago;
        private DataGridView dgvInfo;
        private Label lbVuelto;
        private Label lbTotal;
        private Button btCredito;
        private Button btImprimir;
        private Label lbVuel;
        private Label lbTot;
        private Button btEditar;
        private Button btCerrar;
        private Button btTerminar;
        private Button btCancelarV;
        private TextBox textcod;
        private Label label1;
        private Button button1;
        private Label lblDescuento;
        private TextBox txtDescuento;
        private DataGridViewButtonColumn btEliminar;
        private DataGridViewTextBoxColumn ColProducto;
        private DataGridViewTextBoxColumn colCant;
        private DataGridViewTextBoxColumn colSAntes;
        private DataGridViewTextBoxColumn colDespues;
        private DataGridViewTextBoxColumn colPGeneral;
        private DataGridViewTextBoxColumn Descuento;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Label lblCliente;
        private TextBox txtNomCliente;
        private TextBox txtDniCliente;
        private Label lblDni;
        private Label lblCel;
        private TextBox txtTelefono;
    }
}