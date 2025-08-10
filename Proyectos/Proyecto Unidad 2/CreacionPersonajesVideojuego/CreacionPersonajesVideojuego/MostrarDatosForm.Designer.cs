namespace CreacionPersonajesVideojuego
{
    partial class MostrarDatosForm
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
            this.btnSalirDatos = new System.Windows.Forms.Button();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.raza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.edad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tamanio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre_arma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.danio_arma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.habilidad_arma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion_arma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre_armadura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.durabilidad_armadura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.defensa_armadura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nivel_armadura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion_armadura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre_habilidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.poder_habilidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion_habilidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbTipoRaza = new System.Windows.Forms.ComboBox();
            this.lblTipoRaza = new System.Windows.Forms.Label();
            this.dgvTipoRaza = new System.Windows.Forms.DataGridView();
            this.tipoRaza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombrePersonaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTipoRaza = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoRaza)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSalirDatos
            // 
            this.btnSalirDatos.BackColor = System.Drawing.Color.Firebrick;
            this.btnSalirDatos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalirDatos.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSalirDatos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnSalirDatos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalirDatos.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalirDatos.ForeColor = System.Drawing.Color.White;
            this.btnSalirDatos.Location = new System.Drawing.Point(294, 637);
            this.btnSalirDatos.Name = "btnSalirDatos";
            this.btnSalirDatos.Size = new System.Drawing.Size(221, 71);
            this.btnSalirDatos.TabIndex = 4;
            this.btnSalirDatos.Text = "Salir";
            this.btnSalirDatos.UseVisualStyleBackColor = false;
            this.btnSalirDatos.Click += new System.EventHandler(this.btnSalirDatos_Click);
            // 
            // dgvDatos
            // 
            this.dgvDatos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvDatos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvDatos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nombre,
            this.raza,
            this.edad,
            this.tamanio,
            this.nombre_arma,
            this.danio_arma,
            this.habilidad_arma,
            this.descripcion_arma,
            this.nombre_armadura,
            this.durabilidad_armadura,
            this.defensa_armadura,
            this.nivel_armadura,
            this.descripcion_armadura,
            this.nombre_habilidad,
            this.poder_habilidad,
            this.descripcion_habilidad});
            this.dgvDatos.Location = new System.Drawing.Point(12, 12);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.Size = new System.Drawing.Size(754, 347);
            this.dgvDatos.TabIndex = 5;
            // 
            // nombre
            // 
            this.nombre.HeaderText = "Nombre";
            this.nombre.Name = "nombre";
            // 
            // raza
            // 
            this.raza.HeaderText = "Raza";
            this.raza.Name = "raza";
            // 
            // edad
            // 
            this.edad.HeaderText = "Edad";
            this.edad.Name = "edad";
            // 
            // tamanio
            // 
            this.tamanio.HeaderText = "Tamaño";
            this.tamanio.Name = "tamanio";
            // 
            // nombre_arma
            // 
            this.nombre_arma.HeaderText = "Nombre Arma";
            this.nombre_arma.Name = "nombre_arma";
            // 
            // danio_arma
            // 
            this.danio_arma.HeaderText = "Daño del arma";
            this.danio_arma.Name = "danio_arma";
            // 
            // habilidad_arma
            // 
            this.habilidad_arma.HeaderText = "Habilidad del arma";
            this.habilidad_arma.Name = "habilidad_arma";
            // 
            // descripcion_arma
            // 
            this.descripcion_arma.HeaderText = "Descripcion del Arma";
            this.descripcion_arma.Name = "descripcion_arma";
            // 
            // nombre_armadura
            // 
            this.nombre_armadura.HeaderText = "Tipo de Armadura";
            this.nombre_armadura.Name = "nombre_armadura";
            // 
            // durabilidad_armadura
            // 
            this.durabilidad_armadura.HeaderText = "Durabilidad de la Armadura";
            this.durabilidad_armadura.Name = "durabilidad_armadura";
            // 
            // defensa_armadura
            // 
            this.defensa_armadura.HeaderText = "Defensa de la Armadura";
            this.defensa_armadura.Name = "defensa_armadura";
            // 
            // nivel_armadura
            // 
            this.nivel_armadura.HeaderText = "Nivel Requerido Armadura";
            this.nivel_armadura.Name = "nivel_armadura";
            // 
            // descripcion_armadura
            // 
            this.descripcion_armadura.HeaderText = "Descripcion Armadura";
            this.descripcion_armadura.Name = "descripcion_armadura";
            // 
            // nombre_habilidad
            // 
            this.nombre_habilidad.HeaderText = "Nombre de la Habilidad";
            this.nombre_habilidad.Name = "nombre_habilidad";
            // 
            // poder_habilidad
            // 
            this.poder_habilidad.HeaderText = "Poder de la Habilidad";
            this.poder_habilidad.Name = "poder_habilidad";
            // 
            // descripcion_habilidad
            // 
            this.descripcion_habilidad.HeaderText = "Descripción de la Habilidad";
            this.descripcion_habilidad.Name = "descripcion_habilidad";
            // 
            // cmbTipoRaza
            // 
            this.cmbTipoRaza.FormattingEnabled = true;
            this.cmbTipoRaza.Items.AddRange(new object[] {
            "Humano",
            "Elfo",
            "Demonio",
            "Angel",
            "Cyborg",
            "Mutante",
            "Alienígena",
            "Vampiro",
            "Tritón"});
            this.cmbTipoRaza.Location = new System.Drawing.Point(383, 388);
            this.cmbTipoRaza.Name = "cmbTipoRaza";
            this.cmbTipoRaza.Size = new System.Drawing.Size(150, 21);
            this.cmbTipoRaza.TabIndex = 6;
            // 
            // lblTipoRaza
            // 
            this.lblTipoRaza.AutoSize = true;
            this.lblTipoRaza.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoRaza.Location = new System.Drawing.Point(12, 383);
            this.lblTipoRaza.Name = "lblTipoRaza";
            this.lblTipoRaza.Size = new System.Drawing.Size(348, 24);
            this.lblTipoRaza.TabIndex = 7;
            this.lblTipoRaza.Text = "Mostrar Personajes Por Tipo De Raza";
            // 
            // dgvTipoRaza
            // 
            this.dgvTipoRaza.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTipoRaza.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvTipoRaza.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvTipoRaza.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTipoRaza.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tipoRaza,
            this.nombrePersonaje});
            this.dgvTipoRaza.Location = new System.Drawing.Point(237, 431);
            this.dgvTipoRaza.Name = "dgvTipoRaza";
            this.dgvTipoRaza.RowHeadersVisible = false;
            this.dgvTipoRaza.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvTipoRaza.Size = new System.Drawing.Size(344, 172);
            this.dgvTipoRaza.TabIndex = 8;
            this.dgvTipoRaza.Visible = false;
            // 
            // tipoRaza
            // 
            this.tipoRaza.HeaderText = "Tipo Raza";
            this.tipoRaza.Name = "tipoRaza";
            // 
            // nombrePersonaje
            // 
            this.nombrePersonaje.HeaderText = "Nombre Del Personaje";
            this.nombrePersonaje.Name = "nombrePersonaje";
            // 
            // btnTipoRaza
            // 
            this.btnTipoRaza.BackColor = System.Drawing.Color.DarkBlue;
            this.btnTipoRaza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTipoRaza.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnTipoRaza.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.btnTipoRaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTipoRaza.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTipoRaza.ForeColor = System.Drawing.Color.White;
            this.btnTipoRaza.Location = new System.Drawing.Point(574, 379);
            this.btnTipoRaza.Name = "btnTipoRaza";
            this.btnTipoRaza.Size = new System.Drawing.Size(179, 33);
            this.btnTipoRaza.TabIndex = 9;
            this.btnTipoRaza.Text = "Filtrar por Raza";
            this.btnTipoRaza.UseVisualStyleBackColor = false;
            this.btnTipoRaza.Click += new System.EventHandler(this.btnTipoRaza_Click);
            // 
            // MostrarDatosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 720);
            this.Controls.Add(this.btnTipoRaza);
            this.Controls.Add(this.dgvTipoRaza);
            this.Controls.Add(this.lblTipoRaza);
            this.Controls.Add(this.cmbTipoRaza);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.btnSalirDatos);
            this.Name = "MostrarDatosForm";
            this.Text = "Mostrar Datos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MostrarDatosForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoRaza)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSalirDatos;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn raza;
        private System.Windows.Forms.DataGridViewTextBoxColumn edad;
        private System.Windows.Forms.DataGridViewTextBoxColumn tamanio;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre_arma;
        private System.Windows.Forms.DataGridViewTextBoxColumn danio_arma;
        private System.Windows.Forms.DataGridViewTextBoxColumn habilidad_arma;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion_arma;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre_armadura;
        private System.Windows.Forms.DataGridViewTextBoxColumn durabilidad_armadura;
        private System.Windows.Forms.DataGridViewTextBoxColumn defensa_armadura;
        private System.Windows.Forms.DataGridViewTextBoxColumn nivel_armadura;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion_armadura;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre_habilidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn poder_habilidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion_habilidad;
        private System.Windows.Forms.ComboBox cmbTipoRaza;
        private System.Windows.Forms.Label lblTipoRaza;
        private System.Windows.Forms.DataGridView dgvTipoRaza;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipoRaza;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombrePersonaje;
        private System.Windows.Forms.Button btnTipoRaza;
    }
}