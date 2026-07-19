namespace PreciodeImpresion.Modelos
{
    internal enum ModoImpresion
    {
        BlancoNegro,
        Color
    }

    internal sealed class TrabajoImpresion
    {
        public required string RutaArchivo { get; init; }
        public required string NombreArchivo { get; init; }
        public required ModoImpresion Modo { get; init; }
        public required decimal PrecioCalculado { get; init; }
        public required int NumeroPaginas { get; init; }
    }
}
