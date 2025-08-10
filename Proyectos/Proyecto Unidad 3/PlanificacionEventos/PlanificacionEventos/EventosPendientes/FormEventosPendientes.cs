using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Forms;

namespace PlanificacionEventos
{
    // Representa el formulario que muestra los eventos pendientes en el sistema de planificación de eventos.
    public partial class FormEventosPendientes : MetroForm
    {
        private List<Evento> _eventos = new List<Evento>();
        private string _idioma;
        private string _tema;
        private List<InformacionEvento> _infoEvento;

        // Constructor del formulario. Recibe los eventos pendientes, el idioma, el tema y la información de los eventos como parámetros.
        public FormEventosPendientes(List<Evento> eventos, string idioma, string tema, List<InformacionEvento> infoEvento)
        {
            InitializeComponent();
            _eventos = eventos;
            _tema = tema;
            _infoEvento = infoEvento;
            _idioma = idioma;
            if (_eventos.Count > 0 )
                CargarInformacion();
            else
                MessageBox.Show("No hay eventos para mostrar", "No eventos en el sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Método que carga la información de los eventos pendientes en el richTextBoxEventos.
        public void CargarInformacion()
        {
            richTextBoxEventos.Clear();

            richTextBoxEventos.Text = "\t\t\t\t\t\t\t\t\t\tLista de eventos\n\n";

            for (int i = 0; i < _eventos.Count; i++)
            {
                richTextBoxEventos.Text += "-------------------------------------------------------------------------------------------------------------------------------------------------------\n";
                richTextBoxEventos.Text += $"\tNombre del cliente: {_infoEvento[i].NombreCliente}\n";
                richTextBoxEventos.Text += $"\tDirección del cliente: {_infoEvento[i].DireccionCliente}\n";
                richTextBoxEventos.Text += $"\tTeléfono del cliente: {_infoEvento[i].TelefonoCliente}\n";
                richTextBoxEventos.Text += $"\tEmail del cliente: {_infoEvento[i].EmailCliente}\n";
                richTextBoxEventos.Text += $"\tTipo de evento: {_infoEvento[i].TipoEvento}\n";
                richTextBoxEventos.Text += $"\tLugar del evento: {_infoEvento[i].Lugar}\n";
                richTextBoxEventos.Text += $"\tTema del evento: {_infoEvento[i].TemaEvento}\n";
                richTextBoxEventos.Text += $"\tHora de inicio: {_infoEvento[i].HoraInicio}\n";
                richTextBoxEventos.Text += $"\tHora de terminación: {_infoEvento[i].HoraTerminacion}\n";
                richTextBoxEventos.Text += $"\tNúmero de invitados: {_infoEvento[i].NumeroInvitados}\n";
                richTextBoxEventos.Text += $"\tOrganizador: {_infoEvento[i].Organizador}\n";

                if (_infoEvento[i].Comida != null || _infoEvento[i].Bebida != null || _infoEvento[i].Postres != null || _infoEvento[i].NumeroMeseros != null)
                    richTextBoxEventos.Text += $"\n\n\t\tInformación del Catering:\n";

                if (_infoEvento[i].Comida != null)
                    foreach (var elemento in _infoEvento[i].Comida)
                    {
                        richTextBoxEventos.Text += $"\t\t\tNombre comida: {elemento.Nombre}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio unidad: {elemento.Precio}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tCantidad: {elemento.Cantidad}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio total: {elemento.PrecioTotal}\n";
                        _eventos[i].IncrementarCosto(elemento.PrecioTotal);
                    }


                if (_infoEvento[i].Bebida != null)
                    foreach (var elemento in _infoEvento[i].Bebida)
                    {
                        richTextBoxEventos.Text += $"\t\t\tNombre bebida: {elemento.Nombre}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio unidad: {elemento.Precio}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tCantidad: {elemento.Cantidad}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio total: {elemento.PrecioTotal}\n";
                        _eventos[i].IncrementarCosto(elemento.PrecioTotal);
                    }

                if (_infoEvento[i].Postres != null)
                    foreach (var elemento in _infoEvento[i].Postres)
                    {
                        richTextBoxEventos.Text += $"\t\t\tNombre postre: {elemento.Nombre}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio unidad: {elemento.Precio}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tCantidad: {elemento.Cantidad}\n";
                        richTextBoxEventos.Text += $"\t\t\t\tPrecio total: {elemento.PrecioTotal}\n";
                        _eventos[i].IncrementarCosto(elemento.PrecioTotal);
                    }

                if (_infoEvento[i].NumeroMeseros != null && _infoEvento[i].NumeroMeseros != "")
                    richTextBoxEventos.Text += $"\t\t\tNúmero meseros: {_infoEvento[i].NumeroMeseros}\n";

                richTextBoxEventos.Text += $"\n\n\t\t\t\t{_eventos[i].Descripcion}\n\n";
                richTextBoxEventos.Text += $"\n\n\t\t\t\tEl precio total del evento es: ${_eventos[i].Costo}\n\n";
                
                

            }
        }

        private void FormEventosPendientes_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
