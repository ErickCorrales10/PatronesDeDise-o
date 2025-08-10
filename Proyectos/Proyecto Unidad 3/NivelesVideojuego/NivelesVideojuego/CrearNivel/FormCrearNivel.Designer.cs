namespace NivelesVideojuego
{
    partial class FormCrearNivel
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewGroup listViewGroup1 = new System.Windows.Forms.ListViewGroup("Enemigos", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("Obstáculos", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup3 = new System.Windows.Forms.ListViewGroup("Recompensas", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup4 = new System.Windows.Forms.ListViewGroup("Decoración", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup5 = new System.Windows.Forms.ListViewGroup("Poderes especiales", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup6 = new System.Windows.Forms.ListViewGroup("Terreno", System.Windows.Forms.HorizontalAlignment.Left);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCrearNivel));
            this.panelMapa = new System.Windows.Forms.Panel();
            this.listViewTool = new System.Windows.Forms.ListView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnCrearNivel = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.lblCrearNivel = new System.Windows.Forms.Label();
            this.lblSeparador = new System.Windows.Forms.Label();
            this.lblSeparador2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panelMapa
            // 
            this.panelMapa.AllowDrop = true;
            this.panelMapa.AutoScroll = true;
            this.panelMapa.BackColor = System.Drawing.Color.Black;
            this.panelMapa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMapa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelMapa.Location = new System.Drawing.Point(299, 65);
            this.panelMapa.Name = "panelMapa";
            this.panelMapa.Size = new System.Drawing.Size(1114, 625);
            this.panelMapa.TabIndex = 0;
            this.panelMapa.DragDrop += new System.Windows.Forms.DragEventHandler(this.panelMapa_DragDrop);
            this.panelMapa.DragEnter += new System.Windows.Forms.DragEventHandler(this.panelMapa_DragEnter);
            this.panelMapa.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMapa_Paint);
            // 
            // listViewTool
            // 
            this.listViewTool.BackColor = System.Drawing.SystemColors.ControlLight;
            listViewGroup1.Header = "Enemigos";
            listViewGroup1.Name = "listViewGroupEnemigos";
            listViewGroup2.Header = "Obstáculos";
            listViewGroup2.Name = "listViewGroupObstaculos";
            listViewGroup3.Header = "Recompensas";
            listViewGroup3.Name = "listViewGroupRecompensas";
            listViewGroup4.Header = "Decoración";
            listViewGroup4.Name = "listViewGroupDecoracion";
            listViewGroup5.Header = "Poderes especiales";
            listViewGroup5.Name = "listViewGroupPoderes";
            listViewGroup6.Header = "Terreno";
            listViewGroup6.Name = "listViewGroupTerreno";
            this.listViewTool.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            listViewGroup1,
            listViewGroup2,
            listViewGroup3,
            listViewGroup4,
            listViewGroup5,
            listViewGroup6});
            this.listViewTool.HideSelection = false;
            this.listViewTool.Location = new System.Drawing.Point(12, 65);
            this.listViewTool.Name = "listViewTool";
            this.listViewTool.Size = new System.Drawing.Size(258, 625);
            this.listViewTool.TabIndex = 0;
            this.listViewTool.UseCompatibleStateImageBehavior = false;
            this.listViewTool.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.listViewTool_ItemDrag);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "enemigo.png");
            this.imageList1.Images.SetKeyName(1, "piedra.png");
            this.imageList1.Images.SetKeyName(2, "monedaOro.png");
            this.imageList1.Images.SetKeyName(3, "cactus.png");
            this.imageList1.Images.SetKeyName(4, "fuerza.png");
            this.imageList1.Images.SetKeyName(5, "duende.png");
            this.imageList1.Images.SetKeyName(6, "alien.png");
            this.imageList1.Images.SetKeyName(7, "chango.png");
            this.imageList1.Images.SetKeyName(8, "espadachin.png");
            this.imageList1.Images.SetKeyName(9, "angel.png");
            this.imageList1.Images.SetKeyName(10, "melissa.jpg");
            this.imageList1.Images.SetKeyName(11, "enemigo.png");
            // 
            // btnCrearNivel
            // 
            this.btnCrearNivel.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnCrearNivel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCrearNivel.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCrearNivel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btnCrearNivel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearNivel.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearNivel.ForeColor = System.Drawing.Color.White;
            this.btnCrearNivel.Location = new System.Drawing.Point(514, 704);
            this.btnCrearNivel.Name = "btnCrearNivel";
            this.btnCrearNivel.Size = new System.Drawing.Size(119, 37);
            this.btnCrearNivel.TabIndex = 1;
            this.btnCrearNivel.Text = "Crear Nivel";
            this.btnCrearNivel.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Red;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(1102, 704);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(119, 37);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.DarkCyan;
            this.btnRegresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegresar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRegresar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegresar.ForeColor = System.Drawing.Color.White;
            this.btnRegresar.Location = new System.Drawing.Point(786, 704);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(119, 37);
            this.btnRegresar.TabIndex = 3;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // lblCrearNivel
            // 
            this.lblCrearNivel.AutoSize = true;
            this.lblCrearNivel.BackColor = System.Drawing.Color.Transparent;
            this.lblCrearNivel.Font = new System.Drawing.Font("Consolas", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrearNivel.ForeColor = System.Drawing.Color.White;
            this.lblCrearNivel.Location = new System.Drawing.Point(570, 9);
            this.lblCrearNivel.Name = "lblCrearNivel";
            this.lblCrearNivel.Size = new System.Drawing.Size(239, 43);
            this.lblCrearNivel.TabIndex = 4;
            this.lblCrearNivel.Text = "Crear Nivel";
            // 
            // lblSeparador
            // 
            this.lblSeparador.BackColor = System.Drawing.Color.White;
            this.lblSeparador.Location = new System.Drawing.Point(283, 65);
            this.lblSeparador.Name = "lblSeparador";
            this.lblSeparador.Size = new System.Drawing.Size(2, 625);
            this.lblSeparador.TabIndex = 5;
            // 
            // lblSeparador2
            // 
            this.lblSeparador2.BackColor = System.Drawing.Color.White;
            this.lblSeparador2.Location = new System.Drawing.Point(12, 52);
            this.lblSeparador2.Name = "lblSeparador2";
            this.lblSeparador2.Size = new System.Drawing.Size(1400, 2);
            this.lblSeparador2.TabIndex = 6;
            // 
            // FormCrearNivel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(1434, 792);
            this.Controls.Add(this.lblSeparador2);
            this.Controls.Add(this.lblSeparador);
            this.Controls.Add(this.lblCrearNivel);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnCrearNivel);
            this.Controls.Add(this.listViewTool);
            this.Controls.Add(this.panelMapa);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1452, 831);
            this.MinimumSize = new System.Drawing.Size(1442, 831);
            this.Name = "FormCrearNivel";
            this.Text = "Crear Nivel";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCrearNivel_FormClosing);
            this.Load += new System.EventHandler(this.FormCrearNivel_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelMapa;
        private System.Windows.Forms.ListView listViewTool;
        private System.Windows.Forms.Button btnCrearNivel;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Label lblCrearNivel;
        private System.Windows.Forms.Label lblSeparador;
        private System.Windows.Forms.Label lblSeparador2;
        private System.Windows.Forms.ImageList imageList1;
    }
}