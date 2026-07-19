namespace PreciodeImpresion.Procesadores
{
    internal interface IProcesadorArchivo
    {
        bool PuedeProcesar(string ruta);

        decimal Procesar(
            string ruta,
            Func<Image, decimal> calcularPrecioPagina,
            Action<int, decimal> paginaProcesada);
    }
}
