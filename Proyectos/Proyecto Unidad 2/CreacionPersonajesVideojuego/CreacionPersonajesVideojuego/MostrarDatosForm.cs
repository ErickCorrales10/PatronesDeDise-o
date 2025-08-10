using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CreacionPersonajesVideojuego.FormsCreacionPersonajes;
using CreacionPersonajesVideojuego.FabricasConcretas;

namespace CreacionPersonajesVideojuego
{
    // Clase que representa un formulario para mostrar datos de personajes en la aplicación.
    public partial class MostrarDatosForm : Form
    {
        // Listas para almacenar personajes y diferentes tipos de razas.
        private List<CrearPersonaje> _personajes = new List<CrearPersonaje> ();
        private List<TipoRaza> _humano = new List<TipoRaza> ();
        private List<TipoRaza> _demonio = new List<TipoRaza>();
        private List<TipoRaza> _angel = new List<TipoRaza>();
        private List<TipoRaza> _mutante = new List<TipoRaza>();
        private List<TipoRaza> _cyborg = new List<TipoRaza>();
        private List<TipoRaza> _vampiro = new List<TipoRaza>();
        private List<TipoRaza> _alienigena = new List<TipoRaza>();
        private List<TipoRaza> _elfo = new List<TipoRaza>();
        private List<TipoRaza> _triton = new List<TipoRaza>();

        // Constructor del formulario que inicializa los componentes y carga los datos.
        public MostrarDatosForm()
        {
            InitializeComponent();
            _personajes = PersonajeSingleton.Instance.ObtenerPersonajes();
            _humano = PersonajeSingleton.Instance.ObtenerTipoRaza("Humano");
            _demonio = PersonajeSingleton.Instance.ObtenerTipoRaza("Demonio");
            _angel = PersonajeSingleton.Instance.ObtenerTipoRaza("Angel");
            _mutante = PersonajeSingleton.Instance.ObtenerTipoRaza("Mutante");
            _cyborg = PersonajeSingleton.Instance.ObtenerTipoRaza("Cyborg");
            _vampiro = PersonajeSingleton.Instance.ObtenerTipoRaza("Vampiro");
            _alienigena = PersonajeSingleton.Instance.ObtenerTipoRaza("Alienígena");
            _elfo = PersonajeSingleton.Instance.ObtenerTipoRaza("Elfo");
            _triton = PersonajeSingleton.Instance.ObtenerTipoRaza("Tritón");
            AgregarPersonajes();
        }

        // Método para agregar personajes a la DataGridView (dgvDatos).
        private void AgregarPersonajes()
        {
            dgvDatos.Rows.Clear ();

            // Itera sobre cada personaje y agrega sus datos a la tabla.
            foreach (var personaje in _personajes)
                dgvDatos.Rows.Add(
                    personaje.NombrePersonaje,
                    personaje.Raza,
                    personaje.EdadPersonaje,
                    personaje.TamanioPersonaje,
                    personaje.Arma.NombreArma,
                    personaje.Arma.DañoArma,
                    personaje.Arma.HabilidadArma,
                    personaje.Arma.Descripcion,
                    personaje.Armadura.NombreArmadura(),
                    personaje.Armadura.Durabilidad(),
                    personaje.Armadura.Defensa(),
                    personaje.Armadura.NivelRequerido(),
                    personaje.Armadura.Descripcion(),
                    personaje.Habilidad.NombreHabilidad(),
                    personaje.Habilidad.Poder(),
                    personaje.Habilidad.Descripcion()                    
                    );
            
        }

        // Evento que se dispara al hacer clic en el botón "Salir".
        private void btnSalirDatos_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        // Evento que se dispara al hacer clic en el botón "Tipo Raza".
        private void btnTipoRaza_Click(object sender, EventArgs e)
        {
            dgvTipoRaza.Visible = true;
            dgvTipoRaza.Rows.Clear();

            // Verifica si se ha seleccionado un tipo de raza.
            if (cmbTipoRaza.SelectedItem == null)
            {
                MessageBox.Show("Tiene que seleccionar una opción!");
                dgvTipoRaza.Visible = false;
            }

            // Según el tipo de raza seleccionado, agrega los personajes correspondientes a la tabla
            else if (cmbTipoRaza.SelectedItem.ToString() == "Humano")
                foreach (var personaje in _humano)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Demonio")
                foreach (var personaje in _demonio)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Angel")
                foreach (var personaje in _angel)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Mutante")
                foreach (var personaje in _mutante)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Cyborg")
                foreach (var personaje in _cyborg)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Alienígena")
                foreach (var personaje in _alienigena)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Tritón")
                foreach (var personaje in _triton)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Vampiro")
                foreach (var personaje in _vampiro)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            else if (cmbTipoRaza.SelectedItem.ToString() == "Elfo")
                foreach (var personaje in _elfo)
                    dgvTipoRaza.Rows.Add(personaje.NombreTipoRaza, personaje.NombrePersonaje);
            
        }

        // Evento que se dispara al cerrar el formulario.
        private void MostrarDatosForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
