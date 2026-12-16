using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Despacho priorizado con auditoría. Flujo: registrar o importar pedidos (se surten en FEFO) → buffer de
    /// recepción (FIFO) → clasificar → cola de prioridad (heap) → despachar al primer vehículo disponible y
    /// compatible → marcar como entregado. Cada operación se apila en la bitácora (pila) y puede revertirse en
    /// orden inverso (LIFO).
    /// </summary>
    /// <remarks>
    /// Invariante de la bitácora: al revertir una operación, todas las posteriores ya se revirtieron, así que el
    /// estado es exactamente el que dejó esa operación. Si una reversión falla, la operación sigue en la pila
    /// y el estado no cambia.
    /// </remarks>
    public sealed class DispatchService
    {
        private readonly IReceptionBuffer<Order> reception;
        private readonly IPriorityQueue<Order> pending;
        private readonly IStockAllocator stockAllocator;
        private readonly IStack<IReversibleOperation> auditLog = new LinkedStack<IReversibleOperation>();
        // Dos índices hash sobre los mismos paquetes: por guía (búsqueda de envíos, RF-10) y por pedido (despacho).
        private readonly IHashTable<string, Package> packagesByTracking =
            new ChainedHashTable<string, Package>(new PolynomialStringHash());
        private readonly IHashTable<string, Package> packagesByOrderId =
            new ChainedHashTable<string, Package>(new PolynomialStringHash());
        private readonly LinkedSequence<DispatchRecord> dispatched = new();
        private readonly LinkedSequence<Package> allPackages = new();
        private readonly Vehicle[] fleet;
        private int nextOrderNumber;
        private long nextArrivalSequence;
        private int nextTrackingNumber;

        /// <summary>Crea el servicio con un buffer dinámico (sin límite). Tiempo O(n + p), espacio O(n + p).</summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public DispatchService(SampleScenario scenario)
            : this(scenario, new DynamicReceptionBuffer<Order>())
        {
        }

        /// <summary>
        /// Crea el servicio con el buffer indicado y surtido FEFO en la fecha de referencia del escenario.
        /// Tiempo O(n + p), espacio O(n + p).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario o el buffer son nulos.</exception>
        public DispatchService(SampleScenario scenario, IReceptionBuffer<Order> receptionBuffer)
            : this(scenario, receptionBuffer, new FefoStockAllocator(SampleScenarioGenerator.ReferenceDate))
        {
        }

        /// <summary>
        /// Crea el servicio con el buffer y la política de surtido indicados. Los pedidos del escenario entran directo
        /// a la cola con el heapify de Floyd, en O(n); no pasan por el buffer, no descuentan existencia ni se
        /// registran en la bitácora. Tiempo O(n + p), espacio O(n + p), n = pedidos, p = paquetes.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario, el buffer o la política son nulos.</exception>
        public DispatchService(
            SampleScenario scenario, IReceptionBuffer<Order> receptionBuffer, IStockAllocator stockAllocator)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El servicio de despacho necesita un escenario.");
            }

            reception = receptionBuffer ?? throw new ArgumentNullException(
                nameof(receptionBuffer), "El servicio de despacho necesita un buffer de recepción.");
            this.stockAllocator = stockAllocator ?? throw new ArgumentNullException(
                nameof(stockAllocator), "El servicio de despacho necesita una política de surtido.");
            pending = new BinaryHeapPriorityQueue<Order>(new OrderDispatchComparer(), scenario.Orders);
            fleet = scenario.Vehicles;
            AddPackages(scenario.Packages);
            ContinueNumberingAfter(scenario);
        }

        /// <summary>
        /// Crea el servicio con la cola de despacho vacía (así arranca el programa): solo toma la flota del
        /// escenario. Los pedidos del escenario no se cargan, pero la numeración de pedidos y guías continúa
        /// después de ellos para no repetir las guías que muestra la pestaña de Ordenamiento.
        /// Tiempo O(n + v), espacio O(v), n = pedidos del escenario, v = vehículos.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public static DispatchService CreateWithEmptyQueue(SampleScenario scenario)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El servicio de despacho necesita un escenario.");
            }

            var service = new DispatchService(WithoutOrders(scenario), new DynamicReceptionBuffer<Order>());
            service.ContinueNumberingAfter(scenario);
            return service;
        }

        public int ReceivedCount => reception.Count;

        public int PendingCount => pending.Count;

        public int DispatchedCount => dispatched.Count;

        public int AuditLogCount => auditLog.Count;

        public int VehicleCount => fleet.Length;

        /// <summary>Vehículos en el almacén, sin carga. Tiempo O(v), espacio O(1).</summary>
        public int AvailableVehicleCount
        {
            get
            {
                int count = 0;
                foreach (Vehicle vehicle in fleet)
                {
                    count += vehicle.Status == VehicleStatus.Available ? 1 : 0;
                }

                return count;
            }
        }

        /// <summary>Indica si caben k pedidos más en el buffer de recepción. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentOutOfRangeException">Si k es negativo.</exception>
        public bool CanReceive(int count) => reception.CanReceive(count);

        /// <summary>
        /// Indica si una guía ya existe (sin distinguir mayúsculas ni espacios). Tiempo O(1) promedio, espacio O(1).
        /// </summary>
        public bool IsTrackingNumberInUse(string trackingNumber)
        {
            return !string.IsNullOrWhiteSpace(trackingNumber)
                && packagesByTracking.ContainsKey(NormalizeTrackingNumber(trackingNumber));
        }

        /// <summary>
        /// Registra un pedido nuevo en el buffer de recepción: le asigna id, orden de llegada y guía, y surte sus
        /// renglones en FEFO. Si la existencia no alcanza, el pedido completo se rechaza sin cambiar nada.
        /// Tiempo O(r² + r·b² + g), espacio O(r·b), r = renglones, b = lotes, g = guías ya usadas por importación.
        /// </summary>
        /// <exception cref="DispatchException">
        /// Si el borrador no tiene renglones, el buffer está lleno o la existencia no alcanza.
        /// </exception>
        /// <exception cref="DomainValidationException">
        /// Si la farmacia o el nivel de servicio no son válidos.
        /// </exception>
        public Order RegisterOrder(DistributionNode pharmacy, ServiceLevel serviceLevel, OrderDraft draft)
            => RegisterOrder(pharmacy, pharmacy, serviceLevel, draft);

        public Order RegisterOrder(DistributionNode origin, DistributionNode pharmacy, ServiceLevel serviceLevel, OrderDraft draft)
        {
            EnsureCanRegister(draft);
            NumberingState before = CurrentNumbering();
            var request = new OrderRequest(
                DomainRules.RequireNotNull(origin, "origen del pedido"),
                DomainRules.RequirePharmacy(pharmacy, "farmacia del pedido"), serviceLevel, draft.GetLines());
            ReceivedOrder received = Receive(request, NextFreeTrackingNumber());
            nextTrackingNumber++;
            auditLog.Push(new RegisterOrderOperation(this, received, before));
            return received.Order;
        }

        /// <summary>
        /// Recibe en el buffer los pedidos importados, cada uno con su propia guía. Una línea con la guía ya usada o
        /// sin existencia suficiente se rechaza sola y las demás continúan. Todos los aceptados quedan en una sola
        /// operación de la bitácora. Tiempo O(k·(r² + r·b²)), espacio O(k·r·b), k = líneas.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si las líneas son nulas.</exception>
        /// <exception cref="DispatchException">
        /// Si no caben todas las líneas en el buffer (no se importa ninguna).
        /// </exception>
        public OrderImportResult ImportOrders(OrderImportLine[] lines)
        {
            EnsureCanImport(lines);
            NumberingState before = CurrentNumbering();
            var accepted = new LinkedSequence<ReceivedOrder>();
            var rejected = new LinkedSequence<ImportRejection>();
            foreach (OrderImportLine line in lines)
            {
                TryReceiveImported(line, accepted, rejected);
            }

            if (!accepted.IsEmpty)
            {
                auditLog.Push(new ImportOrdersOperation(this, accepted.ToArray(), before));
            }

            return new OrderImportResult(OrdersOf(accepted.ToArray()), rejected.ToArray());
        }

        /// <summary>
        /// Pasa todos los pedidos del buffer a la cola de prioridad, en orden de llegada.
        /// Tiempo O(k log n), espacio O(k), k = pedidos en el buffer.
        /// </summary>
        /// <returns>Número de pedidos clasificados.</returns>
        /// <exception cref="DispatchException">Si el buffer está vacío.</exception>
        public int ClassifyReceived()
        {
            if (reception.IsEmpty)
            {
                throw new DispatchException("clasificar los pedidos recibidos", "el buffer de recepción está vacío");
            }

            Order[] classified = reception.ToArray();
            while (reception.TryTakeNext(out Order? order))
            {
                pending.Enqueue(order);
            }

            auditLog.Push(new ClassifyOrdersOperation(this, classified));
            return classified.Length;
        }

        /// <summary>
        /// Despacha el pedido de mayor prioridad en el primer vehículo disponible y compatible (RN-01, RN-02 y RN-09);
        /// el vehículo queda "En ruta". Si ninguno sirve, el pedido se queda en la cola.
        /// Tiempo O(log n + v), espacio O(1), v = vehículos.
        /// </summary>
        /// <exception cref="DispatchException">
        /// Si la cola está vacía o no hay vehículo disponible y compatible.
        /// </exception>
        public DispatchRecord DispatchNext()
            => DispatchNext(_ => true, package => [package.Order.Origin, package.Destination]);

        /// <summary>Despacha el pedido de mayor prioridad cuyo paquete cumple el filtro de ruta indicado.</summary>
        public DispatchRecord DispatchNext(Func<Package, bool> packageFilter)
            => DispatchNext(packageFilter, package => [package.Order.Origin, package.Destination]);

        /// <summary>Despacha un paquete filtrado e inicia el viaje con su ruta calculada.</summary>
        public DispatchRecord DispatchNext(
            Func<Package, bool> packageFilter, Func<Package, DistributionNode[]> routeProvider)
        {
            if (packageFilter is null) throw new ArgumentNullException(nameof(packageFilter));
            if (routeProvider is null) throw new ArgumentNullException(nameof(routeProvider));
            if (pending.IsEmpty)
            {
                throw new DispatchException("despachar el siguiente pedido", "la cola de despacho está vacía");
            }

            Order? selectedOrder = null;
            Package? package = null;
            foreach (Order candidate in pending.ToArray())
            {
                Package candidatePackage = FindPackage(candidate);
                if (packageFilter(candidatePackage)) { selectedOrder = candidate; package = candidatePackage; break; }
            }
            if (selectedOrder is null || package is null)
                throw new DispatchException("despachar por la ruta seleccionada", "no hay paquetes pendientes que recorran esa ruta");
            Vehicle vehicle = SelectVehicle(package);
            DistributionNode[] route = routeProvider(package);
            if (route is null || route.Length == 0
                || !string.Equals(route[0].Id, package.Order.Origin.Id, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(route[^1].Id, package.Destination.Id, StringComparison.OrdinalIgnoreCase))
                throw new DispatchException("despachar el pedido", "la ruta calculada no conecta el origen con el destino del paquete");
            pending.TryRemove(selectedOrder);
            vehicle.Load(package, route);
            var record = new DispatchRecord(package, vehicle, route);
            dispatched.Add(record);
            auditLog.Push(new DispatchOrderOperation(this, record));
            return record;
        }

        /// <summary>Agrega un paquete pendiente a un camión en ruta que recorre íntegramente su trayecto.</summary>
        public DispatchRecord DispatchOnExistingVehicle(
            string trackingNumber, Func<Package, DistributionNode[]> routeProvider)
        {
            if (routeProvider is null) throw new ArgumentNullException(nameof(routeProvider));
            string normalized = NormalizeTrackingNumber(trackingNumber);
            Order? selectedOrder = null;
            Package? package = null;
            foreach (Order candidate in pending.ToArray())
            {
                Package candidatePackage = FindPackage(candidate);
                if (string.Equals(candidatePackage.TrackingNumber, normalized, StringComparison.OrdinalIgnoreCase))
                { selectedOrder = candidate; package = candidatePackage; break; }
            }
            if (selectedOrder is null || package is null)
                throw new DispatchException("agregar al camión en ruta", $"la guía {normalized} no está en la cola pendiente");

            DistributionNode[] packageRoute = routeProvider(package);
            Vehicle? selectedVehicle = null;
            foreach (Vehicle vehicle in fleet)
                if (vehicle.CanAddAlongTrip(package, packageRoute)) { selectedVehicle = vehicle; break; }
            if (selectedVehicle is null)
                throw new DispatchException("agregar al camión en ruta", "ningún camión en marcha recorre la ruta completa del paquete o tiene capacidad disponible");

            pending.TryRemove(selectedOrder);
            selectedVehicle.LoadAlongTrip(package, packageRoute);
            var record = new DispatchRecord(package, selectedVehicle, packageRoute);
            dispatched.Add(record);
            auditLog.Push(new DispatchOrderOperation(this, record));
            return record;
        }

        /// <summary>
        /// Marca como entregado el pedido despachado con esa guía: el paquete pasa a "Entregado" y su vehículo se
        /// descarga y vuelve a "Disponible". Tiempo O(d), espacio O(1), d = despachos.
        /// </summary>
        /// <exception cref="DispatchException">Si la guía no está despachada o ya se entregó.</exception>
        public DispatchRecord MarkDelivered(string trackingNumber)
        {
            const string Operation = "marcar el pedido como entregado";
            DispatchRecord record = FindDispatchRecord(trackingNumber, Operation);
            if (record.IsDelivered)
            {
                throw new DispatchException(Operation, $"la guía {record.Package.TrackingNumber} ya se entregó");
            }

            record.Vehicle.Unload(record.Package);
            record.MarkDelivered();
            auditLog.Push(new DeliverOrderOperation(this, record));
            return record;
        }

        /// <summary>
        /// Revierte la operación más reciente de la bitácora. Tiempo: el de la reversión (O(k·n) registro e
        /// importación, O(k·n) clasificación, O(log n + p) despacho, O(1) entrega); espacio O(1).
        /// </summary>
        /// <returns>Descripción de la operación revertida.</returns>
        /// <exception cref="DispatchException">
        /// Si la bitácora está vacía o la operación ya no puede revertirse.
        /// </exception>
        public string UndoLast()
        {
            if (auditLog.IsEmpty)
            {
                throw new DispatchException("revertir la última operación", "la bitácora de auditoría está vacía");
            }

            // Se deshace antes de retirar de la pila: si Undo lanza excepción, la operación no se pierde.
            IReversibleOperation operation = auditLog.Peek();
            operation.Undo();
            auditLog.Pop();
            return operation.Description;
        }

        /// <summary>
        /// Busca un envío por número de guía (sin distinguir mayúsculas ni espacios) e informa su estado.
        /// Tiempo O(1) promedio para localizar el paquete, más O(d + k) para saber su estado; espacio O(k).
        /// </summary>
        /// <exception cref="DispatchException">Si la guía no existe.</exception>
        public ShipmentReport TrackShipment(string trackingNumber)
        {
            if (!TryTrackShipment(trackingNumber, out ShipmentReport? report))
            {
                throw new DispatchException("buscar el envío", $"no existe la guía '{trackingNumber}'");
            }

            return report;
        }

        /// <summary>
        /// Intenta buscar un envío por número de guía. Tiempo O(1) promedio + O(d + k), espacio O(k).
        /// </summary>
        public bool TryTrackShipment(string trackingNumber, [MaybeNullWhen(false)] out ShipmentReport report)
        {
            report = null;
            if (string.IsNullOrWhiteSpace(trackingNumber)
                || !packagesByTracking.TryGet(NormalizeTrackingNumber(trackingNumber), out Package? package))
            {
                return false;
            }

            report = DescribeShipment(package);
            return true;
        }

        /// <summary>Pedidos del buffer en orden de llegada. Tiempo O(k), espacio O(k).</summary>
        public Order[] GetReceived() => reception.ToArray();

        /// <summary>Pedidos de la cola en orden de despacho. Tiempo O(n log n), espacio O(n).</summary>
        public Order[] GetPending() => pending.ToArray();

        /// <summary>Despachos (en camino y entregados) en orden de despacho. Tiempo O(d), espacio O(d).</summary>
        public DispatchRecord[] GetDispatched() => dispatched.ToArray();

        /// <summary>Copia del registro de pedidos recibidos manualmente o por importación.</summary>
        public Package[] GetPackages() => allPackages.ToArray();

        /// <summary>Copia de la flota. Tiempo O(v), espacio O(v).</summary>
        public Vehicle[] GetFleet() => (Vehicle[])fleet.Clone();

        /// <summary>
        /// Descripciones de la bitácora, de la más reciente a la más antigua. Tiempo O(b), espacio O(b).
        /// </summary>
        public string[] GetAuditLog()
        {
            IReversibleOperation[] operations = auditLog.ToArray();
            var descriptions = new string[operations.Length];
            for (int index = 0; index < operations.Length; index++)
            {
                descriptions[index] = operations[index].Description;
            }

            return descriptions;
        }

        /// <summary>Normaliza una guía: sin espacios a los lados y en mayúsculas. Tiempo O(k), espacio O(k).</summary>
        /// <exception cref="ArgumentNullException">Si la guía es nula.</exception>
        public static string NormalizeTrackingNumber(string trackingNumber)
        {
            return (trackingNumber ?? throw new ArgumentNullException(
                nameof(trackingNumber), "Se necesita el número de guía.")).Trim().ToUpperInvariant();
        }

        // Reversión de un registro o de una importación. Por el invariante LIFO, estos pedidos siguen en el buffer
        // y fueron los últimos en entrar; primero se comprueba que estén todos (si no, no se cambia nada).
        internal void WithdrawReceived(ReceivedOrder[] received, NumberingState numberingBefore)
        {
            foreach (ReceivedOrder item in received)
            {
                if (!IsInReception(item.Order))
                {
                    throw new DispatchException(
                        $"revertir el registro del pedido {item.Order.Id}",
                        "el pedido ya no está en el buffer de recepción");
                }
            }

            foreach (ReceivedOrder item in received)
            {
                RemoveReceived(item);
            }

            RestoreNumbering(numberingBefore);
        }

        // Reversión de la clasificación: atómica. Primero se comprueba que quepan todos en el buffer; si no,
        // no se mueve ninguno. Por el invariante LIFO, todos siguen en la cola (sus despachos ya se revirtieron).
        internal void ReturnToReception(Order[] orders)
        {
            if (!reception.CanReceive(orders.Length))
            {
                throw new DispatchException(
                    "revertir la clasificación",
                    $"el buffer de recepción no tiene espacio para {orders.Length} pedido(s)");
            }

            foreach (Order order in orders)
            {
                pending.TryRemove(order);
                reception.Receive(order);
            }
        }

        // Reversión del despacho: se descarga el vehículo (vuelve a "Disponible") y el pedido regresa a la cola con
        // su prioridad original.
        internal void ReturnToQueue(DispatchRecord record)
        {
            record.Vehicle.Unload(record.Package);
            dispatched.Remove(record);
            pending.Enqueue(record.Order);
        }

        // Reversión de la entrega: el paquete vuelve al vehículo ("En ruta") y queda "En camino". Por el invariante
        // LIFO el vehículo está disponible (cualquier despacho posterior en él ya se revirtió).
        internal void ReturnToRoute(DispatchRecord record)
        {
            bool available = record.Vehicle.Status == VehicleStatus.Available;
            bool canRestore = available
                ? record.Vehicle.CanLoad(record.Package)
                : record.Vehicle.CanAddAlongTrip(record.Package, record.Route);
            if (!canRestore)
            {
                throw new DispatchException(
                    $"revertir la entrega del pedido {record.Order.Id}",
                    $"el vehículo {record.Vehicle.Plate} ya no está disponible");
            }

            if (available) record.Vehicle.Load(record.Package, record.Route);
            else record.Vehicle.LoadAlongTrip(record.Package, record.Route);
            record.MarkInTransit();
        }

        // Núcleo común del registro manual y de la importación. Cada paso que puede fallar va antes de modificar el
        // estado; el surtido FEFO es el último porque descuenta existencia.
        private ReceivedOrder Receive(OrderRequest request, string trackingNumber)
        {
            if (!reception.CanReceive(1))
            {
                throw new DispatchException("registrar el pedido", "el buffer de recepción está lleno");
            }

            Order order = CreateOrder(request);
            var package = new Package(trackingNumber, order);
            EnsureTrackingNumberIsFree(package.TrackingNumber);
            BatchWithdrawal[] withdrawals = stockAllocator.Withdraw(order.GetLines());
            AddPackage(package);
            reception.Receive(order);
            allPackages.Add(package);
            nextOrderNumber++;
            nextArrivalSequence++;
            return new ReceivedOrder(order, package, withdrawals);
        }

        // Único try/catch del servicio: una línea rechazada no detiene la importación de las demás.
        private void TryReceiveImported(
            OrderImportLine line, LinkedSequence<ReceivedOrder> accepted, LinkedSequence<ImportRejection> rejected)
        {
            try
            {
                accepted.Add(Receive(line.Request, line.TrackingNumber));
            }
            catch (Exception exception) when (exception is DispatchException or DomainValidationException)
            {
                rejected.Add(new ImportRejection(line.LineNumber, line.TrackingNumber, exception.Message));
            }
        }

        private void EnsureCanImport(OrderImportLine[] lines)
        {
            if (lines is null)
            {
                throw new ArgumentNullException(nameof(lines), "Se necesitan las líneas a importar.");
            }

            if (!reception.CanReceive(lines.Length))
            {
                throw new DispatchException(
                    "importar los pedidos",
                    $"el buffer de recepción no tiene espacio para {lines.Length} pedido(s); no se importó ninguno");
            }
        }

        private void EnsureTrackingNumberIsFree(string trackingNumber)
        {
            if (packagesByTracking.ContainsKey(trackingNumber))
            {
                throw new DispatchException("registrar el pedido", $"la guía {trackingNumber} ya existe");
            }
        }

        // Salta las guías que ya ocupó una importación, para que el registro manual nunca repita una guía.
        private string NextFreeTrackingNumber()
        {
            while (packagesByTracking.ContainsKey(PharmacyOrderGenerator.FormatTrackingNumber(nextTrackingNumber)))
            {
                nextTrackingNumber++;
            }

            return PharmacyOrderGenerator.FormatTrackingNumber(nextTrackingNumber);
        }

        private void RemoveReceived(ReceivedOrder item)
        {
            TryRemoveFromReception(item.Order);
            packagesByTracking.Remove(item.Package.TrackingNumber);
            packagesByOrderId.Remove(item.Order.Id);
            allPackages.TryRemove(item.Package);
            stockAllocator.Restore(item.Withdrawals);
        }

        // Rota el buffer una vuelta completa: saca cada pedido y lo vuelve a recibir, excepto el buscado.
        // Así se conserva el orden FIFO de los demás. Tiempo O(k).
        private bool TryRemoveFromReception(Order target)
        {
            bool found = false;
            int waiting = reception.Count;
            for (int turn = 0; turn < waiting; turn++)
            {
                Order current = reception.TakeNext();
                if (ReferenceEquals(current, target))
                {
                    found = true;
                    continue;
                }

                reception.Receive(current);
            }

            return found;
        }

        private static void EnsureCanRegister(OrderDraft draft)
        {
            if (draft is null || draft.LineCount == 0)
            {
                throw new DispatchException("registrar el pedido", "el pedido debe tener al menos un renglón");
            }
        }

        private Order CreateOrder(OrderRequest request)
        {
            var order = new Order
            {
                Id = $"PED-{nextOrderNumber:0000}",
                Origin = request.Origin,
                Pharmacy = request.Pharmacy,
                ServiceLevel = request.ServiceLevel,
                ArrivalSequence = nextArrivalSequence
            };
            foreach (OrderLine line in request.Lines)
            {
                order.AddLine(line);
            }

            return order;
        }

        // Primer ajuste (first fit): el primer vehículo disponible que cumple cadena de frío y capacidad.
        private Vehicle SelectVehicle(Package package)
        {
            foreach (Vehicle vehicle in fleet)
            {
                if (vehicle.CanLoad(package))
                {
                    return vehicle;
                }
            }

            string vehicleKind = package.RequiresColdChain ? "vehículo refrigerado" : "vehículo";
            string reason = AvailableVehicleCount == 0
                ? "no hay vehículos disponibles (todos están en ruta)"
                : $"ningún {vehicleKind} disponible tiene {package.WeightKg:0.##} kg de capacidad";
            throw new DispatchException(
                $"despachar el pedido {package.Order.Id}", $"{reason}; el pedido sigue en la cola");
        }

        private DispatchRecord FindDispatchRecord(string trackingNumber, string operation)
        {
            string normalized = NormalizeTrackingNumber(trackingNumber);
            if (!dispatched.TryFind(record => record.Package.TrackingNumber == normalized, out DispatchRecord? found))
            {
                throw new DispatchException(operation, $"la guía '{normalized}' no corresponde a un pedido despachado");
            }

            return found;
        }

        private Package FindPackage(Order order)
        {
            if (!packagesByOrderId.TryGet(order.Id, out Package? found))
            {
                throw new DispatchException(
                    $"localizar el paquete del pedido {order.Id}", "el pedido no tiene paquete");
            }

            return found;
        }

        private void AddPackages(Package[] scenarioPackages)
        {
            foreach (Package package in scenarioPackages)
            {
                AddPackage(package);
            }
        }

        // Los dos índices deben quedar sincronizados: primero se comprueba el pedido y luego se inserta; si la
        // guía está repetida, Add lanza DuplicateKeyException antes de tocar el segundo índice.
        private void AddPackage(Package package)
        {
            if (packagesByOrderId.ContainsKey(package.Order.Id))
            {
                throw new DuplicateKeyException(package.Order.Id, "el índice de paquetes por pedido");
            }

            packagesByTracking.Add(package.TrackingNumber, package);
            packagesByOrderId.Add(package.Order.Id, package);
        }

        // El estado se deduce de dónde está el paquete: en un despacho (en camino o entregado), en el buffer o
        // (si no) en la cola. No se guarda aparte, así siempre coincide con la bitácora.
        private ShipmentReport DescribeShipment(Package package)
        {
            if (dispatched.TryFind(record => ReferenceEquals(record.Package, package), out DispatchRecord? record))
            {
                return ShipmentReport.Dispatched(record);
            }

            return IsInReception(package.Order) ? ShipmentReport.InReception(package) : ShipmentReport.InQueue(package);
        }

        private bool IsInReception(Order order)
        {
            foreach (Order received in reception.ToArray())
            {
                if (ReferenceEquals(received, order))
                {
                    return true;
                }
            }

            return false;
        }

        private static Order[] OrdersOf(ReceivedOrder[] received)
        {
            var orders = new Order[received.Length];
            for (int index = 0; index < received.Length; index++)
            {
                orders[index] = received[index].Order;
            }

            return orders;
        }

        private static SampleScenario WithoutOrders(SampleScenario scenario)
        {
            return new SampleScenario
            {
                Nodes = scenario.Nodes,
                Edges = scenario.Edges,
                Medicines = scenario.Medicines,
                Orders = [],
                Packages = [],
                Vehicles = scenario.Vehicles
            };
        }

        private NumberingState CurrentNumbering() => new(nextOrderNumber, nextArrivalSequence, nextTrackingNumber);

        private void RestoreNumbering(NumberingState state)
        {
            nextOrderNumber = state.NextOrderNumber;
            nextArrivalSequence = state.NextArrivalSequence;
            nextTrackingNumber = state.NextTrackingNumber;
        }

        // El siguiente pedido, la siguiente llegada y la siguiente guía van después de los del escenario.
        private void ContinueNumberingAfter(SampleScenario scenario)
        {
            nextOrderNumber = scenario.OrderCount + 1;
            nextArrivalSequence = FindHighestArrival(scenario.Orders) + 1;
            nextTrackingNumber = scenario.PackageCount + 1;
        }

        private static long FindHighestArrival(Order[] orders)
        {
            long highest = 0;
            foreach (Order order in orders)
            {
                highest = Math.Max(highest, order.ArrivalSequence);
            }

            return highest;
        }
    }
}
