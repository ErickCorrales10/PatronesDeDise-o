using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Forms;

namespace PlanificacionEventos
{
    public partial class FormCrearEvento : MetroForm
    {
        // Listas que almacenan actividades, productos, y eventos.
        private List<IComponente> _actividadesSuperiores = new List<IComponente>();
        private List<IComponente> _actividadesInferiores = new List<IComponente>();
        private bool actividadSuperiorAgregada = false;
        public List<Producto> comida;
        public List<Producto> bebida;
        public List<Producto> postres;
        public string numeroMeseros;
        private bool actividadCatering = false; // Controla si se ha añadido una actividad de catering
        private bool cateringSeleccionado = false; // Indica si el catering ha sido seleccionado

        public List<Evento> eventos; // Lista para almacenar los eventos creados
        public List<InformacionEvento> informacionEventos =  new List<InformacionEvento>(); // Lista para almacenar la informacion de los eventos

        public Evento evento; // Objeto para almacenar el evento a crear

        private string _idioma;
        private string _tema;

        // Constructor del formulario que recibe el idioma, tema y listas de eventos e información de eventos
        public FormCrearEvento(string idioma, string tema, List<Evento> eventos, List<InformacionEvento> infoEvento)
        {
            InitializeComponent();
            _idioma = idioma;
            _tema = tema;
            this.eventos = eventos;
            informacionEventos = infoEvento;
        }

        // Método para mostrar la información del catering seleccionado.
        public void MostrarCatering()
        {
            foreach (Producto producto in comida)
                Console.WriteLine($"Nombre: {producto.Nombre}\nPrecio: {producto.Precio}\nCantidad: {producto.Cantidad}\nPrecio Total: {producto.PrecioTotal}");

            foreach (Producto producto in bebida)
                Console.WriteLine($"Nombre: {producto.Nombre}\nPrecio: {producto.Precio}\nCantidad: {producto.Cantidad}\nPrecio Total: {producto.PrecioTotal}");

            foreach (Producto producto in postres)
                Console.WriteLine($"Nombre: {producto.Nombre}\nPrecio: {producto.Precio}\nCantidad: {producto.Cantidad}\nPrecio Total: {producto.PrecioTotal}");

            Console.WriteLine($"Número de meseros: {numeroMeseros}");
        }

        // Método para guardar el catering en las listas correspondientes.
        public void GuardarCatering(List<Producto> comidas, List<Producto> bebidas, List<Producto> postres, string numeroMeseros)
        {
            comida = comidas;
            bebida = bebidas;
            this.postres = postres;
            this.numeroMeseros = numeroMeseros;
            MostrarCatering();
            cateringSeleccionado = true;
        }

