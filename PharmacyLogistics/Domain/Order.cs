using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Pedido de medicamentos de una farmacia. Sus renglones se guardan en una secuencia enlazada propia
    /// (memoria dinámica), por lo que un pedido puede tener cualquier número de renglones.
    /// </summary>
    public sealed class Order
    {
        private readonly LinkedSequence<OrderLine> lines = new();
        private DistributionNode? origin;

        public required string Id
        {
            get;
            init => field = DomainRules.RequireText(value, "identificador del pedido");
        }

        /// <summary>Farmacia que hace el pedido; también es donde se entrega (RN-05).</summary>
        public required DistributionNode Pharmacy
        {
            get;
            init => field = DomainRules.RequirePharmacy(value, "farmacia del pedido");
        }

        /// <summary>Punto de salida del paquete; los pedidos antiguos salen de la propia farmacia.</summary>
        public DistributionNode Origin
        {
            get => origin ?? Pharmacy;
            init => origin = DomainRules.RequireNotNull(value, "origen del pedido");
        }

        public required ServiceLevel ServiceLevel
        {
            get;
            init => field = DomainRules.RequireDefined(value, "nivel de servicio del pedido");
        }

        /// <summary>Orden de llegada; desempata pedidos de igual prioridad (el menor sale primero).</summary>
        public required long ArrivalSequence
        {
            get;
            init => field = DomainRules.RequirePositive(value, "orden de llegada del pedido");
        }

        public int LineCount => lines.Count;

        public DistributionNode Destination => Pharmacy;

        /// <summary>Peso total de los renglones. Tiempo O(r), espacio O(r), r = renglones.</summary>
        public double TotalWeightKg
        {
            get
            {
                double total = 0;
                foreach (OrderLine line in lines.ToArray())
                {
                    total += line.WeightKg;
                }

                return total;
            }
        }

        /// <summary>Indica si algún renglón exige cadena de frío. Tiempo O(r), espacio O(1).</summary>
        public bool RequiresColdChain => ContainsStorageType(StorageType.Refrigerated);

        /// <summary>
        /// Prioridad calculada: Express si la farmacia contrató Express o el pedido requiere cadena de frío;
        /// si no, Controlado si contiene algún controlado; en otro caso Estándar. Tiempo O(r), espacio O(1).
        /// </summary>
        public DispatchPriority DispatchPriority
        {
            get
            {
                if (ServiceLevel == ServiceLevel.Express || RequiresColdChain)
                {
                    return DispatchPriority.Express;
                }

                if (ContainsStorageType(StorageType.Controlled))
                {
                    return DispatchPriority.Controlled;
                }

                return DispatchPriority.Standard;
            }
        }

        /// <summary>Agrega un renglón al pedido. Tiempo O(1), espacio O(1).</summary>
        public void AddLine(OrderLine line)
        {
            lines.Add(DomainRules.RequireNotNull(line, "renglón del pedido"));
        }

        /// <summary>Copia de los renglones en orden de captura. Tiempo O(r), espacio O(r).</summary>
        public OrderLine[] GetLines() => lines.ToArray();

        private bool ContainsStorageType(StorageType storageType)
        {
            return lines.TryFind(line => line.StorageType == storageType, out _);
        }
    }
}
