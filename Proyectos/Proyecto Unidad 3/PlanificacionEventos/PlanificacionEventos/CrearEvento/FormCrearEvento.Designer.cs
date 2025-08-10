namespace PlanificacionEventos
{
    partial class FormCrearEvento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCrearEvento));
            this.gbEvento = new System.Windows.Forms.GroupBox();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.metroTxtBoxNombreOrganizador = new MetroFramework.Controls.MetroTextBox();
            this.dateTimePickerHoraFin = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerHoraInicio = new System.Windows.Forms.DateTimePicker();
            this.metroCBLugarEvento = new MetroFramework.Controls.MetroComboBox();
            this.monthCalendarFechaEvento = new System.Windows.Forms.MonthCalendar();
            this.metroCBTemaEvento = new MetroFramework.Controls.MetroComboBox();
            this.metroLblOrganizadorEvento = new MetroFramework.Controls.MetroLabel();
            this.metroTxtFechaEvento = new MetroFramework.Controls.MetroTextBox();
            this.metroLblHoraFinEvento = new MetroFramework.Controls.MetroLabel();
            this.metroLblHoraInicioEvento = new MetroFramework.Controls.MetroLabel();
            this.metroLblTemEvento = new MetroFramework.Controls.MetroLabel();
            this.metroCBTipoEvento = new MetroFramework.Controls.MetroComboBox();
            this.metroTxtBoxNumeroInvitados = new MetroFramework.Controls.MetroTextBox();
            this.metroLblNumeroInvitados = new MetroFramework.Controls.MetroLabel();
            this.metroLblLugarEvento = new MetroFramework.Controls.MetroLabel();
            this.metroLblFechaEvento = new MetroFramework.Controls.MetroLabel();
            this.metroLblTipoEvento = new MetroFramework.Controls.MetroLabel();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.metroTxtBoxEmailCliente = new MetroFramework.Controls.MetroTextBox();
            this.metroTxtBoxTelCliente = new MetroFramework.Controls.MetroTextBox();
            this.metroTxtBoxDireccionCliente = new MetroFramework.Controls.MetroTextBox();
            this.metroTxtBoxNombreCliente = new MetroFramework.Controls.MetroTextBox();
            this.metroLblEmailCliente = new MetroFramework.Controls.MetroLabel();
            this.metroLblTelCliente = new MetroFramework.Controls.MetroLabel();
            this.metroLblDireccionCliente = new MetroFramework.Controls.MetroLabel();
            this.metroLblNombreCliente = new MetroFramework.Controls.MetroLabel();
            this.gbCliente = new System.Windows.Forms.GroupBox();
            this.gbCatering = new System.Windows.Forms.GroupBox();
            this.btnCatering = new System.Windows.Forms.Button();
            this.gbListaActividades = new System.Windows.Forms.GroupBox();
            this.treeViewListaActividades = new System.Windows.Forms.TreeView();
            this.btnCrearEvento = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.gbEvento.SuspendLayout();
            this.metroPanel2.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            this.gbCliente.SuspendLayout();
            this.gbCatering.SuspendLayout();
            this.gbListaActividades.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbEvento
            // 
            this.gbEvento.Controls.Add(this.metroPanel2);
            this.gbEvento.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbEvento.Location = new System.Drawing.Point(17, 78);
            this.gbEvento.Name = "gbEvento";
            this.gbEvento.Size = new System.Drawing.Size(875, 265);
            this.gbEvento.TabIndex = 1;
            this.gbEvento.TabStop = false;
            this.gbEvento.Text = "Información Evento";
            // 
            // metroPanel2
            // 
            this.metroPanel2.Controls.Add(this.metroTxtBoxNombreOrganizador);
            this.metroPanel2.Controls.Add(this.dateTimePickerHoraFin);
            this.metroPanel2.Controls.Add(this.dateTimePickerHoraInicio);
            this.metroPanel2.Controls.Add(this.metroCBLugarEvento);
            this.metroPanel2.Controls.Add(this.monthCalendarFechaEvento);
            this.metroPanel2.Controls.Add(this.metroCBTemaEvento);
            this.metroPanel2.Controls.Add(this.metroLblOrganizadorEvento);
            this.metroPanel2.Controls.Add(this.metroTxtFechaEvento);
            this.metroPanel2.Controls.Add(this.metroLblHoraFinEvento);
            this.metroPanel2.Controls.Add(this.metroLblHoraInicioEvento);
            this.metroPanel2.Controls.Add(this.metroLblTemEvento);
            this.metroPanel2.Controls.Add(this.metroCBTipoEvento);
            this.metroPanel2.Controls.Add(this.metroTxtBoxNumeroInvitados);
            this.metroPanel2.Controls.Add(this.metroLblNumeroInvitados);
            this.metroPanel2.Controls.Add(this.metroLblLugarEvento);
            this.metroPanel2.Controls.Add(this.metroLblFechaEvento);
            this.metroPanel2.Controls.Add(this.metroLblTipoEvento);
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 10;
            this.metroPanel2.Location = new System.Drawing.Point(17, 52);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(828, 194);
            this.metroPanel2.TabIndex = 0;
            this.metroPanel2.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 10;
            // 
            // metroTxtBoxNombreOrganizador
            // 
            this.metroTxtBoxNombreOrganizador.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.metroTxtBoxNombreOrganizador.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxNombreOrganizador.Location = new System.Drawing.Point(621, 159);
            this.metroTxtBoxNombreOrganizador.Name = "metroTxtBoxNombreOrganizador";
            this.metroTxtBoxNombreOrganizador.Size = new System.Drawing.Size(191, 23);
            this.metroTxtBoxNombreOrganizador.TabIndex = 19;
            this.metroTxtBoxNombreOrganizador.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxNombreOrganizador.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxNombreOrganizador_KeyPress);
            // 
            // dateTimePickerHoraFin
            // 
            this.dateTimePickerHoraFin.CalendarFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerHoraFin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerHoraFin.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerHoraFin.Location = new System.Drawing.Point(621, 111);
            this.dateTimePickerHoraFin.Name = "dateTimePickerHoraFin";
            this.dateTimePickerHoraFin.ShowUpDown = true;
            this.dateTimePickerHoraFin.Size = new System.Drawing.Size(191, 35);
            this.dateTimePickerHoraFin.TabIndex = 18;
            // 
            // dateTimePickerHoraInicio
            // 
            this.dateTimePickerHoraInicio.CalendarFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerHoraInicio.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerHoraInicio.Location = new System.Drawing.Point(621, 62);
            this.dateTimePickerHoraInicio.Name = "dateTimePickerHoraInicio";
            this.dateTimePickerHoraInicio.ShowUpDown = true;
            this.dateTimePickerHoraInicio.Size = new System.Drawing.Size(191, 35);
            this.dateTimePickerHoraInicio.TabIndex = 2;
            // 
            // metroCBLugarEvento
            // 
            this.metroCBLugarEvento.FormattingEnabled = true;
            this.metroCBLugarEvento.ItemHeight = 23;
            this.metroCBLugarEvento.Items.AddRange(new object[] {
            "Funeral",
            "Boda",
            "Cumpleaños",
            "Graduación",
            "Aniversario"});
            this.metroCBLugarEvento.Location = new System.Drawing.Point(119, 111);
            this.metroCBLugarEvento.Name = "metroCBLugarEvento";
            this.metroCBLugarEvento.Size = new System.Drawing.Size(206, 29);
            this.metroCBLugarEvento.Style = MetroFramework.MetroColorStyle.Green;
            this.metroCBLugarEvento.TabIndex = 17;
            this.metroCBLugarEvento.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroCBLugarEvento.Visible = false;
            // 
            // monthCalendarFechaEvento
            // 
            this.monthCalendarFechaEvento.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.monthCalendarFechaEvento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.monthCalendarFechaEvento.ForeColor = System.Drawing.SystemColors.Info;
            this.monthCalendarFechaEvento.Location = new System.Drawing.Point(128, 159);
            this.monthCalendarFechaEvento.Name = "monthCalendarFechaEvento";
            this.monthCalendarFechaEvento.TabIndex = 15;
            this.monthCalendarFechaEvento.Visible = false;
            this.monthCalendarFechaEvento.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendarFechaEvento_DateSelected);
            // 
            // metroCBTemaEvento
            // 
            this.metroCBTemaEvento.FormattingEnabled = true;
            this.metroCBTemaEvento.ItemHeight = 23;
            this.metroCBTemaEvento.Location = new System.Drawing.Point(606, 13);
            this.metroCBTemaEvento.Name = "metroCBTemaEvento";
            this.metroCBTemaEvento.Size = new System.Drawing.Size(206, 29);
            this.metroCBTemaEvento.Style = MetroFramework.MetroColorStyle.Green;
            this.metroCBTemaEvento.TabIndex = 10;
            this.metroCBTemaEvento.Visible = false;
            // 
            // metroLblOrganizadorEvento
            // 
            this.metroLblOrganizadorEvento.AutoSize = true;
            this.metroLblOrganizadorEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblOrganizadorEvento.Location = new System.Drawing.Point(447, 163);
            this.metroLblOrganizadorEvento.Name = "metroLblOrganizadorEvento";
            this.metroLblOrganizadorEvento.Size = new System.Drawing.Size(155, 19);
            this.metroLblOrganizadorEvento.TabIndex = 14;
            this.metroLblOrganizadorEvento.Text = "Organizador Del Evento";
            this.metroLblOrganizadorEvento.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroTxtFechaEvento
            // 
            this.metroTxtFechaEvento.Location = new System.Drawing.Point(128, 159);
            this.metroTxtFechaEvento.Name = "metroTxtFechaEvento";
            this.metroTxtFechaEvento.Size = new System.Drawing.Size(206, 23);
            this.metroTxtFechaEvento.TabIndex = 16;
            this.metroTxtFechaEvento.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtFechaEvento.Click += new System.EventHandler(this.metroTxtFechaEvento_Click);
            // 
            // metroLblHoraFinEvento
            // 
            this.metroLblHoraFinEvento.AutoSize = true;
            this.metroLblHoraFinEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblHoraFinEvento.Location = new System.Drawing.Point(481, 111);
            this.metroLblHoraFinEvento.Name = "metroLblHoraFinEvento";
            this.metroLblHoraFinEvento.Size = new System.Drawing.Size(119, 19);
            this.metroLblHoraFinEvento.TabIndex = 13;
            this.metroLblHoraFinEvento.Text = "Hora Terminación:";
            // 
            // metroLblHoraInicioEvento
            // 
            this.metroLblHoraInicioEvento.AutoSize = true;
            this.metroLblHoraInicioEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblHoraInicioEvento.Location = new System.Drawing.Point(522, 65);
            this.metroLblHoraInicioEvento.Name = "metroLblHoraInicioEvento";
            this.metroLblHoraInicioEvento.Size = new System.Drawing.Size(78, 19);
            this.metroLblHoraInicioEvento.TabIndex = 12;
            this.metroLblHoraInicioEvento.Text = "Hora Inicio:";
            this.metroLblHoraInicioEvento.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroLblTemEvento
            // 
            this.metroLblTemEvento.AutoSize = true;
            this.metroLblTemEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblTemEvento.Location = new System.Drawing.Point(488, 23);
            this.metroLblTemEvento.Name = "metroLblTemEvento";
            this.metroLblTemEvento.Size = new System.Drawing.Size(112, 19);
            this.metroLblTemEvento.TabIndex = 11;
            this.metroLblTemEvento.Text = "Tema del Evento:";
            // 
            // metroCBTipoEvento
            // 
            this.metroCBTipoEvento.FormattingEnabled = true;
            this.metroCBTipoEvento.ItemHeight = 23;
            this.metroCBTipoEvento.Items.AddRange(new object[] {
            "Funeral",
            "Boda",
            "Cumpleaños",
            "Graduación",
            "Aniversario"});
            this.metroCBTipoEvento.Location = new System.Drawing.Point(119, 13);
            this.metroCBTipoEvento.Name = "metroCBTipoEvento";
            this.metroCBTipoEvento.Size = new System.Drawing.Size(206, 29);
            this.metroCBTipoEvento.Style = MetroFramework.MetroColorStyle.Green;
            this.metroCBTipoEvento.TabIndex = 2;
            this.metroCBTipoEvento.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroCBTipoEvento.SelectedIndexChanged += new System.EventHandler(this.metroCBTipoEvento_SelectedIndexChanged);
            // 
            // metroTxtBoxNumeroInvitados
            // 
            this.metroTxtBoxNumeroInvitados.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxNumeroInvitados.Location = new System.Drawing.Point(159, 65);
            this.metroTxtBoxNumeroInvitados.Name = "metroTxtBoxNumeroInvitados";
            this.metroTxtBoxNumeroInvitados.Size = new System.Drawing.Size(166, 23);
            this.metroTxtBoxNumeroInvitados.TabIndex = 9;
            this.metroTxtBoxNumeroInvitados.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxNumeroInvitados.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxNumeroInvitados_KeyPress);
            // 
            // metroLblNumeroInvitados
            // 
            this.metroLblNumeroInvitados.AutoSize = true;
            this.metroLblNumeroInvitados.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblNumeroInvitados.Location = new System.Drawing.Point(11, 65);
            this.metroLblNumeroInvitados.Name = "metroLblNumeroInvitados";
            this.metroLblNumeroInvitados.Size = new System.Drawing.Size(121, 19);
            this.metroLblNumeroInvitados.TabIndex = 8;
            this.metroLblNumeroInvitados.Text = "Número invitados:";
            this.metroLblNumeroInvitados.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroLblLugarEvento
            // 
            this.metroLblLugarEvento.AutoSize = true;
            this.metroLblLugarEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblLugarEvento.Location = new System.Drawing.Point(11, 111);
            this.metroLblLugarEvento.Name = "metroLblLugarEvento";
            this.metroLblLugarEvento.Size = new System.Drawing.Size(47, 19);
            this.metroLblLugarEvento.TabIndex = 7;
            this.metroLblLugarEvento.Text = "Lugar:";
            // 
            // metroLblFechaEvento
            // 
            this.metroLblFechaEvento.AutoSize = true;
            this.metroLblFechaEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblFechaEvento.Location = new System.Drawing.Point(11, 163);
            this.metroLblFechaEvento.Name = "metroLblFechaEvento";
            this.metroLblFechaEvento.Size = new System.Drawing.Size(93, 19);
            this.metroLblFechaEvento.TabIndex = 4;
            this.metroLblFechaEvento.Text = "Fecha Evento:";
            this.metroLblFechaEvento.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroLblTipoEvento
            // 
            this.metroLblTipoEvento.AutoSize = true;
            this.metroLblTipoEvento.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblTipoEvento.Location = new System.Drawing.Point(11, 23);
            this.metroLblTipoEvento.Name = "metroLblTipoEvento";
            this.metroLblTipoEvento.Size = new System.Drawing.Size(84, 19);
            this.metroLblTipoEvento.TabIndex = 3;
            this.metroLblTipoEvento.Text = "Tipo Evento:";
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroTxtBoxEmailCliente);
            this.metroPanel1.Controls.Add(this.metroTxtBoxTelCliente);
            this.metroPanel1.Controls.Add(this.metroTxtBoxDireccionCliente);
            this.metroPanel1.Controls.Add(this.metroTxtBoxNombreCliente);
            this.metroPanel1.Controls.Add(this.metroLblEmailCliente);
            this.metroPanel1.Controls.Add(this.metroLblTelCliente);
            this.metroPanel1.Controls.Add(this.metroLblDireccionCliente);
            this.metroPanel1.Controls.Add(this.metroLblNombreCliente);
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(17, 52);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(345, 194);
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // metroTxtBoxEmailCliente
            // 
            this.metroTxtBoxEmailCliente.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxEmailCliente.Location = new System.Drawing.Point(161, 159);
            this.metroTxtBoxEmailCliente.Name = "metroTxtBoxEmailCliente";
            this.metroTxtBoxEmailCliente.Size = new System.Drawing.Size(166, 23);
            this.metroTxtBoxEmailCliente.TabIndex = 18;
            this.metroTxtBoxEmailCliente.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // metroTxtBoxTelCliente
            // 
            this.metroTxtBoxTelCliente.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxTelCliente.Location = new System.Drawing.Point(161, 107);
            this.metroTxtBoxTelCliente.Name = "metroTxtBoxTelCliente";
            this.metroTxtBoxTelCliente.Size = new System.Drawing.Size(166, 23);
            this.metroTxtBoxTelCliente.TabIndex = 17;
            this.metroTxtBoxTelCliente.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxTelCliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxTelCliente_KeyPress);
            // 
            // metroTxtBoxDireccionCliente
            // 
            this.metroTxtBoxDireccionCliente.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxDireccionCliente.Location = new System.Drawing.Point(161, 61);
            this.metroTxtBoxDireccionCliente.Name = "metroTxtBoxDireccionCliente";
            this.metroTxtBoxDireccionCliente.Size = new System.Drawing.Size(166, 23);
            this.metroTxtBoxDireccionCliente.TabIndex = 16;
            this.metroTxtBoxDireccionCliente.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // metroTxtBoxNombreCliente
            // 
            this.metroTxtBoxNombreCliente.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.metroTxtBoxNombreCliente.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.metroTxtBoxNombreCliente.Location = new System.Drawing.Point(161, 13);
            this.metroTxtBoxNombreCliente.Name = "metroTxtBoxNombreCliente";
            this.metroTxtBoxNombreCliente.Size = new System.Drawing.Size(166, 23);
            this.metroTxtBoxNombreCliente.TabIndex = 15;
            this.metroTxtBoxNombreCliente.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroTxtBoxNombreCliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.metroTxtBoxNombreCliente_KeyPress);
            // 
            // metroLblEmailCliente
            // 
            this.metroLblEmailCliente.AutoSize = true;
            this.metroLblEmailCliente.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblEmailCliente.Location = new System.Drawing.Point(11, 163);
            this.metroLblEmailCliente.Name = "metroLblEmailCliente";
            this.metroLblEmailCliente.Size = new System.Drawing.Size(44, 19);
            this.metroLblEmailCliente.TabIndex = 8;
            this.metroLblEmailCliente.Text = "Email:";
            this.metroLblEmailCliente.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroLblTelCliente
            // 
            this.metroLblTelCliente.AutoSize = true;
            this.metroLblTelCliente.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblTelCliente.Location = new System.Drawing.Point(11, 111);
            this.metroLblTelCliente.Name = "metroLblTelCliente";
            this.metroLblTelCliente.Size = new System.Drawing.Size(63, 19);
            this.metroLblTelCliente.TabIndex = 7;
            this.metroLblTelCliente.Text = "Teléfono:";
            // 
            // metroLblDireccionCliente
            // 
            this.metroLblDireccionCliente.AutoSize = true;
            this.metroLblDireccionCliente.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblDireccionCliente.Location = new System.Drawing.Point(11, 65);
            this.metroLblDireccionCliente.Name = "metroLblDireccionCliente";
            this.metroLblDireccionCliente.Size = new System.Drawing.Size(68, 19);
            this.metroLblDireccionCliente.TabIndex = 4;
            this.metroLblDireccionCliente.Text = "Dirección:";
            this.metroLblDireccionCliente.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroLblNombreCliente
            // 
            this.metroLblNombreCliente.AutoSize = true;
            this.metroLblNombreCliente.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLblNombreCliente.Location = new System.Drawing.Point(11, 13);
            this.metroLblNombreCliente.Name = "metroLblNombreCliente";
            this.metroLblNombreCliente.Size = new System.Drawing.Size(112, 19);
            this.metroLblNombreCliente.TabIndex = 3;
            this.metroLblNombreCliente.Text = "Nombre Cliente: ";
            // 
            // gbCliente
            // 
            this.gbCliente.Controls.Add(this.metroPanel1);
            this.gbCliente.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbCliente.Location = new System.Drawing.Point(17, 362);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(375, 265);
            this.gbCliente.TabIndex = 0;
            this.gbCliente.TabStop = false;
            this.gbCliente.Text = "Información Cliente";
            // 
            // gbCatering
            // 
            this.gbCatering.Controls.Add(this.btnCatering);
            this.gbCatering.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbCatering.Location = new System.Drawing.Point(921, 293);
            this.gbCatering.Name = "gbCatering";
            this.gbCatering.Size = new System.Drawing.Size(269, 108);
            this.gbCatering.TabIndex = 1;
            this.gbCatering.TabStop = false;
            this.gbCatering.Text = "Catering";
            // 
            // btnCatering
            // 
            this.btnCatering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnCatering.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCatering.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCatering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatering.Location = new System.Drawing.Point(28, 38);
            this.btnCatering.Name = "btnCatering";
            this.btnCatering.Size = new System.Drawing.Size(219, 42);
            this.btnCatering.TabIndex = 2;
            this.btnCatering.Text = "Ir A Catering";
            this.btnCatering.UseVisualStyleBackColor = false;
            this.btnCatering.Click += new System.EventHandler(this.btnCatering_Click_1);
            // 
            // gbListaActividades
            // 
            this.gbListaActividades.Controls.Add(this.treeViewListaActividades);
            this.gbListaActividades.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbListaActividades.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbListaActividades.Location = new System.Drawing.Point(422, 362);
            this.gbListaActividades.Name = "gbListaActividades";
            this.gbListaActividades.Size = new System.Drawing.Size(470, 265);
            this.gbListaActividades.TabIndex = 3;
            this.gbListaActividades.TabStop = false;
            this.gbListaActividades.Text = "Lista Actividades";
            this.gbListaActividades.Visible = false;
            // 
            // treeViewListaActividades
            // 
            this.treeViewListaActividades.BackColor = System.Drawing.SystemColors.InfoText;
            this.treeViewListaActividades.CheckBoxes = true;
            this.treeViewListaActividades.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeViewListaActividades.ForeColor = System.Drawing.SystemColors.Window;
            this.treeViewListaActividades.Location = new System.Drawing.Point(29, 38);
            this.treeViewListaActividades.Name = "treeViewListaActividades";
            this.treeViewListaActividades.Size = new System.Drawing.Size(411, 207);
            this.treeViewListaActividades.TabIndex = 4;
            this.treeViewListaActividades.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeViewListaActividades_AfterCheck);
            // 
            // btnCrearEvento
            // 
            this.btnCrearEvento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnCrearEvento.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCrearEvento.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCrearEvento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearEvento.Location = new System.Drawing.Point(762, 663);
            this.btnCrearEvento.Name = "btnCrearEvento";
            this.btnCrearEvento.Size = new System.Drawing.Size(262, 63);
            this.btnCrearEvento.TabIndex = 0;
            this.btnCrearEvento.Text = "Crear Evento";
            this.btnCrearEvento.UseVisualStyleBackColor = false;
            this.btnCrearEvento.Click += new System.EventHandler(this.btnCrearEvento_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Red;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSalir.Location = new System.Drawing.Point(99, 663);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(262, 63);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.LightGray;
            this.btnRegresar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRegresar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRegresar.Location = new System.Drawing.Point(441, 663);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(262, 63);
            this.btnRegresar.TabIndex = 5;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // FormCrearEvento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(25F, 47F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1210, 750);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.gbListaActividades);
            this.Controls.Add(this.btnCrearEvento);
            this.Controls.Add(this.gbCatering);
            this.Controls.Add(this.gbEvento);
            this.Controls.Add(this.gbCliente);
            this.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.MaximumSize = new System.Drawing.Size(1210, 750);
            this.MinimumSize = new System.Drawing.Size(1210, 750);
            this.Name = "FormCrearEvento";
            this.Padding = new System.Windows.Forms.Padding(53, 144, 53, 49);
            this.Style = MetroFramework.MetroColorStyle.Green;
            this.Text = "Crear Evento";
            this.TextAlign = System.Windows.Forms.VisualStyles.HorizontalAlign.Center;
            this.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCrearEvento_FormClosing);
            this.gbEvento.ResumeLayout(false);
            this.metroPanel2.ResumeLayout(false);
            this.metroPanel2.PerformLayout();
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.gbCliente.ResumeLayout(false);
            this.gbCatering.ResumeLayout(false);
            this.gbListaActividades.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gbEvento;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxNumeroInvitados;
        private MetroFramework.Controls.MetroLabel metroLblNumeroInvitados;
        private MetroFramework.Controls.MetroLabel metroLblLugarEvento;
        private MetroFramework.Controls.MetroLabel metroLblFechaEvento;
        private MetroFramework.Controls.MetroLabel metroLblTipoEvento;
        private MetroFramework.Controls.MetroComboBox metroCBTipoEvento;
        private MetroFramework.Controls.MetroComboBox metroCBTemaEvento;
        private MetroFramework.Controls.MetroLabel metroLblOrganizadorEvento;
        private MetroFramework.Controls.MetroLabel metroLblHoraFinEvento;
        private MetroFramework.Controls.MetroLabel metroLblHoraInicioEvento;
        private MetroFramework.Controls.MetroLabel metroLblTemEvento;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel metroLblEmailCliente;
        private MetroFramework.Controls.MetroLabel metroLblTelCliente;
        private MetroFramework.Controls.MetroLabel metroLblDireccionCliente;
        private MetroFramework.Controls.MetroLabel metroLblNombreCliente;
        private System.Windows.Forms.GroupBox gbCliente;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxEmailCliente;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxTelCliente;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxDireccionCliente;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxNombreCliente;
        private System.Windows.Forms.GroupBox gbCatering;
        private System.Windows.Forms.Button btnCatering;
        private System.Windows.Forms.MonthCalendar monthCalendarFechaEvento;
        private MetroFramework.Controls.MetroTextBox metroTxtFechaEvento;
        private MetroFramework.Controls.MetroComboBox metroCBLugarEvento;
        private System.Windows.Forms.DateTimePicker dateTimePickerHoraInicio;
        private System.Windows.Forms.DateTimePicker dateTimePickerHoraFin;
        private MetroFramework.Controls.MetroTextBox metroTxtBoxNombreOrganizador;
        private System.Windows.Forms.GroupBox gbListaActividades;
        private System.Windows.Forms.TreeView treeViewListaActividades;
        private System.Windows.Forms.Button btnCrearEvento;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnRegresar;
    }
}