        // Evento asociado al botón de catering que valida si se ha agregado una actividad de catering antes de abrir el formulario
        private void btnCatering_Click_1(object sender, EventArgs e)
        {
            if (actividadCatering)
            {
                FormCatering catering = new FormCatering(_idioma, _tema, this);
                catering.Show();
            }
            else
                MessageBox.Show("No puede ingresar al catering sin agregar la actividad al evento!", "Falta de información", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        // Validaciones para entradas de texto, sólo permite letras y espacios para el nombre del cliente
        private void metroTxtBoxNombreCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        // Validaciones para la entrada de números de teléfono, solo permite dígitos y evita múltiples puntos decimales
        private void metroTxtBoxTelCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        // Evento para mostrar el calendario al hacer clic en el campo de fecha
        private void metroTxtFechaEvento_Click(object sender, EventArgs e)
        {
            monthCalendarFechaEvento.Visible = true;
            monthCalendarFechaEvento.BringToFront();
            monthCalendarFechaEvento.Location = new Point(metroTxtFechaEvento.Location.X, metroTxtFechaEvento.Location.Y - 130);
        }

        // Método que asigna la fecha seleccionada en el calendario al campo de texto correspondiente
        private void monthCalendarFechaEvento_DateSelected(object sender, DateRangeEventArgs e)
        {
            metroTxtFechaEvento.Text = monthCalendarFechaEvento.SelectionStart.ToShortDateString();
            monthCalendarFechaEvento.Visible = false;
        }

        // Validación para la cantidad de invitados, solo permite dígitos y evita múltiples puntos decimales
        private void metroTxtBoxNumeroInvitados_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        // Método que actualiza las opciones y actividades disponibles en función del tipo de evento seleccionado
        private void metroCBTipoEvento_SelectedIndexChanged(object sender, EventArgs e)
        {
            metroCBLugarEvento.Items.Clear();
            metroCBTemaEvento.Items.Clear();
            treeViewListaActividades.Nodes.Clear();

            if (metroCBTipoEvento.SelectedIndex != -1)
            {
                metroCBLugarEvento.Visible = true;
                metroCBTemaEvento.Visible = true;
                gbListaActividades.Visible = true;
            }

            // Definición de actividades para cada tipo de evento: Funeral, Boda, Cumpleaños, Graduación y Aniversario.
            if (metroCBTipoEvento.SelectedIndex == 0)
            {
                evento = new Evento("Funeral");
                eventos.Add(evento);

                // Lugares disponibles para funerales
                metroCBLugarEvento.Items.Add("Funerarias Del Norte");
                metroCBLugarEvento.Items.Add("Funeraria Jardines Del Lago");
                metroCBLugarEvento.Items.Add("Servicios Funerarios San José");

                // Temas para el funeral
                metroCBTemaEvento.Items.Add("Religioso: Misa, Rito de Despedida");
                metroCBTemaEvento.Items.Add("Civil: Ceremonia laica, Servicio Con Música");
                metroCBTemaEvento.Items.Add("Ecólogico: Sepultura Natural, Creación de memoriales ecológicos");

                // Añadir actividades específicas del funeral al árbol de actividades
                TreeNode ceremoniaDeDespedida = treeViewListaActividades.Nodes.Add("Ceremonia De Despedida");
                ceremoniaDeDespedida.Nodes.Add("Preparación de altar");
                ceremoniaDeDespedida.Nodes.Add("Música de Fondo");

                TreeNode trasladoDelCuerpo = treeViewListaActividades.Nodes.Add("Traslado del cuerpo");
                trasladoDelCuerpo.Nodes.Add("Coordinación con la funeraria");
                trasladoDelCuerpo.Nodes.Add("Vehículo fúnebre");

                TreeNode recepcionAsistentes = treeViewListaActividades.Nodes.Add("Recepción de los asistentes");
                recepcionAsistentes.Nodes.Add("Organización de un espacio para recibir a los asistentes");
                recepcionAsistentes.Nodes.Add("Servicio Catering");

                TreeNode decoradores = treeViewListaActividades.Nodes.Add("Actividades Extras (Decoradores)");
                decoradores.Nodes.Add("Música en vivo (músicos de instrumentos con violín y piano)");
                decoradores.Nodes.Add("Arreglos florales adicionales");
                decoradores.Nodes.Add("Libro de condolencias personalizado");


            }

            // Configuración de boda...
            else if (metroCBTipoEvento.SelectedIndex == 1)
            {
                evento = new Evento("Boda");
                eventos.Add(evento);

                metroCBLugarEvento.Items.Add("Hotel Sunio City");
                metroCBLugarEvento.Items.Add("Salón Bellas Artes");
                metroCBLugarEvento.Items.Add("Casino De Fantasía");

                metroCBTemaEvento.Items.Add("Elegante");
                metroCBTemaEvento.Items.Add("Vintage");
                metroCBTemaEvento.Items.Add("Rústica");

                TreeNode ceremoniaAltar = treeViewListaActividades.Nodes.Add("Ceremonia En Altar");
                ceremoniaAltar.Nodes.Add("Preparación de altar");
                ceremoniaAltar.Nodes.Add("Montaje de asientos");

                TreeNode banqueteRecepcion = treeViewListaActividades.Nodes.Add("Banquete y Recepción");
                banqueteRecepcion.Nodes.Add("Servicio Catering");
                banqueteRecepcion.Nodes.Add("Decoración de la recepción");
                banqueteRecepcion.Nodes.Add("Música y entretenimiento");


                TreeNode sesioFotosVideo = treeViewListaActividades.Nodes.Add("Sesión de fotos y video");
                sesioFotosVideo.Nodes.Add("Contratación de fotógrafo y videógrafo");
                sesioFotosVideo.Nodes.Add("Escenografía para fotos");
                sesioFotosVideo.Nodes.Add("Album Fotográfico personalizado");


                TreeNode decoradores = treeViewListaActividades.Nodes.Add("Actividades Extras (Decoradores)");
                decoradores.Nodes.Add("Música en vivo (orquesta, DJ o banda)");
                decoradores.Nodes.Add("Decoración floral premium");
                decoradores.Nodes.Add("Efectos especiales (luces, fuegos artificiales)");
            }

            // Configuración de cumpleaños...
            else if (metroCBTipoEvento.SelectedIndex == 2)
            {
                evento = new Evento("Cumpleaños");
                eventos.Add(evento);

                metroCBLugarEvento.Items.Add("Centro de Entretenimiento Play City");
                metroCBLugarEvento.Items.Add("Hacienda San Antonio");
                metroCBLugarEvento.Items.Add("Acuario de Tijuana");

                metroCBTemaEvento.Items.Add("Fiesta de Superhéroes/Pincesas");
                metroCBTemaEvento.Items.Add("Fiesta de Videojuegos/Música");
                metroCBTemaEvento.Items.Add("Fiesta de Disfraces");

                TreeNode decoracion = treeViewListaActividades.Nodes.Add("Decoración del lugar");
                decoracion.Nodes.Add("Colocación de globos, guirnaldas y temas");
                decoracion.Nodes.Add("Mesa de pastel y dulces");

                TreeNode entretenimiento = treeViewListaActividades.Nodes.Add("Entretenimiento");
                entretenimiento.Nodes.Add("Contratación de animador, payaso, o mago");
                entretenimiento.Nodes.Add("Juegos y actividades recreativas para invitados");

                TreeNode recepcion = treeViewListaActividades.Nodes.Add("Recepción de los asistentes");
                recepcion.Nodes.Add("Organización de un espacio para recibir a los asistentes");
                recepcion.Nodes.Add("Servicio Catering");

                TreeNode decoradores = treeViewListaActividades.Nodes.Add("Actividades Extras (Decoradores)");
                decoradores.Nodes.Add("Música en vivo");
                decoradores.Nodes.Add("Decoración temática avanzada");
                decoradores.Nodes.Add("Pastel personalizado");
            }

            // Configuración de graduación...
            else if (metroCBTipoEvento.SelectedIndex == 3)
            {
                evento = new Evento("Graduacion");
                eventos.Add(evento);

                metroCBLugarEvento.Items.Add("Hotel Lucerna Tijuana");
                metroCBLugarEvento.Items.Add("Salón Quinta María");
                metroCBLugarEvento.Items.Add("Jardínes Imperial");

                metroCBTemaEvento.Items.Add("Secundaria: Baile de graduación, Cena informal");
                metroCBTemaEvento.Items.Add("Preparatoria: Baile de graduación, Cena formal");
                metroCBTemaEvento.Items.Add("Universidad: Baile de graduación, Cena De Gala");

                TreeNode ceremonia = treeViewListaActividades.Nodes.Add("Ceremonia de graduación");
                ceremonia.Nodes.Add("Montaje de escenario y equipo de audio");
                ceremonia.Nodes.Add("Iluminación y decoración del lugar");
                ceremonia.Nodes.Add("Programa de entrega de diplomas");

                TreeNode banqueteRecepcion = treeViewListaActividades.Nodes.Add("Banquete y Recepción");
                banqueteRecepcion.Nodes.Add("Organización del salón");
                banqueteRecepcion.Nodes.Add("Servicio Catering");
                banqueteRecepcion.Nodes.Add("Música y baile de celebración");

                TreeNode sesionFotos = treeViewListaActividades.Nodes.Add("Sesión de fotos");
                sesionFotos.Nodes.Add("Coordinación de fotos individuales y grupales");
                sesionFotos.Nodes.Add("Escenario para fotos temáticas");

                TreeNode decoradores = treeViewListaActividades.Nodes.Add("Actividades Extras (Decoradores)");
                decoradores.Nodes.Add("Música en vivo");
                decoradores.Nodes.Add("Decoración temática avanzada");
                decoradores.Nodes.Add("Iluminación decorativa especial");

            }

            // Configuración de aniversario...
            else if (metroCBTipoEvento.SelectedIndex == 4)
            {
                evento = new Evento("Aniversario");
                eventos.Add(evento);

                metroCBLugarEvento.Items.Add("Café de la Flor");
                metroCBLugarEvento.Items.Add("Marriot Hotel Tijuana");
                metroCBLugarEvento.Items.Add("Mezzanine");

                metroCBTemaEvento.Items.Add("Bodas: Fiesta con amigos y familia");
                metroCBTemaEvento.Items.Add("Laboral: Reconocimiento de Equipo");
                metroCBTemaEvento.Items.Add("Empresa: Fiesta Corporativa");

                TreeNode ceremonia = treeViewListaActividades.Nodes.Add("Cena y Recepción");
                ceremonia.Nodes.Add("Decoración de mesa con un tema romántico");
                ceremonia.Nodes.Add("Servicio Catering");

                TreeNode renovacionVotos = treeViewListaActividades.Nodes.Add("Renovación de votos");
                renovacionVotos.Nodes.Add("Preparación de un pequeño altar");
                renovacionVotos.Nodes.Add("Coordinación con un oficiante");

                TreeNode entretenimiento = treeViewListaActividades.Nodes.Add("Entretenimiento");
                entretenimiento.Nodes.Add("Música de Fondo");
                entretenimiento.Nodes.Add("Sesión de fotos con el decorado adecuado");

                TreeNode decoradores = treeViewListaActividades.Nodes.Add("Actividades Extras (Decoradores)");
                decoradores.Nodes.Add("Música en vivo");
                decoradores.Nodes.Add("Decoración floral");
                decoradores.Nodes.Add("Album de fotos");
                decoradores.Nodes.Add("Iluminación romántica (velas, luces tenues)");
            }

            // Refrescar las listas de lugares, temas y actividades para reflejar los cambios.
            metroCBLugarEvento.Refresh();
            metroCBTemaEvento.Refresh();
            treeViewListaActividades.Refresh();
        }

        // Validación para el nombre del organizador, solo permite letras y espacios.
        private void metroTxtBoxNombreOrganizador_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        // Método que se ejecuta al hacer clic en el botón "Crear Evento"
        private void btnCrearEvento_Click(object sender, EventArgs e)
        {
            // Verifica si se ha seleccionado un tipo de evento
            if (metroCBTipoEvento.SelectedIndex != -1)
            {
                // Condiciones para manejar si hay o no servicio de catering
                if (actividadCatering && cateringSeleccionado || !actividadCatering && !cateringSeleccionado)
                {
                    // Verifica que se haya agregado una actividad principal y que haya eventos
                    if (actividadSuperiorAgregada && eventos != null)
                    {
                        foreach (var evento in eventos)
                            Console.WriteLine(evento.Descripcion);

                        // Muestra un mensaje de éxito
                        MessageBox.Show("Evento creado con exito!", "Creación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        FormVentanaMenu menuPrincipal = null;

                        // Si hay servicio de catering, se maneja el flujo para eventos con catering
                        if (actividadCatering && cateringSeleccionado)
                        {
                            InformacionEvento informacionEvento = new InformacionEvento
                            (
                                metroCBTipoEvento.Text,
                                metroTxtBoxNumeroInvitados.Text,
                                metroCBLugarEvento.Text,
                                metroCBTemaEvento.Text,
                                dateTimePickerHoraInicio.Text,
                                dateTimePickerHoraFin.Text,
                                metroTxtBoxNombreOrganizador.Text,
                                metroTxtBoxNombreCliente.Text,
                                metroTxtBoxDireccionCliente.Text,
                                metroTxtBoxTelCliente.Text,
                                metroTxtBoxEmailCliente.Text,
                                metroTxtFechaEvento.Text,
                                comida,
                                postres,
                                bebida,
                                numeroMeseros
                            );

                            informacionEventos.Add(informacionEvento);    // Añade la información del evento a la lista

                            // Crea el formulario de menú principal y lo muestra
                            menuPrincipal = new FormVentanaMenu(_idioma, _tema, eventos, informacionEventos);
                            menuPrincipal.Show();
                            this.Hide();
                        }
                        // Si no hay catering, se maneja el flujo para eventos sin catering
                        else
                        {
                            // Crea un nuevo objeto InformacionEvento sin catering
                            InformacionEvento informacionEvento = new InformacionEvento
                            (
                                metroCBTipoEvento.Text,
                                metroTxtBoxNumeroInvitados.Text,
                                metroCBLugarEvento.Text,
                                metroCBTemaEvento.Text,
                                dateTimePickerHoraInicio.Text,
                                dateTimePickerHoraFin.Text,
                                metroTxtBoxNombreOrganizador.Text,
                                metroTxtBoxNombreCliente.Text,
                                metroTxtBoxDireccionCliente.Text,
                                metroTxtBoxTelCliente.Text,
                                metroTxtBoxEmailCliente.Text,
                                metroTxtFechaEvento.Text
                            );

                            // Añade la información del evento a la lista
                            informacionEventos.Add(informacionEvento);

                            // Crea el formulario de menú principal y lo muestra
                            menuPrincipal = new FormVentanaMenu(_idioma, _tema, eventos, informacionEventos);
                            menuPrincipal.Show();
                            this.Hide();
                        }
                        
                    }
                    // Si no se ha agregado una actividad principal, muestra un mensaje de error
                    else
                        MessageBox.Show("Por favor agregue al menos una actividad principal del evento!", "Falta de información", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // Si hay catering pero no se ha seleccionado, muestra un mensaje de error
                else if (actividadCatering && !cateringSeleccionado)
                    MessageBox.Show("Por favor agregue el catering del evento!", "Falta de catering", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Si no se han llenado los campos necesarios, muestra un mensaje de error
            else
                MessageBox.Show("Por favor llene los campos!", "Falta de información", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        // Método que se ejecuta al seleccionar o deseleccionar una actividad en el TreeView
        private void treeViewListaActividades_AfterCheck(object sender, TreeViewEventArgs e)
        {
            string nombreNodo = e.Node.Text.ToString();

            if (e.Node.Parent == null)     // Si es un nodo principal (actividad superior)
            {
                if (e.Node.Checked)
                {
                    if (_actividadesSuperiores.Count == 0)
                        actividadSuperiorAgregada = true;

                    if (evento != null)
                    {
                        IComponente nuevaActividad = null;

                        // Asigna una nueva actividad según el nombre del nodo seleccionado

                        if (nombreNodo == "Ceremonia De Despedida")
                             nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Traslado del cuerpo")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Recepción de los asistentes")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Actividades Extras (Decoradores)")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Ceremonia En Altar")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Banquete y Recepción")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Sesión de fotos y video")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Decoración del lugar")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Entretenimiento")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Recepción de los asistentes")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Ceremonia de graduación")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Sesión de fotos")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Cena y Recepción")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        else if (nombreNodo == "Renovación de votos")
                            nuevaActividad = new Actividad(nombreNodo, 0, 1);

                        // Agrega la nueva actividad al evento y la lista de actividades superiores
                        evento.Agregar(nuevaActividad);
                        Console.WriteLine(evento.Descripcion);
                        _actividadesSuperiores.Add(nuevaActividad);
                    }
                    
                }

                else // Nodo Principal Deseleccionado
                {
                    IComponente actividadEliminar = _actividadesSuperiores.FirstOrDefault(p => p.Nombre == nombreNodo);

                    if (actividadEliminar != null)
                    {
                        evento.Eliminar(actividadEliminar);
                        _actividadesSuperiores.Remove(actividadEliminar);
                    }
                    
                    // Si no hay más actividades superiores, desactivar la badnera
                    if (_actividadesSuperiores.Count == 0)
                        actividadSuperiorAgregada = false;

                    Console.WriteLine(evento.Descripcion);

                }
            }
            else // Nodo hijo (subactividad)
            {
                if (e.Node.Parent.Checked) // Solo procesamos si el padre esta marcado
                {
                    string nombrePadre = e.Node.Parent.Text;
                    IComponente actividadPadre = _actividadesSuperiores.FirstOrDefault(p => p.Nombre == nombrePadre);

                    if (actividadPadre != null)
                    {
                        if (e.Node.Checked) // Agregar subactividad
                        {
                            Actividad subactividad = null;
                            IComponente subAct = null;

                            // Asigna la subactividad según el nombre del nodo hijo

                            if (nombreNodo == "Preparación de altar")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Música de Fondo")
                                subactividad = new Actividad(nombreNodo, 1500, 0);

                            else if (nombreNodo == "Coordinación con la funeraria")
                                subactividad = new Actividad(nombreNodo, 200, 0);

                            else if (nombreNodo == "Vehículo fúnebre")
                                subactividad = new Actividad(nombreNodo, 2500, 0);

                            else if (nombreNodo == "Organización de un espacio para recibir a los asistentes")
                                subactividad = new Actividad(nombreNodo, 8000, 0);

                            else if (nombreNodo == "Servicio Catering")
                            {
                                subactividad = new Actividad(nombreNodo, 3000, 0);
                                actividadCatering = true;
                            }

                            else if (nombreNodo == "Música en vivo (músicos de instrumentos con violín y piano)")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new MusicaViolinPiano(subAct);
                            }

                            else if (nombreNodo == "Arreglos florales adicionales")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new ArreglosFloralesAdicionales(subAct);
                            }

                            else if (nombreNodo == "Libro de condolencias personalizado")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new LibroCondolencias(subAct);
                            }

                            else if (nombreNodo == "Montaje de asientos")
                                subactividad = new Actividad(nombreNodo, 200, 0);

                            else if (nombreNodo == "Decoración de la recepción")
                                subactividad = new Actividad(nombreNodo, 1000, 0);

                            else if (nombreNodo == "Música y entretenimiento")
                                subactividad = new Actividad(nombreNodo, 500, 0);

                            else if (nombreNodo == "Contratación de fotógrafo y videógrafo")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Escenografía para fotos")
                                subactividad = new Actividad(nombreNodo, 500, 0);

                            else if (nombreNodo == "Album Fotográfico personalizado")
                                subactividad = new Actividad(nombreNodo, 2500, 0);

                            else if (nombreNodo == "Música en vivo (orquesta, DJ o banda)")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new MusicaVivo(subAct);
                            }

                            else if (nombreNodo == "Decoración floral premium")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new DecoracionFloralPremium(subAct);
                            }

                            else if (nombreNodo == "Efectos especiales (luces, fuegos artificiales)")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new EfectosEspeciales(subAct);
                            }

                            else if (nombreNodo == "Colocación de globos, guirnaldas y temas")
                                subactividad = new Actividad(nombreNodo, 500, 0);

                            else if (nombreNodo == "Mesa de pastel y dulces")
                                subactividad = new Actividad(nombreNodo, 1500, 0);

                            else if (nombreNodo == "Contratación de animador, payaso, o mago")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Juegos y actividades recreativas para invitados")
                                subactividad = new Actividad(nombreNodo, 800, 0);

                            else if (nombreNodo == "Música en vivo")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new MusicaVivo(subAct);
                            }

                            else if (nombreNodo == "Decoración temática avanzada")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new DecoracionTematica(subAct);
                            }

