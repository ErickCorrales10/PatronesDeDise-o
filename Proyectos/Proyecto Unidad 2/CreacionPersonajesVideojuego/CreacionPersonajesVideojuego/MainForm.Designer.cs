namespace CreacionPersonajesVideojuego
{
    partial class MainForm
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
            this.lblMenuPrincipal = new System.Windows.Forms.Label();
            this.btnCrearPersonaje = new System.Windows.Forms.Button();
            this.btnVerPersonajesCreados = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMenuPrincipal
            // 
            this.lblMenuPrincipal.AutoSize = true;
            this.lblMenuPrincipal.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuPrincipal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblMenuPrincipal.Location = new System.Drawing.Point(231, 24);
            this.lblMenuPrincipal.Name = "lblMenuPrincipal";
            this.lblMenuPrincipal.Size = new System.Drawing.Size(342, 55);
            this.lblMenuPrincipal.TabIndex = 0;
            this.lblMenuPrincipal.Text = "Menú Principal";
            // 
            // btnCrearPersonaje
            // 
            this.btnCrearPersonaje.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCrearPersonaje.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCrearPersonaje.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCrearPersonaje.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.btnCrearPersonaje.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearPersonaje.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearPersonaje.ForeColor = System.Drawing.Color.White;
            this.btnCrearPersonaje.Location = new System.Drawing.Point(293, 111);
            this.btnCrearPersonaje.Name = "btnCrearPersonaje";
            this.btnCrearPersonaje.Size = new System.Drawing.Size(221, 71);
            this.btnCrearPersonaje.TabIndex = 1;
            this.btnCrearPersonaje.Text = "Crear Personaje";
            this.btnCrearPersonaje.UseVisualStyleBackColor = false;
            this.btnCrearPersonaje.Click += new System.EventHandler(this.btnCrearPersonaje_Click);
            // 
            // btnVerPersonajesCreados
            // 
            this.btnVerPersonajesCreados.BackColor = System.Drawing.Color.DarkBlue;
            this.btnVerPersonajesCreados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerPersonajesCreados.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnVerPersonajesCreados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.btnVerPersonajesCreados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerPersonajesCreados.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerPersonajesCreados.ForeColor = System.Drawing.Color.White;
            this.btnVerPersonajesCreados.Location = new System.Drawing.Point(293, 214);
            this.btnVerPersonajesCreados.Name = "btnVerPersonajesCreados";
            this.btnVerPersonajesCreados.Size = new System.Drawing.Size(221, 71);
            this.btnVerPersonajesCreados.TabIndex = 2;
            this.btnVerPersonajesCreados.Text = "Ver Personajes Creados";
            this.btnVerPersonajesCreados.UseVisualStyleBackColor = false;
            this.btnVerPersonajesCreados.Click += new System.EventHandler(this.btnVerPersonajesCreados_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Firebrick;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(293, 317);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(221, 71);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnVerPersonajesCreados);
            this.Controls.Add(this.btnCrearPersonaje);
            this.Controls.Add(this.lblMenuPrincipal);
            this.Name = "MainForm";
            this.Text = "Main";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMenuPrincipal;
        private System.Windows.Forms.Button btnCrearPersonaje;
        private System.Windows.Forms.Button btnVerPersonajesCreados;
        private System.Windows.Forms.Button btnSalir;
    }
}

