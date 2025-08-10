using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CreacionPersonajesVideojuego.FabricasConcretas;
using CreacionPersonajesVideojuego.PrototiposRazas;

namespace CreacionPersonajesVideojuego.FormsCreacionPersonajes
{

    public partial class CrearPersonajeForm : Form
    {
        // Inicialización de prototipos de las razas utilizando el patrón Prototype
        // Cada tipo de raza (Humano, Elfo, etc.) es un prototipo que puede clonarse.
        static TipoRaza humanoPrototipo = new Humano();
        static TipoRaza elfoPrototipo = new Elfo();
        static TipoRaza mutantePrototipo = new Mutante();
        static TipoRaza cyborgPrototipo = new Cyborg();
        static TipoRaza vampiroPrototipo = new Vampiro();
        static TipoRaza angelPrototipo = new Angel();
        static TipoRaza demonioPrototipo = new Demonio();
        static TipoRaza tritonPrototipo = new Triton();
        static TipoRaza alienigenaPrototipo = new Alienigena();

        //private static List<CrearPersonaje> _personajes = new List<CrearPersonaje>();
        private string _tipoPersonaje;

        //public static List<CrearPersonaje> Personajes { get { return _personajes; } }

        public CrearPersonajeForm()
        {
            InitializeComponent();
        }
        
        public CrearPersonajeForm(string tipoPersonaje)
        {
            InitializeComponent();
            _tipoPersonaje = tipoPersonaje;
            ConfigurarVentana();
        }

        // Configurar la ventana para la creación de personajes
        private void ConfigurarVentana()
        {
            cmbArmaPersonaje.Items.Clear(); // Limpiar los ítems del combo box de armas

            // Configurar el contenido del formulario dependiendo del tipo de personaje

            if (_tipoPersonaje == "Futurista")
            {
                lblTituloCrearPersonaje.Text = "Crear Personaje Futurista";

                cmbArmaPersonaje.Items.Add("Arma Láser");
                cmbArmaPersonaje.Items.Add("Arma De Energía");
                cmbArmaPersonaje.Items.Add("Dron");

                cmbArmaduraPersonaje.Items.Add("Armadura Diamante");
                cmbArmaduraPersonaje.Items.Add("Armadura Energía");
                cmbArmaduraPersonaje.Items.Add("Armadura De Camuflaje");

                cmbHabilidadPersonaje.Items.Add("Disparo Preciso");
                cmbHabilidadPersonaje.Items.Add("Golpe De Fuerza");
                cmbHabilidadPersonaje.Items.Add("Regeneración Rápida");

            }

            else if (_tipoPersonaje == "Medieval")
            {
                lblTituloCrearPersonaje.Text = "Crear Personaje Medieval";

                cmbArmaPersonaje.Items.Add("Espada");
                cmbArmaPersonaje.Items.Add("Arco");
                cmbArmaPersonaje.Items.Add("Hacha");

                cmbArmaduraPersonaje.Items.Add("Armadura De Cuero");
                cmbArmaduraPersonaje.Items.Add("Armadura Metal");
                cmbArmaduraPersonaje.Items.Add("Escudo Redondo");

                cmbHabilidadPersonaje.Items.Add("Disparo Preciso");
                cmbHabilidadPersonaje.Items.Add("Golpe De Fuerza");
                cmbHabilidadPersonaje.Items.Add("Estocada Rápida");

            }

            else if (_tipoPersonaje == "Moderno")
            {
                lblTituloCrearPersonaje.Text = "Crear Personaje Moderno";

                cmbArmaPersonaje.Items.Add("Arma De Fuego");
                cmbArmaPersonaje.Items.Add("Pistola Semiautomática");
                cmbArmaPersonaje.Items.Add("Revolver");

                cmbArmaduraPersonaje.Items.Add("Chaleco Antibalas");
                cmbArmaduraPersonaje.Items.Add("Traje Táctico");
                cmbArmaduraPersonaje.Items.Add("Casco Con Visor");

                cmbHabilidadPersonaje.Items.Add("Disparo Preciso");
                cmbHabilidadPersonaje.Items.Add("Rayo Energía");
                cmbHabilidadPersonaje.Items.Add("Curación Rápida");
            }
        }

        private void CrearPersonajeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnGuardarPersonaje_Click(object sender, EventArgs e)
        {
            // Obtener datos de los campos
            string nombre = txtNombrePersonaje.Text.Trim();
            string raza = cmbRazaPersonaje.Text.Trim();
            string edadText = txtEdadPersonaje.Text.Trim();
            string tamañoText = txtTamanioPersonaje.Text.Trim();
            string armaSeleccionada = cmbArmaPersonaje.SelectedItem?.ToString();
            string armaduraSeleccionada = cmbArmaduraPersonaje.SelectedItem?.ToString();
            string habilidadSeleccionada = cmbHabilidadPersonaje.SelectedItem?.ToString();

            // Verificar que todos los campos estén llenos
            if (string.IsNullOrEmpty(nombre) ||
                string.IsNullOrEmpty(raza) ||
                string.IsNullOrEmpty(edadText) ||
                string.IsNullOrEmpty(tamañoText) ||
                string.IsNullOrEmpty(armaSeleccionada) ||
                string.IsNullOrEmpty(armaduraSeleccionada) ||
                string.IsNullOrEmpty(habilidadSeleccionada))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método si hay campos vacíos
            }

