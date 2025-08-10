namespace NivelesVideojuego
{
    partial class FormConfiguraciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormConfiguraciones));
            this.gbSonido = new System.Windows.Forms.GroupBox();
            this.tbSonido = new System.Windows.Forms.TrackBar();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.gbSonido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSonido)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbSonido
            // 
            this.gbSonido.BackColor = System.Drawing.Color.Transparent;
            this.gbSonido.Controls.Add(this.tbSonido);
            this.gbSonido.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbSonido.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.gbSonido.Location = new System.Drawing.Point(120, 26);
            this.gbSonido.Margin = new System.Windows.Forms.Padding(6);
            this.gbSonido.Name = "gbSonido";
            this.gbSonido.Padding = new System.Windows.Forms.Padding(6);
            this.gbSonido.Size = new System.Drawing.Size(375, 137);
            this.gbSonido.TabIndex = 1;
            this.gbSonido.TabStop = false;
            this.gbSonido.Text = "Sonido";
            // 
            // tbSonido
            // 
            this.tbSonido.Location = new System.Drawing.Point(35, 51);
            this.tbSonido.Maximum = 100;
            this.tbSonido.Name = "tbSonido";
            this.tbSonido.Size = new System.Drawing.Size(307, 45);
            this.tbSonido.TabIndex = 2;
            this.tbSonido.TickFrequency = 10;
            this.tbSonido.Value = 50;
            this.tbSonido.Scroll += new System.EventHandler(this.tbSonido_Scroll);
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRegresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegresar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Location = new System.Drawing.Point(110, 437);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(175, 43);
            this.btnRegresar.TabIndex = 2;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.richTextBox1);
            this.groupBox1.Cursor = System.Windows.Forms.Cursors.No;
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(110, 196);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(6);
            this.groupBox1.Size = new System.Drawing.Size(400, 206);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Atajos";
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.richTextBox1.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(25, 41);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(366, 143);
            this.richTextBox1.TabIndex = 4;
            this.richTextBox1.Text = "Guardar Nivel (Ctrl+S)\nCargar Nivel (Ctrl+O)\nConfiguración (Ctrl+A)\nInstrucciones" +
    " (Ctrl+I)\nSalir (Ctrl+W)";
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Tomato;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Location = new System.Drawing.Point(355, 437);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(175, 43);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormConfiguraciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::NivelesVideojuego.Properties.Resources.fondoConfiguracion;
            this.ClientSize = new System.Drawing.Size(624, 515);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.gbSonido);
            this.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormConfiguraciones";
            this.Text = "Configuraciones";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormConfiguraciones_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormConfiguraciones_FormClosed);
            this.gbSonido.ResumeLayout(false);
            this.gbSonido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSonido)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSonido;
        private System.Windows.Forms.TrackBar tbSonido;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnSalir;
    }
}