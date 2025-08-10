namespace NivelesVideojuego
{
    partial class FormNiveles
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNiveles));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnCrearNuevoNivel = new System.Windows.Forms.Button();
            this.flowPanelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCargarNivel = new System.Windows.Forms.Button();
            this.btnConfiguraciones = new System.Windows.Forms.Button();
            this.btnInstrucciones = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.flowPanelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Century Gothic", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FloralWhite;
            this.lblTitulo.Location = new System.Drawing.Point(348, 9);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(382, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Creadores De Nivel";
            // 
            // btnCrearNuevoNivel
            // 
            this.btnCrearNuevoNivel.AutoSize = true;
            this.btnCrearNuevoNivel.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCrearNuevoNivel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCrearNuevoNivel.FlatAppearance.BorderSize = 0;
            this.btnCrearNuevoNivel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnCrearNuevoNivel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearNuevoNivel.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearNuevoNivel.ForeColor = System.Drawing.Color.Black;
            this.btnCrearNuevoNivel.Location = new System.Drawing.Point(3, 3);
            this.btnCrearNuevoNivel.Name = "btnCrearNuevoNivel";
            this.btnCrearNuevoNivel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnCrearNuevoNivel.Size = new System.Drawing.Size(365, 88);
            this.btnCrearNuevoNivel.TabIndex = 0;
            this.btnCrearNuevoNivel.Text = "Crear Nuevo Nivel";
            this.btnCrearNuevoNivel.UseVisualStyleBackColor = false;
            this.btnCrearNuevoNivel.Click += new System.EventHandler(this.btnCrearNuevoNivel_Click);
            // 
            // flowPanelMenu
            // 
            this.flowPanelMenu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowPanelMenu.AutoSize = true;
            this.flowPanelMenu.BackColor = System.Drawing.Color.Transparent;
            this.flowPanelMenu.Controls.Add(this.btnCrearNuevoNivel);
            this.flowPanelMenu.Controls.Add(this.btnCargarNivel);
            this.flowPanelMenu.Controls.Add(this.btnConfiguraciones);
            this.flowPanelMenu.Controls.Add(this.btnInstrucciones);
            this.flowPanelMenu.Controls.Add(this.btnSalir);
            this.flowPanelMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPanelMenu.Location = new System.Drawing.Point(77, 92);
            this.flowPanelMenu.Name = "flowPanelMenu";
            this.flowPanelMenu.Size = new System.Drawing.Size(373, 470);
            this.flowPanelMenu.TabIndex = 1;
            this.flowPanelMenu.WrapContents = false;
            this.flowPanelMenu.SizeChanged += new System.EventHandler(this.flowPanelMenu_SizeChanged);
            // 
            // btnCargarNivel
            // 
            this.btnCargarNivel.AutoSize = true;
            this.btnCargarNivel.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCargarNivel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCargarNivel.FlatAppearance.BorderSize = 0;
            this.btnCargarNivel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnCargarNivel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarNivel.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarNivel.ForeColor = System.Drawing.Color.Black;
            this.btnCargarNivel.Location = new System.Drawing.Point(3, 97);
            this.btnCargarNivel.Name = "btnCargarNivel";
            this.btnCargarNivel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnCargarNivel.Size = new System.Drawing.Size(365, 88);
            this.btnCargarNivel.TabIndex = 1;
            this.btnCargarNivel.Text = "Cargar Nivel Existente";
            this.btnCargarNivel.UseVisualStyleBackColor = false;
            // 
            // btnConfiguraciones
            // 
            this.btnConfiguraciones.AutoSize = true;
            this.btnConfiguraciones.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnConfiguraciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfiguraciones.FlatAppearance.BorderSize = 0;
            this.btnConfiguraciones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnConfiguraciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguraciones.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguraciones.ForeColor = System.Drawing.Color.Black;
            this.btnConfiguraciones.Location = new System.Drawing.Point(3, 191);
            this.btnConfiguraciones.Name = "btnConfiguraciones";
            this.btnConfiguraciones.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnConfiguraciones.Size = new System.Drawing.Size(365, 88);
            this.btnConfiguraciones.TabIndex = 2;
            this.btnConfiguraciones.Text = "Configuraciones";
            this.btnConfiguraciones.UseVisualStyleBackColor = false;
            this.btnConfiguraciones.Click += new System.EventHandler(this.btnConfiguraciones_Click);
            // 
            // btnInstrucciones
            // 
            this.btnInstrucciones.AutoSize = true;
            this.btnInstrucciones.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnInstrucciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInstrucciones.FlatAppearance.BorderSize = 0;
            this.btnInstrucciones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnInstrucciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInstrucciones.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInstrucciones.ForeColor = System.Drawing.Color.Black;
            this.btnInstrucciones.Location = new System.Drawing.Point(3, 285);
            this.btnInstrucciones.Name = "btnInstrucciones";
            this.btnInstrucciones.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnInstrucciones.Size = new System.Drawing.Size(365, 88);
            this.btnInstrucciones.TabIndex = 3;
            this.btnInstrucciones.Text = "Instrucciones";
            this.btnInstrucciones.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            this.btnSalir.AutoSize = true;
            this.btnSalir.BackColor = System.Drawing.Color.OrangeRed;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(3, 379);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnSalir.Size = new System.Drawing.Size(365, 88);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormNiveles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = global::NivelesVideojuego.Properties.Resources.smoke_3063151_1280;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1131, 693);
            this.Controls.Add(this.flowPanelMenu);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.Name = "FormNiveles";
            this.Text = "Niveles de Vieojuego";
            this.flowPanelMenu.ResumeLayout(false);
            this.flowPanelMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnCrearNuevoNivel;
        private System.Windows.Forms.FlowLayoutPanel flowPanelMenu;
        private System.Windows.Forms.Button btnCargarNivel;
        private System.Windows.Forms.Button btnConfiguraciones;
        private System.Windows.Forms.Button btnInstrucciones;
        private System.Windows.Forms.Button btnSalir;
    }
}