            // Convertir edad y tamaño a sus tipos apropiados
            if (!int.TryParse(edadText, out int edad) || !float.TryParse(tamañoText, out float tamaño))
            {
                MessageBox.Show("Por favor, ingresa valores válidos para edad y tamaño.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear el personaje utilizando el patrón Abstract Factory y Singleton
            if (_tipoPersonaje == "Futurista")
            {
                IFabricaPersonajes fabricaFuturista = new FabricaPersonajeFuturista();
                CrearPersonaje personajeFuturista = new CrearPersonaje(fabricaFuturista, nombre, edadText, tamañoText, raza, armaSeleccionada, armaduraSeleccionada, habilidadSeleccionada);

                // Uso del patrón Singleton para manejar la instancia única del almacenamiento de personajes
                PersonajeSingleton.Instance.AgregarPersonaje(personajeFuturista, AgregarPorTipoRaza(raza, nombre), raza);

            }

            else if (_tipoPersonaje == "Medieval")
            {
                IFabricaPersonajes fabricaMedieval = new FabricaPersonajeMedieval();
                CrearPersonaje personajeMedieval = new CrearPersonaje(fabricaMedieval, nombre, edadText, tamañoText, raza, armaSeleccionada, armaduraSeleccionada, habilidadSeleccionada);

                // Uso del patrón Singleton para manejar la instancia única del almacenamiento de personajes
                PersonajeSingleton.Instance.AgregarPersonaje(personajeMedieval, AgregarPorTipoRaza(raza, nombre), raza);
            }

            else if (_tipoPersonaje == "Moderno")
            {
                IFabricaPersonajes fabricaModerna = new FabricaPersonajeModerno();
                CrearPersonaje personajeModerno = new CrearPersonaje(fabricaModerna, nombre, edadText, tamañoText, raza, armaSeleccionada, armaduraSeleccionada, habilidadSeleccionada);

                // Uso del patrón Singleton para manejar la instancia única del almacenamiento de personajes
                PersonajeSingleton.Instance.AgregarPersonaje(personajeModerno, AgregarPorTipoRaza(raza, nombre), raza);
            }

            MessageBox.Show("Personaje creado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar los campos del formulario después de guardar
            txtNombrePersonaje.Text = string.Empty;
            txtEdadPersonaje.Text = string.Empty;
            txtTamanioPersonaje.Text = string.Empty;
            cmbArmaduraPersonaje.Items.Clear();
            cmbHabilidadPersonaje.Items.Clear();
            cmbArmaPersonaje.Items.Clear(); 
            cmbRazaPersonaje.Items.Clear();

            txtNombrePersonaje.Refresh();
            txtEdadPersonaje.Refresh();
            txtTamanioPersonaje.Refresh();
            cmbArmaPersonaje.Refresh();
            cmbArmaduraPersonaje.Refresh();
            cmbRazaPersonaje.Refresh();
            cmbHabilidadPersonaje.Refresh();

            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        // Método que utiliza el patrón Prototype para clonar los prototipos de las razas
        public TipoRaza AgregarPorTipoRaza(string raza, string nombre)
        {
            if (raza == "Humano")
            {
                // Uso del patrón Prototype para clonar la raza Humano
                TipoRaza humano = humanoPrototipo.Clone();
                humano.NombreTipoRaza = raza;
                humano.NombrePersonaje = nombre;
                return humano;
            }
            else if (raza == "Demonio")
            {
                // Uso del patrón Prototype para clonar la raza Demonio
                TipoRaza demonio = demonioPrototipo.Clone();
                demonio.NombreTipoRaza = raza;
                demonio.NombrePersonaje = nombre;
                return demonio;

            }
            else if (raza == "Angel")
            {
                // Uso del patrón Prototype para clonar la raza Angel
                TipoRaza angel = angelPrototipo.Clone();
                angel.NombreTipoRaza = raza;
                angel.NombrePersonaje = nombre;
                return angel;

            }
            else if (raza == "Cyborg")
            {
                // Uso del patrón Prototype para clonar la raza Cyborg
                TipoRaza cyborg = cyborgPrototipo.Clone();
                cyborg.NombreTipoRaza = raza;
                cyborg.NombrePersonaje = nombre;
                return cyborg;

            }
            else if (raza == "Alienígena")
            {
                // Uso del patrón Prototype para clonar la raza Alienígena
                TipoRaza alien = alienigenaPrototipo.Clone();
                alien.NombreTipoRaza = raza;
                alien.NombrePersonaje = nombre;
                return alien;

            }
            else if (raza == "Mutante")
            {
                // Uso del patrón Prototype para clonar la raza Mutante
                TipoRaza mutante = mutantePrototipo.Clone();
                mutante.NombreTipoRaza = raza;
                mutante.NombrePersonaje = nombre;
                return mutante;

            }
            else if (raza == "Tritón")
            {
                // Uso del patrón Prototype para clonar la raza Tritón
                TipoRaza triton = tritonPrototipo.Clone();
                triton.NombreTipoRaza = raza;
                triton.NombrePersonaje = nombre;
                return triton;

            }
            else if (raza == "Vampiro")
            {
                // Uso del patrón Prototype para clonar la raza Vampiro
                TipoRaza vampiro = vampiroPrototipo.Clone();
                vampiro.NombreTipoRaza = raza;
                vampiro.NombrePersonaje = nombre;
                return vampiro;

            }
            else if (raza == "Elfo")
            {
                // Uso del patrón Prototype para clonar la raza Elfo
                TipoRaza elfo = elfoPrototipo.Clone();
                elfo.NombreTipoRaza = raza;
                elfo.NombrePersonaje = nombre;
                return elfo;

            }
            else
                throw new ArgumentException("No se pudo devolver nada");

        }
    }
}
