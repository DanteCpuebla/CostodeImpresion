using System.Diagnostics;
using System.Drawing.Printing;
using PreciodeImpresion.Procesadores;
using PdfiumViewer;

namespace PreciodeImpresion


{
    public partial class Inicio : Form
    {
        decimal totalGlobal = 0;
        bool modoColor = true;
        bool modoBN = true;
        private string ultimaImpresoraSeleccionada = ""; // Variable para guardar la última impresora seleccionada
        List<string> archivosProcesados = new List<string>(); // Nueva lista para almacenar archivos
        private readonly List<IProcesadorArchivo> procesadores = new()
        {
            new ProcesadorPdf(),
            new ProcesadorImagen()
        };


        public Inicio()
        {
            InitializeComponent();
            CargarImpresoras();
            panelDrop.AllowDrop = true;
            panelDrop.DragEnter += PanelDrop_DragEnter;
            panelDrop.DragDrop += PanelDrop_DragDrop;



        }
        //---------------------------------------Calcular el precio de la impresiones---------------------------------------------------------

        //Este boton me ayuda a cambiar el precio de las paginas a color
        private void btnColor_Click(object sender, EventArgs e)
        {
            modoColor = true;
            btnColor.BackColor = Color.LightBlue;
            btnBlack.BackColor = SystemColors.Control;
            RecalcularTodosLosPrecios();
        }

        //Este boton me ayuda a cambiar el precio de la paginas a blanco y negro

        private void btnBlack_Click(object sender, EventArgs e)
        {
            modoColor = false;
            btnBlack.BackColor = Color.LightBlue;
            btnColor.BackColor = SystemColors.Control;
            RecalcularTodosLosPrecios();
        }

        //Este metodo me ayuda a hacer los calculos dependiendo si es a color o blanco y negro
        private void RecalcularTodosLosPrecios()
        {
            listBoxArchivos.Items.Clear();
            totalGlobal = 0;

            foreach (string ruta in archivosProcesados) // Mismo nombre aquí
            {
                ProcesarArchivo(ruta);
                AjustarAnchoListBox();
            }
        }
        //Este metodo me ayuda a que los archivos que se arrastren al panel se guarden para su calculo
        private void PanelDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        //Este metodo me guarda los datos del archivo que se arrastro. tambien me ayuda a que solo se ingresen pdf's por el momento asi queda
        //Espero seguir el desarrollo para mas tipos de formatos como words, excels, imagenes, etc.

        private void PanelDrop_DragDrop(object sender, DragEventArgs e)
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop)!;

