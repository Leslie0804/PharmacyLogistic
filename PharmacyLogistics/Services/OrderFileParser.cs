using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Revisa el contenido de un archivo de importación y convierte cada pedido válido en una
    /// <see cref="OrderImportLine"/>. Una línea con datos inválidos se rechaza sola, con su motivo, y las demás
    /// continúan. Solo valida datos del archivo; la existencia y las guías ya registradas las valida el despacho.
    /// </summary>
    public sealed class OrderFileParser
    {
        private const string MissingValue = "(vacío)";

        private readonly MedicineCatalog catalog;
        private readonly IHashTable<string, DistributionNode> pharmaciesById =
            new ChainedHashTable<string, DistributionNode>(new PolynomialStringHash());

        /// <summary>
        /// Crea el revisor con el catálogo y las farmacias de la red. Tiempo O(f), espacio O(f), f = farmacias.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el catálogo o las farmacias son nulos.</exception>
        /// <exception cref="DomainValidationException">Si algún nodo no es una farmacia.</exception>
        public OrderFileParser(MedicineCatalog catalog, DistributionNode[] pharmacies)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(
                nameof(catalog), "El revisor de pedidos necesita el catálogo.");
            foreach (DistributionNode pharmacy in pharmacies ?? throw new ArgumentNullException(
                nameof(pharmacies), "El revisor de pedidos necesita las farmacias."))
            {
                pharmaciesById.Add(DomainRules.RequirePharmacy(pharmacy, "farmacia de la red").Id, pharmacy);
            }
        }

        /// <summary>
        /// Revisa todas las líneas del archivo. Tiempo O(n·r) promedio, espacio O(n·r), n = pedidos, r = renglones.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el archivo es nulo.</exception>
        /// <exception cref="DispatchException">Si el archivo no trae la lista "pedidos".</exception>
        public ParsedOrderFile Parse(OrderImportFile file)
        {
            OrderImportRecord[] records = RequireRecords(file);
            var validLines = new LinkedSequence<OrderImportLine>();
            var rejections = new LinkedSequence<ImportRejection>();
            var firstLineByTracking = new ChainedHashTable<string, int>(new PolynomialStringHash());
            for (int index = 0; index < records.Length; index++)
            {
                var context = new LineContext(index + 1, firstLineByTracking, validLines);
                TryParseLine(records[index], context, rejections);
            }

            return new ParsedOrderFile(records.Length, validLines.ToArray(), rejections.ToArray());
        }

        private static OrderImportRecord[] RequireRecords(OrderImportFile file)
        {
            if (file is null)
            {
                throw new ArgumentNullException(nameof(file), "Se necesita el contenido del archivo.");
            }

            return file.Orders ?? throw new DispatchException(
                "importar los pedidos", "el archivo no contiene la lista \"pedidos\"");
        }

        // Único try/catch del revisor: una línea inválida se registra como rechazo y no detiene a las demás.
        private void TryParseLine(
            OrderImportRecord? record, LineContext context, LinkedSequence<ImportRejection> rejections)
        {
            string trackingNumber = TrackingNumberOf(record);
            try
            {
                context.ValidLines.Add(ParseLine(record, trackingNumber, context));
            }
            catch (Exception exception) when (exception is DispatchException or DomainValidationException)
            {
                rejections.Add(new ImportRejection(context.LineNumber, trackingNumber, exception.Message));
            }
        }

        private OrderImportLine ParseLine(OrderImportRecord? record, string trackingNumber, LineContext context)
        {
            string operation = $"importar la línea {context.LineNumber}";
            if (record is null)
            {
                throw new DispatchException(operation, "la línea está vacía");
            }

            RegisterTrackingNumber(trackingNumber, context, operation);
            var request = new OrderRequest(
                FindPharmacy(record.PharmacyId, operation), ParseServiceLevel(record.ServiceLevel, operation),
                CreateLines(record.Lines, operation));
            return new OrderImportLine(context.LineNumber, trackingNumber, request);
        }

        // La primera aparición de una guía queda registrada aunque su línea falle después: cualquier repetición
        // posterior dentro del archivo se rechaza.
        private static void RegisterTrackingNumber(string trackingNumber, LineContext context, string operation)
        {
            if (trackingNumber.Length == 0)
            {
                throw new DispatchException(operation, "falta el número de guía");
            }

            if (context.FirstLineByTracking.TryGet(trackingNumber, out int firstLine))
            {
                throw new DispatchException(
                    operation,
                    $"la guía {trackingNumber} se repite dentro del archivo (ya está en la línea {firstLine})");
            }

            context.FirstLineByTracking.Add(trackingNumber, context.LineNumber);
        }

        private DistributionNode FindPharmacy(string pharmacyId, string operation)
        {
            string key = (pharmacyId ?? string.Empty).Trim().ToUpperInvariant();
            if (!pharmaciesById.TryGet(key, out DistributionNode? pharmacy))
            {
                throw new DispatchException(operation, $"no existe la farmacia '{Describe(pharmacyId)}' en la red");
            }

            return pharmacy;
        }

        private static ServiceLevel ParseServiceLevel(string serviceLevel, string operation)
        {
            string text = (serviceLevel ?? string.Empty).Trim().ToUpperInvariant();
            return text switch
            {
                "EXPRESS" => ServiceLevel.Express,
                "ESTANDAR" or "ESTÁNDAR" or "STANDARD" => ServiceLevel.Standard,
                _ => throw new DispatchException(
                    operation, $"el nivel de servicio '{Describe(serviceLevel)}' no es válido (usa Estándar o Express)")
            };
        }

        private OrderLine[] CreateLines(OrderLineImportRecord[] records, string operation)
        {
            if (records is null || records.Length == 0)
            {
                throw new DispatchException(operation, "el pedido no tiene renglones");
            }

            var lines = new OrderLine[records.Length];
            for (int index = 0; index < records.Length; index++)
            {
                OrderLineImportRecord record = records[index]
                    ?? throw new DispatchException(operation, $"el renglón {index + 1} está vacío");
                lines[index] = new OrderLine(FindMedicine(record.MedicineCode, operation), record.Quantity);
            }

            return lines;
        }

        private Medicine FindMedicine(string medicineCode, string operation)
        {
            if (!catalog.TryFindByCode(medicineCode, out Medicine? medicine))
            {
                throw new DispatchException(operation, $"no existe el medicamento '{Describe(medicineCode)}'");
            }

            return medicine;
        }

        private static string TrackingNumberOf(OrderImportRecord? record)
        {
            return string.IsNullOrWhiteSpace(record?.TrackingNumber)
                ? string.Empty
                : DispatchService.NormalizeTrackingNumber(record.TrackingNumber);
        }

        private static string Describe(string? value) => string.IsNullOrWhiteSpace(value) ? MissingValue : value.Trim();

        /// <summary>Datos de la línea que se revisa, agrupados para no pasar más de 3 argumentos.</summary>
        private sealed record LineContext(
            int LineNumber,
            ChainedHashTable<string, int> FirstLineByTracking,
            LinkedSequence<OrderImportLine> ValidLines);
    }
}
