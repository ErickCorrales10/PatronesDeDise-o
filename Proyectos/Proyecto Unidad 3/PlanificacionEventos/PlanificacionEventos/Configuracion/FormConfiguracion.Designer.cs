namespace PlanificacionEventos
{
    partial class FormConfiguracion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormConfiguracion));
            this.gbSonido = new System.Windows.Forms.GroupBox();
            this.metroTrackBar1 = new MetroFramework.Controls.MetroTrackBar();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.metroToggleEspañol = new MetroFramework.Controls.MetroToggle();
            this.gbIdioma = new System.Windows.Forms.GroupBox();
            this.metroToggleIngles = new MetroFramework.Controls.MetroToggle();
            this.lblIngles = new System.Windows.Forms.Label();
            this.lblEspañol = new System.Windows.Forms.Label();
            this.gbTema = new System.Windows.Forms.GroupBox();
            this.metroToggleTemaClaro = new MetroFramework.Controls.MetroToggle();
            this.lblTemaClaro = new System.Windows.Forms.Label();
            this.lblTemaOscuro = new System.Windows.Forms.Label();
            this.metroToggleTemaOscuro = new MetroFramework.Controls.MetroToggle();
            this.gbSonido.SuspendLayout();
            this.gbIdioma.SuspendLayout();
            this.gbTema.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbSonido
            // 
            this.gbSonido.BackColor = System.Drawing.Color.Transparent;
            this.gbSonido.Controls.Add(this.metroTrackBar1);
            this.gbSonido.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbSonido.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSonido.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbSonido.Location = new System.Drawing.Point(130, 63);
            this.gbSonido.Name = "gbSonido";
            this.gbSonido.Size = new System.Drawing.Size(375, 86);
            this.gbSonido.TabIndex = 1;
            this.gbSonido.TabStop = false;
            this.gbSonido.Text = "Sonido";
            // 
            // metroTrackBar1
            // 
            this.metroTrackBar1.BackColor = System.Drawing.Color.IndianRed;
            this.metroTrackBar1.LargeChange = 10;
            this.metroTrackBar1.Location = new System.Drawing.Point(37, 28);
            this.metroTrackBar1.MouseWheelBarPartitions = 5;
            this.metroTrackBar1.Name = "metroTrackBar1";
            this.metroTrackBar1.Size = new System.Drawing.Size(307, 45);
            this.metroTrackBar1.Style = MetroFramework.MetroColorStyle.Green;
            this.metroTrackBar1.TabIndex = 1;
            this.metroTrackBar1.Text = "metroTrackBar1";
            this.metroTrackBar1.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTrackBar1.Scroll += new System.Windows.Forms.ScrollEventHandler(this.metroTrackBar1_Scroll);
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.Silver;
            this.btnRegresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegresar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRegresar.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ControlDark;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegresar.Location = new System.Drawing.Point(110, 437);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(175, 43);
            this.btnRegresar.TabIndex = 2;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSalir.Location = new System.Drawing.Point(365, 437);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(175, 43);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // metroToggleEspañol
            // 
            this.metroToggleEspañol.AutoSize = true;
            this.metroToggleEspañol.Checked = true;
            this.metroToggleEspañol.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroToggleEspañol.FontWeight = MetroFramework.MetroLinkWeight.Bold;
            this.metroToggleEspañol.Location = new System.Drawing.Point(37, 62);
            this.metroToggleEspañol.Name = "metroToggleEspañol";
            this.metroToggleEspañol.Size = new System.Drawing.Size(80, 26);
            this.metroToggleEspañol.TabIndex = 4;
            this.metroToggleEspañol.Text = "On";
            this.metroToggleEspañol.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroToggleEspañol.UseStyleColors = true;
            this.metroToggleEspañol.UseVisualStyleBackColor = true;
            this.metroToggleEspañol.CheckedChanged += new System.EventHandler(this.metroToggleEspañol_CheckedChanged);
            // 
            // gbIdioma
            // 
            this.gbIdioma.BackColor = System.Drawing.Color.Transparent;
            this.gbIdioma.Controls.Add(this.metroToggleIngles);
            this.gbIdioma.Controls.Add(this.lblIngles);
            this.gbIdioma.Controls.Add(this.lblEspañol);
            this.gbIdioma.Controls.Add(this.metroToggleEspañol);
            this.gbIdioma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbIdioma.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIdioma.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbIdioma.Location = new System.Drawing.Point(192, 174);
            this.gbIdioma.Name = "gbIdioma";
            this.gbIdioma.Size = new System.Drawing.Size(248, 108);
            this.gbIdioma.TabIndex = 2;
            this.gbIdioma.TabStop = false;
            this.gbIdioma.Text = "Idioma";
            // 
            // metroToggleIngles
            // 
            this.metroToggleIngles.AutoSize = true;
            this.metroToggleIngles.FontWeight = MetroFramework.MetroLinkWeight.Bold;
            this.metroToggleIngles.Location = new System.Drawing.Point(152, 62);
            this.metroToggleIngles.Name = "metroToggleIngles";
            this.metroToggleIngles.Size = new System.Drawing.Size(80, 26);
            this.metroToggleIngles.TabIndex = 6;
            this.metroToggleIngles.Text = "Off";
            this.metroToggleIngles.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroToggleIngles.UseStyleColors = true;
            this.metroToggleIngles.UseVisualStyleBackColor = true;
            this.metroToggleIngles.CheckedChanged += new System.EventHandler(this.metroToggleIngles_CheckedChanged);
            // 
            // lblIngles
            // 
            this.lblIngles.AutoSize = true;
            this.lblIngles.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngles.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblIngles.Location = new System.Drawing.Point(161, 25);
            this.lblIngles.Name = "lblIngles";
            this.lblIngles.Size = new System.Drawing.Size(62, 24);
            this.lblIngles.TabIndex = 5;
            this.lblIngles.Text = "Inglés";
            // 
            // lblEspañol
            // 
            this.lblEspañol.AutoSize = true;
            this.lblEspañol.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEspañol.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblEspañol.Location = new System.Drawing.Point(36, 25);
            this.lblEspañol.Name = "lblEspañol";
            this.lblEspañol.Size = new System.Drawing.Size(81, 24);
            this.lblEspañol.TabIndex = 4;
            this.lblEspañol.Text = "Español";
            // 
            // gbTema
            // 
            this.gbTema.BackColor = System.Drawing.Color.Transparent;
            this.gbTema.Controls.Add(this.metroToggleTemaClaro);
            this.gbTema.Controls.Add(this.lblTemaClaro);
            this.gbTema.Controls.Add(this.lblTemaOscuro);
            this.gbTema.Controls.Add(this.metroToggleTemaOscuro);
            this.gbTema.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbTema.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTema.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbTema.Location = new System.Drawing.Point(192, 304);
            this.gbTema.Name = "gbTema";
            this.gbTema.Size = new System.Drawing.Size(248, 108);
            this.gbTema.TabIndex = 4;
            this.gbTema.TabStop = false;
            this.gbTema.Text = "Tema";
            // 
            // metroToggleTemaClaro
            // 
            this.metroToggleTemaClaro.AutoSize = true;
            this.metroToggleTemaClaro.FontWeight = MetroFramework.MetroLinkWeight.Bold;
            this.metroToggleTemaClaro.Location = new System.Drawing.Point(152, 62);
            this.metroToggleTemaClaro.Name = "metroToggleTemaClaro";
            this.metroToggleTemaClaro.Size = new System.Drawing.Size(80, 26);
            this.metroToggleTemaClaro.TabIndex = 6;
            this.metroToggleTemaClaro.Text = "Off";
            this.metroToggleTemaClaro.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroToggleTemaClaro.UseStyleColors = true;
            this.metroToggleTemaClaro.UseVisualStyleBackColor = true;
            this.metroToggleTemaClaro.CheckedChanged += new System.EventHandler(this.metroToggleTemaClaro_CheckedChanged);
            // 
            // lblTemaClaro
            // 
            this.lblTemaClaro.AutoSize = true;
            this.lblTemaClaro.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemaClaro.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTemaClaro.Location = new System.Drawing.Point(161, 25);
            this.lblTemaClaro.Name = "lblTemaClaro";
            this.lblTemaClaro.Size = new System.Drawing.Size(60, 24);
            this.lblTemaClaro.TabIndex = 5;
            this.lblTemaClaro.Text = "Claro";
            // 
            // lblTemaOscuro
            // 
            this.lblTemaOscuro.AutoSize = true;
            this.lblTemaOscuro.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemaOscuro.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTemaOscuro.Location = new System.Drawing.Point(36, 25);
            this.lblTemaOscuro.Name = "lblTemaOscuro";
            this.lblTemaOscuro.Size = new System.Drawing.Size(74, 24);
            this.lblTemaOscuro.TabIndex = 4;
            this.lblTemaOscuro.Text = "Oscuro";
            // 
            // metroToggleTemaOscuro
            // 
            this.metroToggleTemaOscuro.AutoSize = true;
            this.metroToggleTemaOscuro.Checked = true;
            this.metroToggleTemaOscuro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroToggleTemaOscuro.FontWeight = MetroFramework.MetroLinkWeight.Bold;
            this.metroToggleTemaOscuro.Location = new System.Drawing.Point(37, 62);
            this.metroToggleTemaOscuro.Name = "metroToggleTemaOscuro";
            this.metroToggleTemaOscuro.Size = new System.Drawing.Size(80, 26);
            this.metroToggleTemaOscuro.TabIndex = 4;
            this.metroToggleTemaOscuro.Text = "On";
            this.metroToggleTemaOscuro.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroToggleTemaOscuro.UseStyleColors = true;
            this.metroToggleTemaOscuro.UseVisualStyleBackColor = true;
            this.metroToggleTemaOscuro.CheckedChanged += new System.EventHandler(this.metroToggleTemaOscuro_CheckedChanged);
            // 
            // FormConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = MetroFramework.Drawing.MetroBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(640, 554);
            this.Controls.Add(this.gbTema);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.gbSonido);
            this.Controls.Add(this.gbIdioma);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(500, 500);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(640, 554);
            this.MinimumSize = new System.Drawing.Size(640, 554);
            this.Name = "FormConfiguracion";
            this.Resizable = false;
            this.Text = "Configuración";
            this.TextAlign = System.Windows.Forms.VisualStyles.HorizontalAlign.Center;
            this.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormConfiguracion_FormClosing);
            this.gbSonido.ResumeLayout(false);
            this.gbIdioma.ResumeLayout(false);
            this.gbIdioma.PerformLayout();
            this.gbTema.ResumeLayout(false);
            this.gbTema.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSonido;
        private MetroFramework.Controls.MetroTrackBar metroTrackBar1;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnSalir;
        private MetroFramework.Controls.MetroToggle metroToggleEspañol;
        private System.Windows.Forms.GroupBox gbIdioma;
        private System.Windows.Forms.Label lblEspañol;
        private System.Windows.Forms.Label lblIngles;
        private MetroFramework.Controls.MetroToggle metroToggleIngles;
        private System.Windows.Forms.GroupBox gbTema;
        private MetroFramework.Controls.MetroToggle metroToggleTemaClaro;
        private System.Windows.Forms.Label lblTemaClaro;
        private System.Windows.Forms.Label lblTemaOscuro;
        private MetroFramework.Controls.MetroToggle metroToggleTemaOscuro;
    }
}