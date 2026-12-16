using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.UI;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    // Pestaña "Rutas" (Fase 5): Dijkstra sobre la red, cierre de tramos y animación de la traza.
    public partial class MainForm
    {
        private const string SelectRoadHint =
            "Clic en un tramo del mapa para seleccionarlo. Clic izq./der. en un nodo: origen/destino.";

        // Estado de la pestaña "Rutas": nulos mientras no haya ruta calculada, tramo elegido o animación en curso.
        private RoutePlan? currentPlan;
        private RoadEdge? selectedRoad;
        private CancellationTokenSource? animationCancellation;
        private readonly DataGridView dgvRoutePackages = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private readonly Label lblRoutePackages = new() { Dock = DockStyle.Top, Height = 42, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Panel pnlRoutePackages = new() { Dock = DockStyle.Right, Width = 360 };
        private readonly Panel pnlRouteSheetContent = new() { Dock = DockStyle.Fill };
        private readonly GroupBox grpRouteShipments = new() { Dock = DockStyle.Top, Height = 230, Text = "Registro de pedidos (selecciona uno para verlo en el grafo)" };
        private readonly DataGridView dgvRouteShipments = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private readonly FlowLayoutPanel pnlRouteShipmentActions = new() { Dock = DockStyle.Top, Height = 38, WrapContents = false };
        private readonly Button btnImportRouteOrders = new() { Text = "Importar pedidos (JSON)", Width = 155, Height = 29, Margin = new Padding(3) };
        private readonly Button btnExportRouteOrders = new() { Text = "Exportar pedidos (JSON)", Width = 155, Height = 29, Margin = new Padding(3), Enabled = false };
        private readonly Button btnAddToMovingTruck = new() { Dock = DockStyle.Bottom, Height = 44, Text = "Agregar al camión en ruta", Enabled = false };
        private static readonly Color[] PackageRouteColors = [Color.Crimson, Color.DarkViolet, Color.DarkCyan, Color.DarkGreen, Color.DarkOrange, Color.DeepPink, Color.SaddleBrown, Color.RoyalBlue];

        private void btnCalculateRoute_Click(object? sender, EventArgs e) => RunRouteAction(CalculateRoute);

        private void btnCloseRoad_Click(object? sender, EventArgs e) => RunRouteAction(CloseSelectedRoad);

        private void btnReopenRoad_Click(object? sender, EventArgs e) => RunRouteAction(ReopenSelectedRoad);

        private void btnReopenAllRoads_Click(object? sender, EventArgs e) => RunRouteAction(ReopenAllRoads);

        // "async void" solo se usa aquí, en el manejador de evento, como exige WinForms.
        private async void btnAnimateTrace_Click(object? sender, EventArgs e) => await AnimateTraceAsync();

        private void btnCancelAnimation_Click(object? sender, EventArgs e) => animationCancellation?.Cancel();

        private void dgvRoutePackages_SelectionChanged(object? sender, EventArgs e) => ShowSelectedPackageRoute();

        private void dgvRouteShipments_SelectionChanged(object? sender, EventArgs e) => ShowSelectedShipmentInRouteSheet();

        private void btnAddToMovingTruck_Click(object? sender, EventArgs e) =>
            RunDispatchAction(AddSelectedPackageToMovingTruck);

        private void btnImportRouteOrders_Click(object? sender, EventArgs e) =>
            RunUserAction(ImportOrders, RefreshDispatchView, lblRouteSummary);

        private void btnExportRouteOrders_Click(object? sender, EventArgs e) =>
            RunRouteAction(ExportRouteOrders);

        private void cmbRouteNode_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DistributionNode node)
            {
                e.Value = Describe(node);
            }
        }

        private void pnlNetworkMap_NodeClicked(object? sender, NodeClickedEventArgs e)
        {
            ComboBox target = e.Button == MouseButtons.Right ? cmbDestination : cmbOrigin;
            target.SelectedItem = e.Node;
            if (e.Node.NodeType is NodeType.Factory or NodeType.Warehouse)
            {
                MessageBox.Show(this, $"Camiones disponibles: {dispatchService.AvailableVehicleCount} de {dispatchService.VehicleCount}",
                    "Disponibilidad de flota", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefreshRoutePackages();
        }

        private void pnlNetworkMap_RoadClicked(object? sender, RoadClickedEventArgs e)
        {
            selectedRoad = e.Road;
            pnlNetworkMap.SelectRoad(e.Road);
            lblSelectedRoad.Text = $"Tramo seleccionado: {Describe(e.Road)}";
            btnCloseRoad.Enabled = animationCancellation is null;
        }

        private void RunRouteAction(Func<string> action) =>
            RunUserAction(action, RefreshRouteView, lblRouteSummary);

        private void PrepareRoutesTab()
        {
            DistributionNode[] nodes = routingService.GetNodes();
            cmbOrigin.Items.AddRange(nodes);
            cmbDestination.Items.AddRange(nodes);
            cmbOrigin.SelectedIndex = 0;
            cmbDestination.SelectedIndex = nodes.Length - 1;
            pnlNetworkMap.ShowNetwork(nodes, routingService.GetRoads());
            tabRouteSheet.Controls.Remove(dgvRouteSheet);
            grpRouteShipments.Controls.Add(dgvRouteShipments);
            grpRouteShipments.Controls.Add(pnlRouteShipmentActions);
            pnlRouteShipmentActions.Controls.Add(btnImportRouteOrders);
            pnlRouteShipmentActions.Controls.Add(btnExportRouteOrders);
            btnImportRouteOrders.Click += btnImportRouteOrders_Click;
            btnExportRouteOrders.Click += btnExportRouteOrders_Click;
            pnlRouteSheetContent.Controls.Add(dgvRouteSheet);
            pnlRouteSheetContent.Controls.Add(grpRouteShipments);
            tabRouteSheet.Controls.Add(pnlRouteSheetContent);
            dgvRouteShipments.Columns.Add("order", "Pedido");
            dgvRouteShipments.Columns.Add("tracking", "Guía");
            dgvRouteShipments.Columns.Add("destination", "Destino");
            dgvRouteShipments.Columns.Add("priority", "Prioridad");
            dgvRouteShipments.Columns.Add("status", "Estado");
            dgvRouteShipments.SelectionChanged += dgvRouteShipments_SelectionChanged;
            pnlRoutePackages.Controls.Add(dgvRoutePackages);
            pnlRoutePackages.Controls.Add(lblRoutePackages);
            pnlRoutePackages.Controls.Add(btnAddToMovingTruck);
            dgvRoutePackages.SelectionChanged += dgvRoutePackages_SelectionChanged;
            btnAddToMovingTruck.Click += btnAddToMovingTruck_Click;
            tabRoutes.Controls.Add(pnlRoutePackages);
            tabRoutes.Controls.Remove(grpFleet);
            grpFleet.Dock = DockStyle.Right;
            grpFleet.Width = 330;
            tabRoutes.Controls.Add(grpFleet);
            dgvRoutePackages.Columns.Add("order", "Pedido");
            dgvRoutePackages.Columns.Add("tracking", "Guía");
            dgvRoutePackages.Columns.Add("destination", "Destino");
            dgvRoutePackages.Columns.Add("priority", "Prioridad");
            FillFleet();
        }

        private string CalculateRoute()
        {
            var origin = (DistributionNode)cmbOrigin.SelectedItem!;
            var destination = (DistributionNode)cmbDestination.SelectedItem!;
            currentPlan = routingService.PlanRoute(origin.Id, destination.Id);
            RefreshRoutePackages();
            return DescribePlan(currentPlan);
        }

        private string CloseSelectedRoad()
        {
            if (selectedRoad is null)
            {
                throw new RouteException("cerrar el tramo", "selecciona un tramo haciendo clic en el mapa");
            }

            RoadEdge closed = routingService.CloseRoad(selectedRoad.From.Id, selectedRoad.To.Id);
            return $"Tramo {Describe(closed)} cerrado en ambos sentidos. {RecalculateCurrentRoute()}";
        }

        private string ReopenSelectedRoad()
        {
            if (dgvClosedRoads.CurrentRow?.Tag is not RoadEdge road)
            {
                throw new RouteException("reabrir el tramo", "selecciona un tramo de la lista de tramos cerrados");
            }

            routingService.ReopenRoad(road.From.Id, road.To.Id);
            return $"Tramo {Describe(road)} reabierto. {RecalculateCurrentRoute()}";
        }

        private string ReopenAllRoads()
        {
            int reopened = routingService.ReopenAllRoads();
            return $"Se reabrieron {reopened} tramo(s). {RecalculateCurrentRoute()}";
        }

        // Si ya hay una ruta en pantalla, se recalcula con los tramos abiertos actuales para ver el efecto.
        private string RecalculateCurrentRoute()
        {
            if (currentPlan is null)
            {
                return string.Empty;
            }

            currentPlan = routingService.PlanRoute(currentPlan.Origin.Id, currentPlan.Destination.Id);
            return DescribePlan(currentPlan);
        }

        private static string DescribePlan(RoutePlan plan)
        {
            if (!plan.IsReachable)
            {
                return $"Sin ruta disponible hacia el destino {plan.Destination.Id}: " +
                       $"todos los caminos desde {plan.Origin.Id} están cerrados.";
            }

            return $"Ruta {plan.Origin.Id} → {plan.Destination.Id}: {plan.TotalKm:0.0} km en " +
                   $"{plan.GetLegs().Length} tramo(s), ≈ {plan.EstimatedMinutes:0} min " +
                   $"(*[SUPUESTO] {RoutingService.AverageSpeedKmPerHour:0} km/h).";
        }

        private void RefreshRouteView()
        {
            FillClosedRoads();
            FillFleet();
            RefreshRoutePackages();
            ClearSelectedRoad();
            pnlNetworkMap.ClearTraceMarks();
            if (currentPlan is null)
            {
                return;
            }

            pnlNetworkMap.ShowRoute(currentPlan.GetNodes());
            pnlNetworkMap.ShowEndpoints(currentPlan.Origin, currentPlan.Destination);
            FillRouteSheet(currentPlan);
            FillTrace(currentPlan);
            btnAnimateTrace.Enabled = true;
        }

        private void RefreshRoutePackages()
        {
            if (dgvRoutePackages is null) return;
            dgvRoutePackages.Rows.Clear();
            dgvRoutePackages.ClearSelection();
            dgvRoutePackages.CurrentCell = null;
            dgvRouteShipments.Rows.Clear();
            dgvRouteShipments.ClearSelection();
            dgvRouteShipments.CurrentCell = null;
            DistributionNode origin = cmbOrigin.SelectedItem as DistributionNode ?? scenario.Nodes[0];
            DistributionNode destination = cmbDestination.SelectedItem as DistributionNode ?? scenario.Nodes[^1];
            RoutePlan selected = routingService.PlanRoute(origin.Id, destination.Id);
            Package[] registeredPackages = dispatchService.GetPackages();
            foreach (Package package in registeredPackages)
            {
                ShipmentReport report = dispatchService.TrackShipment(package.TrackingNumber);
                int shipmentRow = dgvRouteShipments.Rows.Add(package.Order.Id, package.TrackingNumber,
                    package.Destination.Name, Describe(package.Urgency), Describe(report));
                dgvRouteShipments.Rows[shipmentRow].Tag = package;
            }
            btnExportRouteOrders.Enabled = registeredPackages.Length > 0;
            if (!selected.IsReachable)
            {
                lblRoutePackages.Text = $"No hay paquetes: la ruta {origin.Id} → {destination.Id} no está disponible.";
                lblRoutePackages.ForeColor = SystemColors.ControlText;
                btnAddToMovingTruck.Enabled = false;
                pnlNetworkMap.ShowPackageRoute([], Color.Empty);
                return;
            }
            DistributionNode[] selectedNodes = selected.GetNodes();
            var pendingIds = new HashSet<string>(Array.ConvertAll(dispatchService.GetPending(), order => order.Id), StringComparer.OrdinalIgnoreCase);
            foreach (Package package in registeredPackages)
            {
                if (!pendingIds.Contains(package.Order.Id)) continue;
                RoutePlan packageRoute = routingService.PlanRoute(package.Order.Origin.Id, package.Destination.Id);
                if (packageRoute.IsReachable && ContainsRoute(packageRoute.GetNodes(), selectedNodes))
                {
                    int row = dgvRoutePackages.Rows.Add(package.Order.Id, package.TrackingNumber, package.Destination.Name, Describe(package.Urgency));
                    dgvRoutePackages.Rows[row].Tag = package;
                }
            }
            dgvRouteShipments.ClearSelection();
            dgvRouteShipments.CurrentCell = null;
            lblRoutePackages.Text = $"Paquetes compatibles con {origin.Id} → {destination.Id}: {dgvRoutePackages.Rows.Count}";
            lblRoutePackages.ForeColor = SystemColors.ControlText;
            btnAddToMovingTruck.Enabled = false;
            pnlNetworkMap.ShowPackageRoute([], Color.Empty);
        }

        private void ShowSelectedPackageRoute()
        {
            if (dgvRoutePackages.CurrentRow?.Tag is not Package package)
            {
                btnAddToMovingTruck.Enabled = false;
                lblRoutePackages.ForeColor = SystemColors.ControlText;
                pnlNetworkMap.ShowPackageRoute([], Color.Empty);
                return;
            }
            Color color = PackageRouteColors[(int)((uint)StringComparer.OrdinalIgnoreCase.GetHashCode(package.Order.Id) % (uint)PackageRouteColors.Length)];
            HighlightPackageRoute(package, color);
            btnAddToMovingTruck.Enabled = true;
        }

        private void ShowSelectedShipmentInRouteSheet()
        {
            if (dgvRouteShipments.CurrentRow?.Tag is not Package package) return;
            Color color = PackageRouteColors[(int)((uint)StringComparer.OrdinalIgnoreCase.GetHashCode(package.Order.Id) % (uint)PackageRouteColors.Length)];
            HighlightPackageRoute(package, color);
        }

        private void HighlightPackageRoute(Package package, Color color)
        {
            DistributionNode[] packageRoute = RouteNodesForPackage(package);
            if (packageRoute.Length == 0)
            {
                pnlNetworkMap.ShowPackageRoute([], Color.Empty);
                lblRoutePackages.ForeColor = SystemColors.ControlText;
                lblRoutePackages.Text = $"Pedido {package.Order.Id}: no hay una ruta disponible para mostrar.";
                return;
            }
            pnlNetworkMap.ShowPackageRoute(packageRoute, color);
            lblRoutePackages.ForeColor = color;
            lblRoutePackages.Text = $"Pedido {package.Order.Id} ({package.TrackingNumber}): recorrido marcado en el grafo.";
        }

        private DistributionNode[] RouteNodesForPackage(Package package)
        {
            foreach (DispatchRecord record in dispatchService.GetDispatched())
                if (ReferenceEquals(record.Package, package)) return record.Route;
            RoutePlan plan = routingService.PlanRoute(package.Order.Origin.Id, package.Destination.Id);
            return plan.IsReachable ? plan.GetNodes() : [];
        }

        private string AddSelectedPackageToMovingTruck()
        {
            if (dgvRoutePackages.CurrentRow?.Tag is not Package package)
                throw new DispatchException("agregar al camión en ruta", "selecciona un paquete pendiente");
            DispatchRecord record = dispatchService.DispatchOnExistingVehicle(package.TrackingNumber, item =>
                routingService.PlanRoute(item.Order.Origin.Id, item.Destination.Id).GetNodes());
            return $"Pedido {record.Order.Id} agregado al camión {record.Vehicle.Plate}. Se entregará en su farmacia y el camión continuará con los demás pedidos hasta su destino final.";
        }

        private string ExportRouteOrders()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Exportar todos los pedidos del registro de Rutas",
                Filter = "Archivos JSON (*.json)|*.json",
                FileName = "pedidos.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return "Exportación cancelada.";
            }

            int exported = orderExporter.Export(dialog.FileName, dispatchService.GetPackages());
            return $"Se exportaron {exported} pedido(s) del registro de Rutas a {dialog.FileName}.";
        }

        private static bool ContainsRoute(DistributionNode[] packagePath, DistributionNode[] selectedPath)
        {
            if (selectedPath.Length == 0 || packagePath.Length < selectedPath.Length) return false;
            for (int start = 0; start <= packagePath.Length - selectedPath.Length; start++)
            {
                bool matches = true;
                for (int offset = 0; offset < selectedPath.Length; offset++)
                    if (!string.Equals(packagePath[start + offset].Id, selectedPath[offset].Id, StringComparison.OrdinalIgnoreCase))
                    { matches = false; break; }
                if (matches) return true;
                matches = true;
                for (int offset = 0; offset < selectedPath.Length; offset++)
                    if (!string.Equals(packagePath[start + offset].Id, selectedPath[selectedPath.Length - 1 - offset].Id, StringComparison.OrdinalIgnoreCase))
                    { matches = false; break; }
                if (matches) return true;
            }
            return false;
        }

        private void ClearSelectedRoad()
        {
            selectedRoad = null;
            pnlNetworkMap.ClearRoadSelection();
            btnCloseRoad.Enabled = false;
            lblSelectedRoad.Text = SelectRoadHint;
        }

        private void FillClosedRoads()
        {
            RoadEdge[] closedRoads = routingService.GetClosedRoads();
            dgvClosedRoads.Rows.Clear();
            foreach (RoadEdge road in closedRoads)
            {
                int rowIndex = dgvClosedRoads.Rows.Add(road.From.Id, road.To.Id, road.DistanceKm.ToString("0.0"));
                dgvClosedRoads.Rows[rowIndex].Tag = road;
            }

            pnlNetworkMap.ShowClosedRoads(closedRoads);
            tabRoadClosures.Text = $"Tramos cerrados ({closedRoads.Length})";
        }

        private void FillRouteSheet(RoutePlan plan)
        {
            dgvRouteSheet.Rows.Clear();
            foreach (RouteLeg leg in plan.GetLegs())
            {
                dgvRouteSheet.Rows.Add(leg.Number, leg.From.Id, leg.To.Id, Describe(leg.To.NodeType),
                    leg.DistanceKm.ToString("0.0"), leg.CumulativeKm.ToString("0.0"),
                    leg.CumulativeMinutes.ToString("0"));
            }
        }

        private void FillTrace(RoutePlan plan)
        {
            ShortestPathTraceStep<string>[] trace = plan.GetTrace();
            dgvDijkstraTrace.Rows.Clear();
            foreach (ShortestPathTraceStep<string> step in trace)
            {
                string neighbor = step.TryGetNeighbor(out string? neighborId) ? neighborId : "—";
                dgvDijkstraTrace.Rows.Add(step.StepNumber, Describe(step.Action), step.Vertex,
                    FormatKm(step.VertexDistance), neighbor, FormatKm(step.EdgeWeight),
                    FormatKm(step.PreviousDistance), FormatKm(step.CandidateDistance), step.HeapSize);
            }

            tabDijkstraTrace.Text = $"Traza de Dijkstra ({trace.Length} pasos)";
        }

        // ================= Animación de la traza (async/await con cancelación) =================

        private async Task AnimateTraceAsync()
        {
            if (currentPlan is null)
            {
                return;
            }

            using var cancellation = new CancellationTokenSource();
            animationCancellation = cancellation;
            EnterAnimationMode();
            string outcome = await TryPlayTraceAsync(currentPlan, cancellation.Token);
            animationCancellation = null;
            if (IsDisposed)
            {
                return;
            }

            LeaveAnimationMode();
            lblRouteSummary.Text = outcome;
        }

        // try/catch en su propia función: la cancelación es un final normal de la animación, no un error. Durante la
        // animación los botones que cambian la ruta están deshabilitados, así que el plan no cambia mientras corre.
        private async Task<string> TryPlayTraceAsync(RoutePlan plan, CancellationToken token)
        {
            try
            {
                await PlayTraceAsync(plan.GetTrace(), token);
                return $"Animación terminada. {DescribePlan(plan)}";
            }
            catch (OperationCanceledException)
            {
                return "Animación cancelada.";
            }
        }

        // Task.Delay espera sin bloquear el hilo de la interfaz (prohibido Thread.Sleep y DoEvents).
        private async Task PlayTraceAsync(ShortestPathTraceStep<string>[] trace, CancellationToken token)
        {
            pnlNetworkMap.ClearTraceMarks();
            tabRouteDetails.SelectedTab = tabDijkstraTrace;
            for (int index = 0; index < trace.Length; index++)
            {
                ShowTraceStep(trace[index], trace.Length);
                await Task.Delay(AnimationDelayMilliseconds(), token);
            }
        }

        private void ShowTraceStep(ShortestPathTraceStep<string> step, int totalSteps)
        {
            dgvDijkstraTrace.CurrentCell = dgvDijkstraTrace.Rows[step.StepNumber - 1].Cells[0];
            lblRouteSummary.Text = $"Paso {step.StepNumber} de {totalSteps}: {Describe(step.Action)} en {step.Vertex}.";
            if (step.Action == ShortestPathTraceAction.Settle)
            {
                pnlNetworkMap.MarkSettled(step.Vertex);
            }
            else if (step.TryGetNeighbor(out string? neighbor))
            {
                pnlNetworkMap.MarkRelaxation(step.Vertex, neighbor);
            }
            else
            {
                pnlNetworkMap.MarkCurrent(step.Vertex);
            }
        }

        // Velocidad 1 (lenta) a 10 (rápida): de 1,000 ms a 100 ms por paso.
        private int AnimationDelayMilliseconds() => 1_100 - trkAnimationSpeed.Value * 100;

        private void EnterAnimationMode()
        {
            btnCalculateRoute.Enabled = false;
            btnAnimateTrace.Enabled = false;
            btnCloseRoad.Enabled = false;
            btnReopenRoad.Enabled = false;
            btnReopenAllRoads.Enabled = false;
            btnCancelAnimation.Enabled = true;
        }

        private void LeaveAnimationMode()
        {
            btnCalculateRoute.Enabled = true;
            btnAnimateTrace.Enabled = currentPlan is not null;
            btnCloseRoad.Enabled = selectedRoad is not null;
            btnReopenRoad.Enabled = true;
            btnReopenAllRoads.Enabled = true;
            btnCancelAnimation.Enabled = false;
            pnlNetworkMap.ClearTraceMarks();
        }
    }
}
