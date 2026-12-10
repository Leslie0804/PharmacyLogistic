using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Importa pedidos desde un archivo JSON al buffer de recepción, igual que si se registraran a mano. Reglas:
    /// si el archivo trae más pedidos de los que caben en el buffer, se rechaza completo; una línea con guía
    /// repetida (en el archivo o contra las ya registradas), datos inválidos o sin existencia suficiente se rechaza
    /// sola y las demás continúan.
    /// </summary>
    /// <remarks>
    /// Solo coordina: <see cref="IJsonFileStore"/> lee el archivo, <see cref="OrderFileParser"/> revisa sus datos y
    /// <see cref="DispatchService"/> surte y recibe los pedidos (SRP). Con el buffer dinámico del programa, que no
    /// tiene límite, el rechazo por capacidad solo ocurre con un buffer estático (se demuestra en las pruebas).
    /// </remarks>
    public sealed class OrderImportService
    {
        private readonly IJsonFileStore fileStore;
        private readonly OrderFileParser parser;
        private readonly DispatchService dispatchService;

        /// <summary>Crea el importador con sus colaboradores. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si algún colaborador es nulo.</exception>
        public OrderImportService(IJsonFileStore fileStore, OrderFileParser parser, DispatchService dispatchService)
        {
            this.fileStore = fileStore ?? throw new ArgumentNullException(
                nameof(fileStore), "El importador necesita quién lea el archivo.");
            this.parser = parser ?? throw new ArgumentNullException(
                nameof(parser), "El importador necesita el revisor de pedidos.");
            this.dispatchService = dispatchService ?? throw new ArgumentNullException(
                nameof(dispatchService), "El importador necesita el servicio de despacho.");
        }

        /// <summary>
        /// Importa el archivo. Tiempo O(n·(r² + r·b²)), espacio O(n·r·b), n = pedidos, r = renglones, b = lotes.
        /// </summary>
        /// <exception cref="JsonFileException">Si el archivo no existe o su JSON es inválido.</exception>
        /// <exception cref="DispatchException">
        /// Si el archivo no trae la lista de pedidos o trae más pedidos de los que caben en el buffer.
        /// </exception>
        public OrderImportResult Import(string filePath)
        {
            ParsedOrderFile parsed = parser.Parse(fileStore.Load<OrderImportFile>(filePath));
            if (!dispatchService.CanReceive(parsed.TotalCount))
            {
                throw new DispatchException(
                    "importar los pedidos",
                    $"el archivo trae {parsed.TotalCount} pedido(s) y no caben en el buffer de recepción; " +
                    "no se importó ninguno");
            }

            OrderImportResult received = dispatchService.ImportOrders(parsed.GetValidLines());
            return new OrderImportResult(
                received.GetAccepted(), MergeByLine(parsed.GetRejections(), received.GetRejected()));
        }

        // Une dos listas de rechazos ya ordenadas por línea en una sola lista ordenada (mezcla de MergeSort).
        private static ImportRejection[] MergeByLine(ImportRejection[] first, ImportRejection[] second)
        {
            var merged = new LinkedSequence<ImportRejection>();
            int firstIndex = 0;
            int secondIndex = 0;
            while (firstIndex < first.Length || secondIndex < second.Length)
            {
                bool takeFirst = secondIndex == second.Length
                    || (firstIndex < first.Length && first[firstIndex].LineNumber <= second[secondIndex].LineNumber);
                merged.Add(takeFirst ? first[firstIndex++] : second[secondIndex++]);
            }

            return merged.ToArray();
        }
    }
}