                            else if (nombreNodo == "Pastel personalizado")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new PastelPersonalizado(subAct);
                            }

                            else if (nombreNodo == "Montaje de escenario y equipo de audio")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Iluminación y decoración del lugar")
                                subactividad = new Actividad(nombreNodo, 2500, 0);

                            else if (nombreNodo == "Programa de entrega de diplomas")
                                subactividad = new Actividad(nombreNodo, 300, 0);

                            else if (nombreNodo == "Organización del salón")
                                subactividad = new Actividad(nombreNodo, 1200, 0);

                            else if (nombreNodo == "Música y baile de celebración")
                                subactividad = new Actividad(nombreNodo, 3500, 0);

                            else if (nombreNodo == "Coordinación de fotos individuales y grupales")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Escenario para fotos temáticas")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Iluminación decorativa especial")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new IluminacionDecorativa(subAct);
                            }

                            else if (nombreNodo == "Decoración de mesa con un tema romántico")
                                subactividad = new Actividad(nombreNodo, 500, 0);

                            else if (nombreNodo == "Preparación de un pequeño altar")
                                subactividad = new Actividad(nombreNodo, 1200, 0);

                            else if (nombreNodo == "Coordinación con un oficiante")
                                subactividad = new Actividad(nombreNodo, 1000, 0);

                            else if (nombreNodo == "Sesión de fotos con el decorado adecuado")
                                subactividad = new Actividad(nombreNodo, 2000, 0);

                            else if (nombreNodo == "Decoración floral")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new ArreglosFloralesAdicionales(subAct);
                            }

                            else if (nombreNodo == "Album de fotos")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new AlbumFotos(subAct);
                            }

                            else if (nombreNodo == "Iluminación romántica (velas, luces tenues)")
                            {
                                subactividad = new Actividad(nombreNodo, 0, 2);
                                subAct = subactividad;
                                subAct = new IluminacionRomantica(subAct);
                            }

                            // Si no hay decoradores adicionales, se agrega la subactividad directamente
                            if (subAct == null)
                            {
                                // MessageBox.Show("error con el componente");
                                _actividadesInferiores.Add(subactividad);
                                actividadPadre.Agregar(subactividad);
                            }
                            // Si hay decoradores adicionales, se asignan decoraciones
                            else
                            {
                                _actividadesInferiores.Add(subAct);
                                actividadPadre.Agregar(subAct);
                            }
                            
                            Console.WriteLine(evento.Descripcion);

                        }

                        else // Deselecionar subactividad
                        {
                            IComponente subActividadEliminar = _actividadesInferiores.FirstOrDefault(p => p.Nombre == nombreNodo);
                            _actividadesInferiores.Remove(subActividadEliminar);
                            actividadPadre.Eliminar(subActividadEliminar);

                            if (nombreNodo == "Servicio Catering")
                                actividadCatering = false;

                            Console.WriteLine(evento.Descripcion);

                        }
                    }
                    
                }

            }

        }

        // Otros métodos manejan el cierre de la aplicación y el comportamiento de botones adicionales
        private void FormCrearEvento_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("No has creado el evento\n\t¿Quieres regresar?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                FormVentanaMenu crearEvento = new FormVentanaMenu(_idioma, _tema);
                crearEvento.Show();
                this.Hide();
            }

            else
            { }
        }
    }

}

