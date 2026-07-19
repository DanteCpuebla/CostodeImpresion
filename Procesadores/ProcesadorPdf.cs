using PdfiumViewer;

namespace PreciodeImpresion.Procesadores
{
    internal sealed class ProcesadorPdf : IProcesadorArchivo
    {
        public bool PuedeProcesar(string ruta) =>
            string.Equals(Path.GetExtension(ruta), ".pdf", StringComparison.OrdinalIgnoreCase);

        public decimal Procesar(string ruta, Func<Image, decimal> calcularPrecioPagina,
            Action<int, decimal> paginaProcesada)
        {
            using var documento = PdfDocument.Load(ruta);
            decimal total = 0;

            for (int i = 0; i < documento.PageCount; i++)
            {
                using var imagen = documento.Render(i, 300, 300, true);
                decimal precio = calcularPrecioPagina(imagen);
                total += precio;
                paginaProcesada(i + 1, precio);
            }

            return total;
        }
    }
}
