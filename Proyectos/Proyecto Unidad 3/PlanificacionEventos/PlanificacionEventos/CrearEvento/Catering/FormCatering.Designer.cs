namespace PlanificacionEventos
{
    partial class FormCatering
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCatering));
            this.btnAgregarComida = new System.Windows.Forms.Button();
            this.metroCBComida = new MetroFramework.Controls.MetroComboBox();
            this.gbComida = new System.Windows.Forms.GroupBox();
            this.lblCantidad = new MetroFramework.Controls.MetroLabel();
            this.metroTxtBoxCantidad = new MetroFramework.Controls.MetroTextBox();
            this.dgvComida = new System.Windows.Forms.DataGridView();
            this.comidaa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbBebidas = new System.Windows.Forms.GroupBox();
            this.metroLblCantidadBebida = new MetroFramework.Controls.MetroLabel();
            this.metroTxtBoxCantidadBebida = new MetroFramework.Controls.MetroTextBox();
            this.dgvBebida = new System.Windows.Forms.DataGridView();
            this.bebida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioBebida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidadBebida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioTotalBebida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroCBBebida = new MetroFramework.Controls.MetroComboBox();
            this.btnAgregarBebida = new System.Windows.Forms.Button();
            this.gbPostres = new System.Windows.Forms.GroupBox();
            this.metroLblCantidadPostres = new MetroFramework.Controls.MetroLabel();
            this.metroTxtBoxCantidadPostres = new MetroFramework.Controls.MetroTextBox();
            this.dgvPostres = new System.Windows.Forms.DataGridView();
            this.postre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioPostre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidadPostre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioTotalPostre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroCBPostres = new MetroFramework.Controls.MetroComboBox();
            this.btnAgregarPostres = new System.Windows.Forms.Button();
            this.gbMeseros = new System.Windows.Forms.GroupBox();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroTxtBoxMeseros = new MetroFramework.Controls.MetroTextBox();
            this.btnGuardarCatering = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.gbComida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComida)).BeginInit();
            this.gbBebidas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebida)).BeginInit();
            this.gbPostres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPostres)).BeginInit();
            this.gbMeseros.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAgregarComida
            // 
            this.btnAgregarComida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregarComida.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAgregarComida.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregarComida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarComida.Location = new System.Drawing.Point(92, 139);
            this.btnAgregarComida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAgregarComida.Name = "btnAgregarComida";
            this.btnAgregarComida.Size = new System.Drawing.Size(176, 42);
            this.btnAgregarComida.TabIndex = 0;
            this.btnAgregarComida.Text = "Agregar";
            this.btnAgregarComida.UseVisualStyleBackColor = false;
            this.btnAgregarComida.Click += new System.EventHandler(this.btnAgregarComida_Click);
            // 
            // metroCBComida
            // 
            this.metroCBComida.FormattingEnabled = true;
            this.metroCBComida.ItemHeight = 24;
            this.metroCBComida.Items.AddRange(new object[] {
            "Mini empanadas (de carne, pollo o verduras)",
            "Bocaditos de jamón y queso",
            "Tapas variadas (aceitunas, patatas bravas, calamares, etc.)",
            "Bruschettas (pan tostado con tomate, albahaca y aceite de oliva)",
            "Guacamole con nachos",
            "Mini quiches (de espinaca, jamón o queso)",
            "Rollitos de primavera (fritos o frescos)",
            "Tacos (con carne, pollo o vegetales)",
            "Paella (de mariscos, pollo o mixta)",
            "Carnes asadas (costillas, pechugas de pollo, cerdo a la parrilla)"});
            this.metroCBComida.Location = new System.Drawing.Point(52, 48);
            this.metroCBComida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroCBComida.Name = "metroCBComida";
            this.metroCBComida.Size = new System.Drawing.Size(239, 30);
            this.metroCBComida.TabIndex = 1;
            this.metroCBComida.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // gbComida
            // 
            this.gbComida.AutoSize = true;
            this.gbComida.Controls.Add(this.lblCantidad);
            this.gbComida.Controls.Add(this.metroTxtBoxCantidad);
            this.gbComida.Controls.Add(this.dgvComida);
            this.gbComida.Controls.Add(this.metroCBComida);
            this.gbComida.Controls.Add(this.btnAgregarComida);
            this.gbComida.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbComida.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbComida.Location = new System.Drawing.Point(60, 61);
            this.gbComida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbComida.Name = "gbComida";
            this.gbComida.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbComida.Size = new System.Drawing.Size(1421, 245);
            this.gbComida.TabIndex = 2;
            this.gbComida.TabStop = false;
            this.gbComida.Text = "Comida";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(52, 100);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(66, 20);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // metroTxtBoxCantidad
            // 
            this.metroTxtBoxCantidad.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxCantidad.Location = new System.Drawing.Point(144, 87);
            this.metroTxtBoxCantidad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroTxtBoxCantidad.Name = "metroTxtBoxCantidad";
            this.metroTxtBoxCantidad.Size = new System.Drawing.Size(146, 28);
            this.metroTxtBoxCantidad.TabIndex = 3;
            this.metroTxtBoxCantidad.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxCantidad_KeyPress);
            // 
            // dgvComida
            // 
            this.dgvComida.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvComida.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvComida.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvComida.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Brown;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvComida.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvComida.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComida.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.comidaa,
            this.precio,
            this.cantidad,
            this.precioTotal});
            this.dgvComida.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.MenuText;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvComida.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvComida.EnableHeadersVisualStyles = false;
            this.dgvComida.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvComida.Location = new System.Drawing.Point(331, 48);
            this.dgvComida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvComida.Name = "dgvComida";
            this.dgvComida.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvComida.RowHeadersVisible = false;
            this.dgvComida.RowHeadersWidth = 62;
            this.dgvComida.Size = new System.Drawing.Size(1078, 158);
            this.dgvComida.TabIndex = 3;
            // 
            // comidaa
            // 
            this.comidaa.HeaderText = "Comida";
            this.comidaa.MinimumWidth = 8;
            this.comidaa.Name = "comidaa";
            // 
            // precio
            // 
            this.precio.HeaderText = "Precio";
            this.precio.MinimumWidth = 8;
            this.precio.Name = "precio";
            // 
            // cantidad
            // 
            this.cantidad.HeaderText = "Cantidad";
            this.cantidad.MinimumWidth = 8;
            this.cantidad.Name = "cantidad";
            // 
            // precioTotal
            // 
            this.precioTotal.HeaderText = "Precio Total";
            this.precioTotal.MinimumWidth = 8;
            this.precioTotal.Name = "precioTotal";
            // 
            // gbBebidas
            // 
            this.gbBebidas.AutoSize = true;
            this.gbBebidas.Controls.Add(this.metroLblCantidadBebida);
            this.gbBebidas.Controls.Add(this.metroTxtBoxCantidadBebida);
            this.gbBebidas.Controls.Add(this.dgvBebida);
            this.gbBebidas.Controls.Add(this.metroCBBebida);
            this.gbBebidas.Controls.Add(this.btnAgregarBebida);
            this.gbBebidas.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbBebidas.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbBebidas.Location = new System.Drawing.Point(60, 314);
            this.gbBebidas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbBebidas.Name = "gbBebidas";
            this.gbBebidas.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbBebidas.Size = new System.Drawing.Size(1421, 223);
            this.gbBebidas.TabIndex = 5;
            this.gbBebidas.TabStop = false;
            this.gbBebidas.Text = "Bebidas";
            // 
            // metroLblCantidadBebida
            // 
            this.metroLblCantidadBebida.AutoSize = true;
            this.metroLblCantidadBebida.Location = new System.Drawing.Point(52, 98);
            this.metroLblCantidadBebida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLblCantidadBebida.Name = "metroLblCantidadBebida";
            this.metroLblCantidadBebida.Size = new System.Drawing.Size(66, 20);
            this.metroLblCantidadBebida.TabIndex = 4;
            this.metroLblCantidadBebida.Text = "Cantidad:";
            // 
            // metroTxtBoxCantidadBebida
            // 
            this.metroTxtBoxCantidadBebida.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxCantidadBebida.Location = new System.Drawing.Point(144, 85);
            this.metroTxtBoxCantidadBebida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroTxtBoxCantidadBebida.Name = "metroTxtBoxCantidadBebida";
            this.metroTxtBoxCantidadBebida.Size = new System.Drawing.Size(146, 28);
            this.metroTxtBoxCantidadBebida.TabIndex = 3;
            this.metroTxtBoxCantidadBebida.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxCantidadBebida.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxCantidadBebida_KeyPress);
            // 
            // dgvBebida
            // 
            this.dgvBebida.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBebida.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvBebida.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvBebida.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Brown;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBebida.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBebida.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBebida.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bebida,
            this.precioBebida,
            this.cantidadBebida,
            this.precioTotalBebida});
            this.dgvBebida.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.MenuText;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBebida.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBebida.EnableHeadersVisualStyles = false;
            this.dgvBebida.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvBebida.Location = new System.Drawing.Point(323, 38);
            this.dgvBebida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvBebida.Name = "dgvBebida";
            this.dgvBebida.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBebida.RowHeadersVisible = false;
            this.dgvBebida.RowHeadersWidth = 62;
            this.dgvBebida.Size = new System.Drawing.Size(1086, 146);
            this.dgvBebida.TabIndex = 3;
            // 
            // bebida
            // 
            this.bebida.HeaderText = "Bebida";
            this.bebida.MinimumWidth = 8;
            this.bebida.Name = "bebida";
            // 
            // precioBebida
            // 
            this.precioBebida.HeaderText = "Precio";
            this.precioBebida.MinimumWidth = 8;
            this.precioBebida.Name = "precioBebida";
            // 
            // cantidadBebida
            // 
            this.cantidadBebida.HeaderText = "Cantidad";
            this.cantidadBebida.MinimumWidth = 8;
            this.cantidadBebida.Name = "cantidadBebida";
            // 
            // precioTotalBebida
            // 
            this.precioTotalBebida.HeaderText = "Precio Total";
            this.precioTotalBebida.MinimumWidth = 8;
            this.precioTotalBebida.Name = "precioTotalBebida";
            // 
            // metroCBBebida
            // 
            this.metroCBBebida.FormattingEnabled = true;
            this.metroCBBebida.ItemHeight = 24;
            this.metroCBBebida.Items.AddRange(new object[] {
            "Cócteles (mojitos, margaritas, sangría)",
            "Jugos naturales (naranja, piña, fresa)",
            "Agua con o sin gas",
            "Cerveza",
            "Vinos (tinto y blanco)"});
            this.metroCBBebida.Location = new System.Drawing.Point(52, 47);
            this.metroCBBebida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroCBBebida.Name = "metroCBBebida";
            this.metroCBBebida.Size = new System.Drawing.Size(239, 30);
            this.metroCBBebida.TabIndex = 1;
            this.metroCBBebida.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // btnAgregarBebida
            // 
            this.btnAgregarBebida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregarBebida.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAgregarBebida.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregarBebida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarBebida.Location = new System.Drawing.Point(92, 121);
            this.btnAgregarBebida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAgregarBebida.Name = "btnAgregarBebida";
            this.btnAgregarBebida.Size = new System.Drawing.Size(176, 42);
            this.btnAgregarBebida.TabIndex = 0;
            this.btnAgregarBebida.Text = "Agregar";
            this.btnAgregarBebida.UseVisualStyleBackColor = false;
            this.btnAgregarBebida.Click += new System.EventHandler(this.btnAgregarBebida_Click);
            // 
            // gbPostres
            // 
            this.gbPostres.AutoSize = true;
            this.gbPostres.Controls.Add(this.metroLblCantidadPostres);
            this.gbPostres.Controls.Add(this.metroTxtBoxCantidadPostres);
            this.gbPostres.Controls.Add(this.dgvPostres);
            this.gbPostres.Controls.Add(this.metroCBPostres);
            this.gbPostres.Controls.Add(this.btnAgregarPostres);
            this.gbPostres.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPostres.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbPostres.Location = new System.Drawing.Point(58, 542);
            this.gbPostres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbPostres.Name = "gbPostres";
            this.gbPostres.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbPostres.Size = new System.Drawing.Size(1423, 217);
            this.gbPostres.TabIndex = 6;
            this.gbPostres.TabStop = false;
            this.gbPostres.Text = "Postres";
            // 
            // metroLblCantidadPostres
            // 
            this.metroLblCantidadPostres.AutoSize = true;
            this.metroLblCantidadPostres.Location = new System.Drawing.Point(54, 86);
            this.metroLblCantidadPostres.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLblCantidadPostres.Name = "metroLblCantidadPostres";
            this.metroLblCantidadPostres.Size = new System.Drawing.Size(66, 20);
            this.metroLblCantidadPostres.TabIndex = 4;
            this.metroLblCantidadPostres.Text = "Cantidad:";
            // 
            // metroTxtBoxCantidadPostres
            // 
            this.metroTxtBoxCantidadPostres.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxCantidadPostres.Location = new System.Drawing.Point(147, 74);
            this.metroTxtBoxCantidadPostres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroTxtBoxCantidadPostres.Name = "metroTxtBoxCantidadPostres";
            this.metroTxtBoxCantidadPostres.Size = new System.Drawing.Size(146, 28);
            this.metroTxtBoxCantidadPostres.TabIndex = 3;
            this.metroTxtBoxCantidadPostres.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxCantidadPostres.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxCantidadPostres_KeyPress);
            // 
            // dgvPostres
            // 
            this.dgvPostres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPostres.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvPostres.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvPostres.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Brown;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPostres.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvPostres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPostres.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.postre,
            this.precioPostre,
            this.cantidadPostre,
            this.precioTotalPostre});
            this.dgvPostres.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.MenuText;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPostres.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvPostres.EnableHeadersVisualStyles = false;
            this.dgvPostres.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvPostres.Location = new System.Drawing.Point(323, 38);
            this.dgvPostres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvPostres.Name = "dgvPostres";
            this.dgvPostres.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPostres.RowHeadersVisible = false;
            this.dgvPostres.RowHeadersWidth = 62;
            this.dgvPostres.Size = new System.Drawing.Size(1088, 140);
            this.dgvPostres.TabIndex = 3;
            // 
            // postre
            // 
            this.postre.HeaderText = "Postre";
            this.postre.MinimumWidth = 8;
            this.postre.Name = "postre";
            // 
            // precioPostre
            // 
            this.precioPostre.HeaderText = "Precio";
            this.precioPostre.MinimumWidth = 8;
            this.precioPostre.Name = "precioPostre";
            // 
            // cantidadPostre
            // 
            this.cantidadPostre.HeaderText = "Cantidad";
            this.cantidadPostre.MinimumWidth = 8;
            this.cantidadPostre.Name = "cantidadPostre";
            // 
            // precioTotalPostre
            // 
            this.precioTotalPostre.HeaderText = "Precio Total";
            this.precioTotalPostre.MinimumWidth = 8;
            this.precioTotalPostre.Name = "precioTotalPostre";
            // 
            // metroCBPostres
            // 
            this.metroCBPostres.FormattingEnabled = true;
            this.metroCBPostres.ItemHeight = 24;
            this.metroCBPostres.Items.AddRange(new object[] {
            "Pasteles individuales (de chocolate, vainilla, frutas)",
            "Galletas (de avena, chocolate o almendras)",
            "Frutas frescas (sandía, melón, fresas, piña)",
            "Tarta de limón o chocolate",
            "Helados",
            "Cheesecake con frutas o mermelada"});
            this.metroCBPostres.Location = new System.Drawing.Point(54, 38);
            this.metroCBPostres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroCBPostres.Name = "metroCBPostres";
            this.metroCBPostres.Size = new System.Drawing.Size(239, 30);
            this.metroCBPostres.TabIndex = 1;
            this.metroCBPostres.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // btnAgregarPostres
            // 
            this.btnAgregarPostres.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregarPostres.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAgregarPostres.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAgregarPostres.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPostres.Location = new System.Drawing.Point(94, 127);
            this.btnAgregarPostres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAgregarPostres.Name = "btnAgregarPostres";
            this.btnAgregarPostres.Size = new System.Drawing.Size(176, 42);
            this.btnAgregarPostres.TabIndex = 0;
            this.btnAgregarPostres.Text = "Agregar";
            this.btnAgregarPostres.UseVisualStyleBackColor = false;
            this.btnAgregarPostres.Click += new System.EventHandler(this.btnAgregarPostres_Click);
            // 
            // gbMeseros
            // 
            this.gbMeseros.AutoSize = true;
            this.gbMeseros.Controls.Add(this.metroLabel1);
            this.gbMeseros.Controls.Add(this.metroTxtBoxMeseros);
            this.gbMeseros.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold);
            this.gbMeseros.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbMeseros.Location = new System.Drawing.Point(58, 816);
            this.gbMeseros.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbMeseros.Name = "gbMeseros";
            this.gbMeseros.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbMeseros.Size = new System.Drawing.Size(344, 93);
            this.gbMeseros.TabIndex = 7;
            this.gbMeseros.TabStop = false;
            this.gbMeseros.Text = "Meseros";
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(52, 37);
            this.metroLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(66, 20);
            this.metroLabel1.TabIndex = 4;
            this.metroLabel1.Text = "Cantidad:";
            // 
            // metroTxtBoxMeseros
            // 
            this.metroTxtBoxMeseros.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxMeseros.Location = new System.Drawing.Point(167, 32);
            this.metroTxtBoxMeseros.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroTxtBoxMeseros.Name = "metroTxtBoxMeseros";
            this.metroTxtBoxMeseros.Size = new System.Drawing.Size(146, 28);
            this.metroTxtBoxMeseros.TabIndex = 3;
            this.metroTxtBoxMeseros.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxMeseros.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTextBox1_KeyPress);
            // 
            // btnGuardarCatering
            // 
            this.btnGuardarCatering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnGuardarCatering.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnGuardarCatering.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGuardarCatering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarCatering.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarCatering.Location = new System.Drawing.Point(863, 856);
            this.btnGuardarCatering.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGuardarCatering.Name = "btnGuardarCatering";
            this.btnGuardarCatering.Size = new System.Drawing.Size(246, 53);
            this.btnGuardarCatering.TabIndex = 5;
            this.btnGuardarCatering.Text = "Agregar Catering";
            this.btnGuardarCatering.UseVisualStyleBackColor = false;
            this.btnGuardarCatering.Click += new System.EventHandler(this.btnGuardarCatering_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Silver;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(537, 856);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(220, 53);
            this.button1.TabIndex = 8;
            this.button1.Text = "Regresar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Location = new System.Drawing.Point(1209, 856);
            this.button2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(260, 53);
            this.button2.TabIndex = 9;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormCatering
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1500, 960);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnGuardarCatering);
            this.Controls.Add(this.gbMeseros);
            this.Controls.Add(this.gbPostres);
            this.Controls.Add(this.gbBebidas);
            this.Controls.Add(this.gbComida);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximumSize = new System.Drawing.Size(1500, 960);
            this.MinimumSize = new System.Drawing.Size(1333, 814);
            this.Name = "FormCatering";
            this.Padding = new System.Windows.Forms.Padding(27, 74, 27, 25);
            this.Style = MetroFramework.MetroColorStyle.Green;
            this.Text = "Catering";
            this.TextAlign = System.Windows.Forms.VisualStyles.HorizontalAlign.Center;
            this.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCatering_FormClosing);
            this.gbComida.ResumeLayout(false);
            this.gbComida.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComida)).EndInit();
            this.gbBebidas.ResumeLayout(false);
            this.gbBebidas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebida)).EndInit();
            this.gbPostres.ResumeLayout(false);
            this.gbPostres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPostres)).EndInit();
            this.gbMeseros.ResumeLayout(false);
            this.gbMeseros.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAgregarComida;
        private MetroFramework.Controls.MetroComboBox metroCBComida;
        private System.Windows.Forms.GroupBox gbComida;
        private System.Windows.Forms.DataGridView dgvComida;
        private MetroFramework.Controls.MetroLabel lblCantidad;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxCantidad;
        private System.Windows.Forms.GroupBox gbBebidas;
        private MetroFramework.Controls.MetroLabel metroLblCantidadBebida;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxCantidadBebida;
        private System.Windows.Forms.DataGridView dgvBebida;
        private MetroFramework.Controls.MetroComboBox metroCBBebida;
        private System.Windows.Forms.Button btnAgregarBebida;
        private System.Windows.Forms.GroupBox gbPostres;
        private MetroFramework.Controls.MetroLabel metroLblCantidadPostres;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxCantidadPostres;
        private System.Windows.Forms.DataGridView dgvPostres;
        private MetroFramework.Controls.MetroComboBox metroCBPostres;
        private System.Windows.Forms.Button btnAgregarPostres;
        private System.Windows.Forms.GroupBox gbMeseros;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxMeseros;
        private System.Windows.Forms.Button btnGuardarCatering;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn comidaa;
        private System.Windows.Forms.DataGridViewTextBoxColumn precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn bebida;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioBebida;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidadBebida;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioTotalBebida;
        private System.Windows.Forms.DataGridViewTextBoxColumn postre;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioPostre;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidadPostre;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioTotalPostre;
    }
}