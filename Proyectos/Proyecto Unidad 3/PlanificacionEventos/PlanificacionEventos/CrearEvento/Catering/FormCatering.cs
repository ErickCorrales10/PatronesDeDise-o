using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace PlanificacionEventos
{
    // La clase FormCatering representa un formulario para gestionar el catering de un evento
    public partial class FormCatering : MetroForm
    {
        // Variables privadas para el idioma y tema seleccionados
        private string _idioma;
        private string _tema;

        private FormCrearEvento crearEvento;

        public List<string> lista = new List<string>();         // Lista para almacenar datos de los productos seleccionados

        // Constructor que inicializa el formulario con el idioma, tema y el formulario de creación de evento
        public FormCatering(string idioma, string tema, FormCrearEvento crearEvento)
        {
            InitializeComponent();
            _idioma = idioma;
            _tema = tema;
            this.crearEvento = crearEvento;
        }

        // Método para agregar comida al catering, se validan los campos y se calcula el precio
        private void btnAgregarComida_Click(object sender, EventArgs e)
        {
            decimal precio = 0;
            decimal cantidad;

            if (metroTxtBoxCantidad.Text != "" && metroTxtBoxCantidad.Text != null)
            {
                cantidad = decimal.Parse(metroTxtBoxCantidad.Text);

                // Verificar si se ha seleccionado un item en el ComboBox
                if (metroCBComida.SelectedItem != null)
                {
                    // Obtener el valor seleccionado en el ComboBox
                    string comida = metroCBComida.SelectedItem.ToString();

                    if (comida == "Mini empanadas (de carne, pollo o verduras)")
                        precio = 20;

                    else if (comida == "Bocaditos de jamón y queso")
                        precio = 5;

                    else if (comida == "Tapas variadas (aceitunas, patatas bravas, calamares, etc.)")
                        precio = 10;

                    else if (comida == "Bruschettas (pan tostado con tomate, albahaca y aceite de oliva)")
                        precio = 2;

                    else if (comida == "Guacamole con nachos")
                        precio = 15;

                    else if (comida == "Mini quiches (de espinaca, jamón o queso)")
                        precio = 10;

                    else if (comida == "Rollitos de primavera (fritos o frescos)")
                        precio = 10;

                    else if (comida == "Tacos (con carne, pollo o vegetales)")
                        precio = 12;

                    else if (comida == "Paella (de mariscos, pollo o mixta)")
                        precio = 10;

                    else if (comida == "Carnes asadas (costillas, pechugas de pollo, cerdo a la parrilla)")
                        precio = 10;

                    // Agregar ese valor al DataGridView en una nueva fila
                    dgvComida.Rows.Add(comida, precio, cantidad, precio*cantidad);
                }
                else
                    MessageBox.Show("Por favor, selecciona una opción.");
            }
            else
                MessageBox.Show("Por favor, llena los campos", "Llena todos los campos", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Limpiar los campos de cantidad y selección de comida
            metroTxtBoxCantidad.Text = string.Empty;
            metroTxtBoxCantidad.Refresh();
            metroCBComida.SelectedIndex = -1;
            metroCBComida.Refresh();

        }

        // Método para evitar que se ingresen caracteres a la cantidad de Comida
        private void metroTxtBoxCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        // Método similar para agregar bebidas al catering, con validaciones y cálculo de precio
        private void btnAgregarBebida_Click(object sender, EventArgs e)
        {
            decimal precio = 0;
            decimal cantidad;

            if (metroTxtBoxCantidadBebida.Text != "" && metroTxtBoxCantidadBebida.Text != null)
            {
                cantidad = decimal.Parse(metroTxtBoxCantidadBebida.Text);

                // Verificar si se ha seleccionado un item en el ComboBox
                if (metroCBBebida.SelectedItem != null)
                {
                    // Obtener el valor seleccionado en el ComboBox
                    string bebida = metroCBBebida.SelectedItem.ToString();

                    if (bebida == "Cócteles (mojitos, margaritas, sangría)")
                        precio = 30;

                    else if (bebida == "Jugos naturales (naranja, piña, fresa)")
                        precio = 20;

                    else if (bebida == "Agua con o sin gas")
                        precio = 10;

                    else if (bebida == "Cerveza")
                        precio = 25;

                    else if (bebida == "Vinos (tinto y blanco)")
                        precio = 35;

                    // Agregar ese valor al DataGridView en una nueva fila
                    dgvBebida.Rows.Add(bebida, precio, cantidad, precio * cantidad);
                }
                else
                    MessageBox.Show("Por favor, selecciona una opción.");
            }
            else
                MessageBox.Show("Por favor, llena los campos", "Llena todos los campos", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            metroTxtBoxCantidadBebida.Text = string.Empty;
            metroTxtBoxCantidadBebida.Refresh();
            metroCBBebida.SelectedIndex = -1;
            metroCBBebida.Refresh();

        }

        // Método para evitar que se ingresen caracteres a la cantidad de Bebidas
        private void metroTxtBoxCantidadBebida_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        // Método para evitar que se ingresen caracteres a la cantidad de Postres
        private void metroTxtBoxCantidadPostres_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        // Método similar para agregar postres al catering
        private void btnAgregarPostres_Click(object sender, EventArgs e)
        {
            decimal precio = 0;
            decimal cantidad;

            if (metroTxtBoxCantidadPostres.Text != "" && metroTxtBoxCantidadPostres.Text != null)
            {
                cantidad = decimal.Parse(metroTxtBoxCantidadPostres.Text);

                // Verificar si se ha seleccionado un item en el ComboBox
                if (metroCBPostres.SelectedItem != null)
                {
                    // Obtener el valor seleccionado en el ComboBox
                    string postre = metroCBPostres.SelectedItem.ToString();

                    if (postre == "Pasteles individuales (de chocolate, vainilla, frutas)")
                        precio = 30;

                    else if (postre == "Galletas (de avena, chocolate o almendras)")
                        precio = 10;

                    else if (postre == "Frutas frescas (sandía, melón, fresas, piña)")
                        precio = 15;

                    else if (postre == "Tarta de limón o chocolate")
                        precio = 25;

                    else if (postre == "Helados")
                        precio = 20;

                    else if (postre == "Cheesecake con frutas o mermelada")
                        precio = 30;

                    // Agregar ese valor al DataGridView en una nueva fila
                    dgvPostres.Rows.Add(postre, precio, cantidad, precio * cantidad);
                }
                else
                    MessageBox.Show("Por favor, selecciona una opción.");
            }
            else
                MessageBox.Show("Por favor, llena los campos", "Llena todos los campos", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            metroTxtBoxCantidadPostres.Text = string.Empty;
            metroTxtBoxCantidadPostres.Refresh();
            metroCBPostres.SelectedIndex = -1;
            metroCBPostres.Refresh();
        }

        // Métodos para evitar que se ingresen caracteres no numéricos en los campos de cantidad de postres, bebidas, etc.
        private void metroTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void FormCatering_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("No has agregado el catering\n\t¿Quieres regresar?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                this.Hide();

            else
            { }    
        }

        // Método para guardar el catering y las listas de productos seleccionados
        private void btnGuardarCatering_Click(object sender, EventArgs e)
        {
            string numeroMeseros;

            // Verificar que al menos se haya agregado un producto de cada tipo (comida, bebida, postre)
            if (dgvBebida.Rows.Count > 1 || dgvComida.Rows.Count > 1 || dgvPostres.Rows.Count > 1)
            {
                // Obtener las listas de productos para cada categoría
                List<Producto> listaProductosComida = ObtenerListaProductosComida();
                List<Producto> listaProductosBebida = ObtenerListaProductosBebida(); 
                List<Producto> listaProductosPostres = ObtenerListaProductosPostres();

                if (metroTxtBoxMeseros.Text == "" || metroTxtBoxMeseros.Text == null)
                    numeroMeseros = "0";
                else
                    numeroMeseros = metroTxtBoxMeseros.Text;

                // Llamar al método de guardar catering en el formulario de creación de evento
                crearEvento.GuardarCatering(listaProductosComida, listaProductosBebida, listaProductosPostres, numeroMeseros);
                this.Hide();
            }
            else
                MessageBox.Show("Las listas están vacías!!!", "Error: Falta de catering", MessageBoxButtons.OK, MessageBoxIcon.Error);

            
        }

        // Métodos para obtener las listas de productos (comida, bebida y postres) desde los DataGridView
        private List<Producto> ObtenerListaProductosComida()
        {
            var listaProductos = new List<Producto>();

            foreach (DataGridViewRow row in dgvComida.Rows)
            {
                if (row.Cells["comidaa"].Value != null &&
                    row.Cells["precio"].Value != null &&
                    row.Cells["cantidad"].Value != null)
                {
                    var producto = new Producto
                    {
                        Nombre = row.Cells["comidaa"].Value.ToString(),
                        Precio = Convert.ToDecimal(row.Cells["precio"].Value),
                        Cantidad = Convert.ToDecimal(row.Cells["cantidad"].Value)
                    };
                    listaProductos.Add(producto);
                }
            }

            return listaProductos;
        }

        private List<Producto> ObtenerListaProductosBebida()
        {
            var listaProductos = new List<Producto>();

            foreach (DataGridViewRow row in dgvBebida.Rows)
            {
                if (row.Cells["bebida"].Value != null &&
                    row.Cells["precioBebida"].Value != null &&
                    row.Cells["cantidadBebida"].Value != null)
                {
                    var producto = new Producto
                    {
                        Nombre = row.Cells["bebida"].Value.ToString(),
                        Precio = Convert.ToDecimal(row.Cells["precioBebida"].Value),
                        Cantidad = Convert.ToDecimal(row.Cells["cantidadBebida"].Value)
                    };
                    listaProductos.Add(producto);
                }
            }

            return listaProductos;
        }

        private List<Producto> ObtenerListaProductosPostres()
        {
            var listaProductos = new List<Producto>();

            foreach (DataGridViewRow row in dgvPostres.Rows)
            {
                if (row.Cells["postre"].Value != null &&
                    row.Cells["precioPostre"].Value != null &&
                    row.Cells["cantidadPostre"].Value != null)
                {
                    var producto = new Producto
                    {
                        Nombre = row.Cells["postre"].Value.ToString(),
                        Precio = Convert.ToDecimal(row.Cells["precioPostre"].Value),
                        Cantidad = Convert.ToDecimal(row.Cells["cantidadPostre"].Value)
                    };
                    listaProductos.Add(producto);
                }
            }

            return listaProductos;
        }
    }
}
