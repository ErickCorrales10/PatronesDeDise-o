using NivelesVideojuego.CrearNivel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NivelesVideojuego
{
    public partial class FormCrearNivel : Form
    {
        // Crear una instancia de Terreno para representar el terreno
        private Terreno terreno;
        private bool terrenoAsignado = false;

        // Lista para almacenar los elementos que se arrastran al panel
        private List<ObjetoMapa> _elementosPanel = new List<ObjetoMapa>();

        public FormCrearNivel()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormCrearNivel_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormNiveles niveles = new FormNiveles();
            niveles.Show();
            this.Hide();
        }

        private void FormCrearNivel_Load(object sender, EventArgs e)
        {
            // Crear referencia al los grupos del list view

            ListViewGroup grupoEnemigos = listViewTool.Groups["listViewGroupEnemigos"];
            ListViewGroup grupoObstaculos = listViewTool.Groups["listViewGroupObstaculos"];
            ListViewGroup grupoRecompensas = listViewTool.Groups["listViewGroupRecompensas"];
            ListViewGroup grupoDecoracion = listViewTool.Groups["listViewGroupDecoracion"];
            ListViewGroup grupoPoderes = listViewTool.Groups["listViewGroupPoderes"];
            ListViewGroup grupoTerreno = listViewTool.Groups["listViewGroupTerreno"];

            // Añadir elementos a cada grupo con imágenes

            // Enemigos
            listViewTool.Items.Add(new ListViewItem("Demonio", grupoEnemigos) { Tag = Properties.Resources.demonio });
            listViewTool.Items.Add(new ListViewItem("Duende", grupoEnemigos) { Tag = Properties.Resources.duende });
            listViewTool.Items.Add(new ListViewItem("Alien", grupoEnemigos) { Tag = Properties.Resources.alien });
            listViewTool.Items.Add(new ListViewItem("Chango", grupoEnemigos) { Tag = Properties.Resources.chango });
            listViewTool.Items.Add(new ListViewItem("Espadachin", grupoEnemigos) { Tag = Properties.Resources.espadachin });
            listViewTool.Items.Add(new ListViewItem("Ángel de la muerte", grupoEnemigos) { Tag = Properties.Resources.angel });

            // Obstáculos
            listViewTool.Items.Add(new ListViewItem("Piedra", grupoObstaculos) { Tag = Properties.Resources.piedra });

            // Recompensas
            listViewTool.Items.Add(new ListViewItem("Modena Oro", grupoRecompensas) { Tag = Properties.Resources.monedaOro });

            // Decoración
            listViewTool.Items.Add(new ListViewItem("Cactus", grupoDecoracion) { Tag = Properties.Resources.cactus });

            // Poderes especiales
            listViewTool.Items.Add(new ListViewItem("Super Fuerza", grupoPoderes) { Tag = Properties.Resources.fuerza });

            // Clima
            listViewTool.Items.Add(new ListViewItem("Desierto", grupoTerreno) { Tag = Properties.Resources.desierto });
            listViewTool.Items.Add(new ListViewItem("Cueva", grupoTerreno) { Tag = Properties.Resources.cueva });
            listViewTool.Items.Add(new ListViewItem("Montaña", grupoTerreno) { Tag = Properties.Resources.montaña });
            listViewTool.Items.Add(new ListViewItem("Tundra", grupoTerreno) { Tag = Properties.Resources.tundra });
            listViewTool.Items.Add(new ListViewItem("Pantáno", grupoTerreno) { Tag = Properties.Resources.pantano });
            listViewTool.Items.Add(new ListViewItem("Bosque", grupoTerreno) { Tag = Properties.Resources.bosque });
        }

        // Evento para iniciar el arrastre desde el listview
        private void listViewTool_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // Inicia el arrastre con la información del elemento seleccionado
            listViewTool.DoDragDrop(e.Item, DragDropEffects.Copy);
        }

        // Evento para permitir el ingreso del elemento al Panel
        private void panelMapa_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListViewItem)))
                e.Effect = DragDropEffects.Copy;

            else
                e.Effect = DragDropEffects.None;
        }

        // Evento para posicionar el elemento ingresado en el Panel
        private void panelMapa_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListViewItem)))
            {
                ListViewItem item = (ListViewItem)e.Data.GetData(typeof(ListViewItem));

                if (!terrenoAsignado && item.Group != listViewTool.Groups["listViewGroupTerreno"])
                    MessageBox.Show("Debe de establecer un terreno antes de agregar elementos al panel", "Terreno No Establecido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                else if (terrenoAsignado && item.Group == listViewTool.Groups["listViewGroupTerreno"])
                    MessageBox.Show("El terreno ya fue seleccionado", "Terreno Ya Seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                else if (!terrenoAsignado && item.Group == listViewTool.Groups["listViewGroupTerreno"])
                {
                    Image imagen = (Image)item.Tag;

                    terreno = new Terreno(item.Text);
                    Rectangle rect = new Rectangle(0, 0, panelMapa.Width, panelMapa.Height);

                    // Crear un nuevo ObjetoMapa
                    ObjetoMapa elemento = new ObjetoMapa(imagen, rect);
                    terreno.AgregarElemento(elemento); // Agregar el elemento (hoja) al Composite

                    terreno.EnviarAlFondo(elemento); // Enviar el terreno al fondo

                    panelMapa.Invalidate(); // Dibujar el terreno completo

                    terrenoAsignado = true;

                }

                else
                {
                    Image imagen = (Image)item.Tag;

                    Point location = panelMapa.PointToClient(new Point(e.X, e.Y));
                    Rectangle rect = new Rectangle(location, new Size(75, 75));
                    
                    // Crear un nuevo ObjetoMapa
                    IElementoMapa elemento = new ObjetoMapa(imagen, rect);
                    elemento = new Tamaño(elemento, 100, 100, location); // Tamaño

                    terreno.AgregarElemento(elemento); // Agregar el elemento (hoja) al Composite

                    // Dibujar el terreno completo (incluyendo los elementos hijos) en el Panel
                    panelMapa.Invalidate();
                }
            }
        }

        private void panelMapa_Paint(object sender, PaintEventArgs e)
        {
            if (terreno != null)
                terreno.Dibujar(e.Graphics); // Dibujar todos los elementos en el panel
        }
    }
}
