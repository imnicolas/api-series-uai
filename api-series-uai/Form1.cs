using BLL;
using Entity;
using Microsoft.VisualBasic;

namespace api_series_uai
{
    public partial class Form1 : Form
    {
        PeliculaService pelicula = new PeliculaService();
        CategoriaService categoria = new CategoriaService();

        public Form1()
        {
            InitializeComponent();

            // Inicializar View de Peliculas y Combobox de Categorias
            InicializarViewPeliculas();
        }

        // 1) Dar de alta una Pelicula
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                CargarPelicula();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al dar de alta la pelicula: " + ex.Message);
            }
        }

        public void CargarPelicula()
        {
            if (!ValidateInputs()) return;

            Pelicula nuevaPelicula = new Pelicula();

            // Obtener la categoría seleccionada del combobox
            Categoria categoriaSeleccionada = categoria.VerTodasLasCategorias()
                .FirstOrDefault(c => c.Id == (int)comboBox1.SelectedValue);

            if (categoriaSeleccionada == null)
            {
                MessageBox.Show("La categoría seleccionada no es válida.");
                return;
            }

            nuevaPelicula.Categoria = categoriaSeleccionada;
            nuevaPelicula.Titulo = textBox1.Text;
            nuevaPelicula.Descripcion = textBox2.Text;
            nuevaPelicula.AnioLanzamiento = int.Parse(textBox3.Text);
            nuevaPelicula.Duracion = decimal.Parse(textBox4.Text);
            nuevaPelicula.Calificacion = int.Parse(textBox5.Text);
            nuevaPelicula.FechaAlta = DateTime.Now;
            pelicula.DarDeAltaPelicula(nuevaPelicula);
            InicializarViewPeliculas();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(textBox1.Text) || textBox1.Text.Length < 5)
            {
                MessageBox.Show("El título no puede estar vacío y debe tener más de 5 caracteres.");
                return false;
            }

            if (string.IsNullOrEmpty(textBox2.Text) || textBox2.Text.Length < 15)
            {
                MessageBox.Show("La descripción no puede estar vacía y debe tener más de 15 caracteres.");
                return false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione una categoría válida.");
                return false;
            }
            int anioActual = DateTime.Now.Year;
            if (!int.TryParse(textBox3.Text, out int anioLanzamiento) || anioLanzamiento < 1970 || anioLanzamiento > anioActual)
            {
                MessageBox.Show($"El año de lanzamiento debe ser un número entre 1970 y {anioActual}.");
                return false;
            }
            if (!decimal.TryParse(textBox4.Text, out decimal duracion) || duracion < 1 || duracion > 4)
            {
                MessageBox.Show("La duración debe ser un número entre 1 y 4 horas.");
                return false;
            }
            if (!int.TryParse(textBox5.Text, out int calificacion) || calificacion < 0 || calificacion > 5)
            {
                MessageBox.Show("La calificación debe ser un número entre 0 y 5.");
                return false;
            }
            return true;
        }

        // 2) Eliminar una Pelicula
        private void button2_Click(object sender, EventArgs e)
        {
            string idPelicula = textBox6.Text.Trim();
            if (string.IsNullOrEmpty(idPelicula))
            {
                MessageBox.Show("Por favor, ingrese un ID de película válido.");
                return;
            }
            int idPeli = int.Parse(textBox6.Text);

            try
            {
                EliminarPelicula(idPeli);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la pelicula: " + ex.Message);
            }
        }

        public void EliminarPelicula(int idPelicula)
        {
            pelicula.EliminarPelicula(idPelicula);
            InicializarViewPeliculas();
        }

        // 3) Modificar la calificacion de una pelicula
        private void button3_Click(object sender, EventArgs e)
        {

            // validar ID
            if (string.IsNullOrEmpty(textBox7.Text))
            {
                MessageBox.Show("Por favor, ingrese un ID de película válido.");
                return;
            }
            int idPeli = int.Parse(textBox7.Text);

            string clasificacion = Interaction.InputBox(
                "Ingrese la nueva clasificacion: ",
                "Modificar Calificación de Película",
                "");

            if (string.IsNullOrEmpty(clasificacion))
            {
                MessageBox.Show("Por favor, ingrese una nueva calificación válida.");
                return;
            }
            int nuevaCalificacion = int.Parse(clasificacion);

            try
            {
                ModificarCalificacionDePelicula(idPeli, nuevaCalificacion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar la calificacion de la pelicula: " + ex.Message);
            }
        }

        public void ModificarCalificacionDePelicula(int idPeli, int nuevaCalificacion)
        {
            pelicula.ModificarCalificacionDePelicula(idPeli, nuevaCalificacion);
            InicializarViewPeliculas();
        }

        public void InicializarViewPeliculas()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = pelicula.VerTodasLasPeliculas();

            // Ocultar columnas innecesarias si existen
            if (dataGridView1.Columns["IdPelicula"] != null)
            {
                dataGridView1.Columns["IdPelicula"].HeaderText = "ID";
            }

            // Inicializar el comboBox de las categorias
            comboBox1.DataSource = categoria.VerTodasLasCategorias();
            comboBox1.DisplayMember = "Descripcion";
            comboBox1.ValueMember = "Id";
            comboBox1.SelectedIndex = -1;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Agrega Pelicula a la lista de borrador
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs()) return;

                Pelicula nuevaPelicula = new Pelicula();

                Categoria categoriaSeleccionada = categoria.VerTodasLasCategorias()
                    .FirstOrDefault(c => c.Id == (int)comboBox1.SelectedValue);

                if (categoriaSeleccionada == null)
                {
                    MessageBox.Show("La categoría seleccionada no es válida.");
                    return;
                }

                nuevaPelicula.Categoria = categoriaSeleccionada;
                nuevaPelicula.Titulo = textBox1.Text;
                nuevaPelicula.Descripcion = textBox2.Text;
                nuevaPelicula.AnioLanzamiento = int.Parse(textBox3.Text);
                nuevaPelicula.Duracion = decimal.Parse(textBox4.Text);
                nuevaPelicula.Calificacion = int.Parse(textBox5.Text);
                nuevaPelicula.FechaAlta = DateTime.Now;

                // Agregar al borrador en memoria (no se guarda en BD )
                pelicula.AgregarPeliculaABorrador(nuevaPelicula);

                int cantidadEnBorrador = pelicula.ObtenerCantidadEnBorrador();
                MessageBox.Show($"Pelicula agregada al borrador exitosamente.\nTotal en borrador: {cantidadEnBorrador}", 
                    "Borrador", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCamposFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar película al borrador: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Boton Persiste todos los elementos del borrador en BD
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidadEnBorrador = pelicula.ObtenerCantidadEnBorrador();

                if (cantidadEnBorrador == 0)
                {
                    MessageBox.Show("No hay películas en el borrador para persistir.", 
                        "Borrador vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pedir confirmacion al usuario
                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro que desea guardar {cantidadEnBorrador} película(s) en la base de datos?\n\n" +
                    "Esta operación se realizará en una transacción. Si alguna falla, ninguna se guardará.",
                    "Confirmar persistencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    pelicula.PersistirBorrador();

                    MessageBox.Show($"{cantidadEnBorrador} película(s) guardada(s) exitosamente en la base de datos.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    InicializarViewPeliculas();

                    LimpiarCamposFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al persistir el borrador: {ex.Message}\n\n" +
                    "IMPORTANTE: Ninguna película fue guardada debido al error. " +
                    "El borrador permanece intacto.",
                    "Error en transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para limpiar los campos del formulario
        private void LimpiarCamposFormulario()
        {
            textBox1.Clear(); // Título
            textBox2.Clear(); // Descripción
            textBox3.Clear(); // Año
            textBox4.Clear(); // Duración
            textBox5.Clear(); // Calificación
            comboBox1.SelectedIndex = -1; // Categoría
            textBox1.Focus();
        }
    }
}
