using System.Drawing.Imaging;
using System.Drawing.Printing;
using PdfiumViewer;
using PreciodeImpresion.Modelos;

namespace PreciodeImpresion.Impresion
{
    internal sealed class ServicioImpresion
    {
        public bool ValidarImpresora(string nombreImpresora, bool requiereColor, out string mensaje)
        {
            var configuracion = new PrinterSettings { PrinterName = nombreImpresora };
            if (!configuracion.IsValid)
            {
                mensaje = "La impresora seleccionada no esta disponible o no es valida.";
                return false;
            }
            if (requiereColor && !configuracion.SupportsColor)
            {
                mensaje = "La impresora seleccionada no admite impresion a color.";
                return false;
            }
            mensaje = string.Empty;
            return true;
        }

        public void Imprimir(TrabajoImpresion trabajo, string nombreImpresora)
        {
            string extension = Path.GetExtension(trabajo.RutaArchivo);
            if (extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                ImprimirPdf(trabajo, nombreImpresora);
            else
                ImprimirImagen(trabajo, nombreImpresora);
        }

        private static void ImprimirPdf(TrabajoImpresion trabajo, string nombreImpresora)
        {
            using var pdf = PdfDocument.Load(trabajo.RutaArchivo);
            using PrintDocument documento = pdf.CreatePrintDocument();
            ConfigurarDocumento(documento, trabajo, nombreImpresora);
            documento.Print();
        }

        private static void ImprimirImagen(TrabajoImpresion trabajo, string nombreImpresora)
        {
            using var imagen = Image.FromFile(trabajo.RutaArchivo);
            string extension = Path.GetExtension(trabajo.RutaArchivo);
            bool esTiff = extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) ||
                          extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase);
            int paginas = esTiff ? imagen.GetFrameCount(FrameDimension.Page) : 1;
            int paginaActual = 0;

            using var documento = new PrintDocument();
            ConfigurarDocumento(documento, trabajo, nombreImpresora);
            documento.PrintPage += (_, e) =>
            {
                if (esTiff)
                    imagen.SelectActiveFrame(FrameDimension.Page, paginaActual);
                Rectangle destino = AjustarProporcionalmente(imagen.Size, e.MarginBounds);
                e.Graphics!.DrawImage(imagen, destino);
                paginaActual++;
                e.HasMorePages = paginaActual < paginas;
            };
            documento.Print();
        }

        private static void ConfigurarDocumento(PrintDocument documento, TrabajoImpresion trabajo,
            string nombreImpresora)
        {
            bool imprimirColor = trabajo.Modo == ModoImpresion.Color;
            documento.DocumentName = trabajo.NombreArchivo;
            documento.PrinterSettings.PrinterName = nombreImpresora;
            documento.DefaultPageSettings.Color = imprimirColor;
            documento.PrintController = new StandardPrintController();
            documento.QueryPageSettings += (_, e) => e.PageSettings.Color = imprimirColor;
        }

        private static Rectangle AjustarProporcionalmente(Size imagen, Rectangle area)
        {
            float escala = Math.Min(area.Width / (float)imagen.Width, area.Height / (float)imagen.Height);
            int ancho = (int)(imagen.Width * escala);
            int alto = (int)(imagen.Height * escala);
            int x = area.X + (area.Width - ancho) / 2;
            int y = area.Y + (area.Height - alto) / 2;
            return new Rectangle(x, y, ancho, alto);
        }
    }
}
