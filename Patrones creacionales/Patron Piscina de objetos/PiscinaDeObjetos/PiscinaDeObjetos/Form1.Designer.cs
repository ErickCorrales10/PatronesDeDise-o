namespace PiscinaDeObjetos
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.lblPuntuacion = new System.Windows.Forms.Label();
            this.panelJuego = new System.Windows.Forms.Panel();
            this.playerBox = new System.Windows.Forms.PictureBox();
            this.panelJuego.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.playerBox)).BeginInit();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // lblPuntuacion
            // 
            this.lblPuntuacion.AutoSize = true;
            this.lblPuntuacion.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPuntuacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPuntuacion.Location = new System.Drawing.Point(463, 9);
            this.lblPuntuacion.Name = "lblPuntuacion";
            this.lblPuntuacion.Size = new System.Drawing.Size(144, 25);
            this.lblPuntuacion.TabIndex = 1;
            this.lblPuntuacion.Text = "Puntuacion: ";
            // 
            // panelJuego
            // 
            this.panelJuego.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panelJuego.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelJuego.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelJuego.Controls.Add(this.playerBox);
            this.panelJuego.Location = new System.Drawing.Point(12, 53);
            this.panelJuego.Name = "panelJuego";
            this.panelJuego.Size = new System.Drawing.Size(1082, 655);
            this.panelJuego.TabIndex = 0;
            // 
            // playerBox
            // 
            this.playerBox.BackColor = System.Drawing.Color.Transparent;
            this.playerBox.Image = global::PiscinaDeObjetos.Properties.Resources.fox_fotor_bg_remover_2024100313936;
            this.playerBox.Location = new System.Drawing.Point(535, 600);
            this.playerBox.Name = "playerBox";
            this.playerBox.Size = new System.Drawing.Size(50, 50);
            this.playerBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.playerBox.TabIndex = 0;
            this.playerBox.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1106, 738);
            this.Controls.Add(this.lblPuntuacion);
            this.Controls.Add(this.panelJuego);
            this.Name = "Form1";
            this.Text = "Video Juego - Piscina De Objetos";
            this.panelJuego.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.playerBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelJuego;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label lblPuntuacion;
        private System.Windows.Forms.PictureBox playerBox;
    }
}

