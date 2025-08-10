namespace CreacionPersonajesVideojuego
{
    partial class SeleccionarPersonaje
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
            this.label1 = new System.Windows.Forms.Label();
            this.rbtnFuturista = new System.Windows.Forms.RadioButton();
            this.rbtnModerno = new System.Windows.Forms.RadioButton();
            this.rbtnMedieval = new System.Windows.Forms.RadioButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picBoxMedieval = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxMedieval)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(210, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(387, 32);
            this.label1.TabIndex = 4;
            this.label1.Text = "Selecciona el personaje a crear";
            // 
            // rbtnFuturista
            // 
            this.rbtnFuturista.AutoSize = true;
            this.rbtnFuturista.ForeColor = System.Drawing.Color.Black;
            this.rbtnFuturista.Location = new System.Drawing.Point(613, 363);
            this.rbtnFuturista.Name = "rbtnFuturista";
            this.rbtnFuturista.Size = new System.Drawing.Size(115, 17);
            this.rbtnFuturista.TabIndex = 8;
            this.rbtnFuturista.TabStop = true;
            this.rbtnFuturista.Text = "Personaje Futurista";
            this.rbtnFuturista.UseVisualStyleBackColor = true;
            // 
            // rbtnModerno
            // 
            this.rbtnModerno.AutoSize = true;
            this.rbtnModerno.ForeColor = System.Drawing.Color.Black;
            this.rbtnModerno.Location = new System.Drawing.Point(362, 363);
            this.rbtnModerno.Name = "rbtnModerno";
            this.rbtnModerno.Size = new System.Drawing.Size(117, 17);
            this.rbtnModerno.TabIndex = 7;
            this.rbtnModerno.TabStop = true;
            this.rbtnModerno.Text = "Personaje Moderno";
            this.rbtnModerno.UseVisualStyleBackColor = true;
            // 
            // rbtnMedieval
            // 
            this.rbtnMedieval.AutoSize = true;
            this.rbtnMedieval.ForeColor = System.Drawing.Color.Black;
            this.rbtnMedieval.Location = new System.Drawing.Point(125, 363);
            this.rbtnMedieval.Name = "rbtnMedieval";
            this.rbtnMedieval.Size = new System.Drawing.Size(118, 17);
            this.rbtnMedieval.TabIndex = 6;
            this.rbtnMedieval.TabStop = true;
            this.rbtnMedieval.Text = "Personaje Medieval";
            this.rbtnMedieval.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::CreacionPersonajesVideojuego.Properties.Resources.futurista_processed;
            this.pictureBox2.Location = new System.Drawing.Point(610, 114);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(118, 231);
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::CreacionPersonajesVideojuego.Properties.Resources.Moderno_processed;
            this.pictureBox1.Location = new System.Drawing.Point(362, 114);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(118, 231);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // picBoxMedieval
            // 
            this.picBoxMedieval.Image = global::CreacionPersonajesVideojuego.Properties.Resources.Medieval1_processed__1_;
            this.picBoxMedieval.Location = new System.Drawing.Point(125, 114);
            this.picBoxMedieval.Name = "picBoxMedieval";
            this.picBoxMedieval.Size = new System.Drawing.Size(118, 231);
            this.picBoxMedieval.TabIndex = 5;
            this.picBoxMedieval.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkBlue;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(353, 406);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(145, 32);
            this.button1.TabIndex = 11;
            this.button1.Text = "Confirmar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SeleccionarPersonaje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.rbtnFuturista);
            this.Controls.Add(this.rbtnModerno);
            this.Controls.Add(this.rbtnMedieval);
            this.Controls.Add(this.picBoxMedieval);
            this.Controls.Add(this.label1);
            this.Name = "SeleccionarPersonaje";
            this.Text = "Seleccionar Personaje";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SeleccionarPersonaje_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxMedieval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picBoxMedieval;
        private System.Windows.Forms.RadioButton rbtnFuturista;
        private System.Windows.Forms.RadioButton rbtnModerno;
        private System.Windows.Forms.RadioButton rbtnMedieval;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button1;
    }
}