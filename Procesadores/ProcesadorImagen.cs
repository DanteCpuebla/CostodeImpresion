using System.Drawing.Imaging;

namespace PreciodeImpresion.Procesadores
{
    internal sealed class ProcesadorImagen : IProcesadorArchivo
    {
        private static readonly HashSet<string> Extensiones = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"
        };

        public bool PuedeProcesar(string ruta) => Extensiones.Contains(Path.GetExtension(ruta));

        public decimal Procesar(string ruta, Func<Image, decimal> calcularPrecioPagina,
            Action<int, decimal> paginaProcesada)
        {
            using var imagenOriginal = Image.FromFile(ruta);
            string extension = Path.GetExtension(ruta);
            bool esTiff = extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) ||
                          extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase);
            int numeroPaginas = esTiff ? imagenOriginal.GetFrameCount(FrameDimension.Page) : 1;
            decimal total = 0;

            for (int i = 0; i < numeroPaginas; i++)
            {
                if (esTiff)
                    imagenOriginal.SelectActiveFrame(FrameDimension.Page, i);

                using var pagina = new Bitmap(imagenOriginal);
                decimal precio = calcularPrecioPagina(pagina);
                total += precio;
                paginaProcesada(i + 1, precio);
            }

            return total;
        }
    }
}
