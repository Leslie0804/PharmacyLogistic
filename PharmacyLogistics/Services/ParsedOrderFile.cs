namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Archivo de importación ya revisado: cuántos pedidos traía, cuáles son válidos y cuáles se rechazaron por
    /// datos del propio archivo (guía repetida en el archivo, farmacia o medicamento inexistente, etc.).
    /// </summary>
    public sealed class ParsedOrderFile
    {
        private readonly OrderImportLine[] validLines;
        private readonly ImportRejection[] rejections;

        /// <summary>Guarda copias de las líneas válidas y de los rechazos. Tiempo O(n), espacio O(n).</summary>
        /// <exception cref="ArgumentNullException">Si alguno de los arreglos es nulo.</exception>
        public ParsedOrderFile(int totalCount, OrderImportLine[] validLines, ImportRejection[] rejections)
        {
            TotalCount = totalCount;
            this.validLines = (OrderImportLine[])(validLines ?? throw new ArgumentNullException(
                nameof(validLines), "Se necesitan las líneas válidas.")).Clone();
            this.rejections = (ImportRejection[])(rejections ?? throw new ArgumentNullException(
                nameof(rejections), "Se necesitan los rechazos.")).Clone();
        }

        /// <summary>Número de pedidos que traía el archivo (válidos o no).</summary>
        public int TotalCount { get; }

        /// <summary>Copia de las líneas válidas, en el orden del archivo. Tiempo O(v), espacio O(v).</summary>
        public OrderImportLine[] GetValidLines() => (OrderImportLine[])validLines.Clone();

        /// <summary>Copia de los rechazos, en orden de línea. Tiempo O(r), espacio O(r).</summary>
        public ImportRejection[] GetRejections() => (ImportRejection[])rejections.Clone();
    }
}