            foreach (string ruta in archivos)
            {
                if (Directory.Exists(ruta))
                    continue;

                if (procesadores.Any(procesador => procesador.PuedeProcesar(ruta)))
                {
                    archivosProcesados.Add(ruta);
                    ProcesarArchivo(ruta);
                }
                else
                {
                    MessageBox.Show(
                        $"El formato '{Path.GetExtension(ruta)}' aun no es compatible.\n\n" +
                        "Formatos admitidos: PDF, JPG, JPEG, PNG, BMP, GIF, TIF y TIFF.",
                        "Formato no compatible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
        private void ProcesarArchivo(string ruta)
        {
            string nombreArchivo = Path.GetFileName(ruta);
            string nombreMostrado = TruncarNombreArchivo(nombreArchivo, 10); // ajusta el largo deseado

            decimal totalArchivo;

            try
            {
                totalArchivo = CalcularPrecioArchivo(ruta, nombreArchivo);
            }
            catch (Exception ex)
            {
                archivosProcesados.Remove(ruta);
                MessageBox.Show(
                    $"No fue posible procesar '{nombreArchivo}'.\n\n{ex.Message}",
                    "Error al procesar archivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            totalGlobal += totalArchivo;

            listBoxArchivos.Items.Add($"{nombreMostrado} - TOTAL: ${totalArchivo:F2}");
            listBoxArchivos.Items.Add("---------------------------------");
            ActualizarTotal();
        }
        private string TruncarNombreArchivo(string nombre, int maxLongitud)
        {
            if (nombre.Length <= maxLongitud)
                return nombre;
            return nombre.Substring(0, maxLongitud - 3) + "...";
        }

        private void ActualizarTotal()
        {
            AjustarAnchoListBox();
            lblPrecio.Text = $"Total: ${totalGlobal:F2}";
        }

        private decimal CalcularPrecioArchivo(string ruta, string nombreArchivo)
        {
            IProcesadorArchivo procesador = procesadores.First(procesador => procesador.PuedeProcesar(ruta));

            EliminarEntradasAnteriores(nombreArchivo);

            decimal totalArchivo = procesador.Procesar(
                ruta,
                image =>
                {
                    float densidad = CalcularDensidadMedia(image);
                    Debug.WriteLine($"Densidad: {densidad:F2}");
                    return CalcularPrecioPorDensidad(densidad);
                },
                (numeroPagina, precioPagina) =>
                    MostrarPrecioPagina(nombreArchivo, numeroPagina, precioPagina));

            MostrarTotalArchivo(nombreArchivo, totalArchivo);
            return totalArchivo;
        }

        private decimal CalcularPrecioPDFConDensidad(string rutaPDF, string nombreArchivo)
        {
            using (var documento = PdfDocument.Load(rutaPDF))
            {
                decimal totalArchivo = 0;

                // Limpiar entradas previas de este archivo
                EliminarEntradasAnteriores(nombreArchivo);

                for (int i = 0; i < documento.PageCount; i++)
                {
                    using (var image = documento.Render(i, 300, 300, true))
                    {
                        float densidad = CalcularDensidadMedia(image);
                        Debug.WriteLine($"Página {i + 1} - Densidad: {densidad:F2}");
                        decimal precioPagina = CalcularPrecioPorDensidad(densidad);
                        totalArchivo += precioPagina;

                        // Mostrar precio por página
                        MostrarPrecioPagina(nombreArchivo, i + 1, precioPagina);
                    }
                }

                // Mostrar total del archivo
                MostrarTotalArchivo(nombreArchivo, totalArchivo);

                return totalArchivo;
            }
        }
        // Nuevos métodos auxiliares
        private void EliminarEntradasAnteriores(string nombreArchivo)
        {
            var itemsAEliminar = listBoxArchivos.Items.Cast<string>()
                .Where(item => item.StartsWith(nombreArchivo))
                .ToList();

            foreach (var item in itemsAEliminar)
            {
                listBoxArchivos.Items.Remove(item);
            }
        }

        private void MostrarPrecioPagina(string nombreArchivo, int numeroPagina, decimal precio)
        {
            string modo = modoColor ? "Color" : "B/N";
            listBoxArchivos.Items.Add($"{nombreArchivo} - Pág {numeroPagina} ({modo}): ${precio}");
        }
        private void MostrarTotalArchivo(string nombreArchivo, decimal total)
        {
            listBoxArchivos.Items.Add($"→ TOTAL {nombreArchivo}: ${total}");
            listBoxArchivos.Items.Add("------------------------------");
        }


        private float CalcularDensidadMedia(Image image)
        {
            float suma = 0;
            int total = 0;

            using (Bitmap bmp = new Bitmap(image))
            {
                for (int y = 0; y < bmp.Height; y += 2)
                {
                    for (int x = 0; x < bmp.Width; x += 2)
                    {
                        Color pixel = bmp.GetPixel(x, y);

                        bool esFondoBlanco =
                            pixel.R >= 250 &&
                            pixel.G >= 250 &&
                            pixel.B >= 250;

                        if (!esFondoBlanco)
                        {
                            float gris = (pixel.R + pixel.G + pixel.B) / 3f;
                            float oscuridad = 1f - (gris / 255f);
                            float saturacion = CalcularSaturacion(pixel);

                            suma += oscuridad * 3.3f + saturacion * 1.8f;
                        }

                        total++; // El fondo cuenta como densidad cero
                    }
                }
            }

            if (total == 0) return 0; // todo era blanco
            return suma / total;
        }

        // Calcula cuán saturado es un color (0=gris, 1=color puro)
        private float CalcularSaturacion(Color color)
        {
            float max = Math.Max(color.R, Math.Max(color.G, color.B));
            float min = Math.Min(color.R, Math.Min(color.G, color.B));
            return max == 0 ? 0 : (max - min) / max;
        }

        private decimal CalcularPrecioPorDensidad(float densidad)
        {
            densidad = Math.Max(0, Math.Min(1, densidad));

            // Rangos de precios
            decimal precioMinimo = modoBN ? 3.00m : 1.00m;
            decimal precioMaximo = modoColor ? 7.00m : 3.00m;

            // Calcular precio proporcional y redondear
            decimal precio = precioMinimo + (decimal)densidad * (precioMaximo - precioMinimo);
            return Math.Round(precio, 0, MidpointRounding.AwayFromZero);
        }

        private void listBoxArchivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listBoxArchivos.HorizontalExtent = listBoxArchivos.Items.Cast<string>()
            //     .Select(item => TextRenderer.MeasureText(item, listBoxArchivos.Font).Width)
            //        .Max();
        }
        //Este metodo me ayuda a ajustar el tamaño del texto en el texlist
        private void AjustarAnchoListBox()
        {
            int ancho = listBoxArchivos.Items.Cast<string>()
                .Select(item => TextRenderer.MeasureText(item, listBoxArchivos.Font).Width)
                .DefaultIfEmpty(0)
                .Max();

            listBoxArchivos.HorizontalScrollbar = true;
            listBoxArchivos.HorizontalExtent = ancho + 20;
        }
        //Este boton se usa para limpiar el contenido de la checklist---------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            archivosProcesados.Clear();
            listBoxArchivos.Items.Clear();
            totalGlobal = 0;
            ActualizarTotal();
        }
        //---------------------------------------Calcular el precio de la impresiones---------------------------------------------------------


        //---------------------------------------Manejo de la impresoras---------------------------------------------------------
        private void CargarImpresoras()
        {
            cbImpresoras.Items.Add("Seleccione una impresora");
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                cbImpresoras.Items.Add(printer); // Agrega cada impresora al ComboBox
            }

            cbImpresoras.SelectedIndex = 0; // Selección inicial: espacio vacío
        }
        private void cbImpresoras_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbImpresoras.SelectedItem != null && cbImpresoras.SelectedItem.ToString() != "" || cbImpresoras.SelectedItem.ToString() != "Seleccione una impresora")
            {
                // Si se selecciona una impresora válida, actualizamos la última selección
                ultimaImpresoraSeleccionada = cbImpresoras.SelectedItem.ToString();

            }
            else
            {
                // Si se intenta seleccionar el espacio vacío, restauramos la última selección
                cbImpresoras.SelectedIndexChanged -= cbImpresoras_SelectedIndexChanged; // Desactivamos temporalmente el evento
                cbImpresoras.SelectedItem = ultimaImpresoraSeleccionada;
                cbImpresoras.SelectedIndexChanged += cbImpresoras_SelectedIndexChanged; // Reactivamos el evento
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            notifyIcon1.Visible = true;
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
        }

      
        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.FormClosing += Form1_FormClosing;
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;        // Cancela el cierre real
                this.Hide();            // Oculta la ventana
                notifyIcon1.Visible = true;

                // (opcional) mensaje emergente desde el ícono
                notifyIcon1.ShowBalloonTip(1000, "Sigo ejecutándose", "La aplicación sigue en segundo plano.", ToolTipIcon.Info);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon1.Visible = false; // opcional, para quitar el ícono antes de salir
            Application.Exit();
        }
    }
}