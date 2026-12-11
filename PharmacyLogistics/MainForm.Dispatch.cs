using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    // Pestaña "Pedidos y Despacho": captura e importación de pedidos, buffer de recepción, cola de prioridad,
    // entregas, flota y pila de auditoría.
    public partial class MainForm
    {
        private void btnAddLine_Click(object? sender, EventArgs e) => RunDispatchAction(AddDraftLine);

        private void btnRemoveLine_Click(object? sender, EventArgs e) => RunDispatchAction(RemoveDraftLine);

        private void btnRegisterOrder_Click(object? sender, EventArgs e) => RunDispatchAction(RegisterOrder);

        private void btnClassifyReceived_Click(object? sender, EventArgs e) => RunDispatchAction(ClassifyReceived);

        private void btnDispatchNext_Click(object? sender, EventArgs e) => RunDispatchAction(DispatchNext);

        private void btnUndoLast_Click(object? sender, EventArgs e) => RunDispatchAction(UndoLast);

        private void btnImportOrders_Click(object? sender, EventArgs e) => RunDispatchAction(ImportOrders);

        private void btnMarkDelivered_Click(object? sender, EventArgs e) => RunDispatchAction(MarkDelivered);

        private void btnExportDispatched_Click(object? sender, EventArgs e) => RunDispatchAction(ExportDispatched);

        private void cmbPharmacy_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DistributionNode pharmacy)
            {
                e.Value = $"{Describe(pharmacy)} (C.P. {pharmacy.PostalCode})";
            }
        }

        private void PreparePharmacyControls()
        {
            cmbPharmacy.Items.AddRange(scenario.Pharmacies);
            cmbPharmacy.SelectedIndex = 0;
        }
        private void cmbMedicine_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Medicine medicine)
            {
                e.Value = $"{medicine.Code} — {medicine.GenericName} ({Describe(medicine.StorageType)})";
            }
        }

        private void RunDispatchAction(Func<string> action) =>
            RunUserAction(action, RefreshDispatchView, lblDispatchStatus);

        private string AddDraftLine()
        {
            orderDraft.AddLine((Medicine)cmbMedicine.SelectedItem!, (int)nudQuantity.Value);
            UpdateServiceLevelForDraft();
            return "Renglón agregado al pedido en captura.";
        }

        private string RemoveDraftLine()
        {
            if (dgvOrderLines.CurrentRow?.Cells[colLineCode.Index].Value is not string medicineCode)
            {
                throw new DispatchException("quitar el renglón", "selecciona un renglón de la lista");
            }

            orderDraft.RemoveLine(medicineCode);
            UpdateServiceLevelForDraft();
            return $"Renglón {medicineCode} quitado.";
        }

        private void UpdateServiceLevelForDraft()
        {
            bool hasRefrigeratedMedicine = false;
            foreach (OrderLine line in orderDraft.GetLines())
            {
                if (line.StorageType == StorageType.Refrigerated)
                {
                    hasRefrigeratedMedicine = true;
                    break;
                }
            }

            if (hasRefrigeratedMedicine)
            {
                rdbExpress.Checked = true;
            }

            rdbStandard.Enabled = !hasRefrigeratedMedicine;
        }

        private string RegisterOrder()
        {
            ServiceLevel serviceLevel = rdbExpress.Checked ? ServiceLevel.Express : ServiceLevel.Standard;
            var pharmacy = (DistributionNode)cmbPharmacy.SelectedItem!;
            Order order = dispatchService.RegisterOrder(pharmacy, serviceLevel, orderDraft);
            orderDraft.Clear();
            UpdateServiceLevelForDraft();
            return $"Pedido {order.Id} registrado en el buffer de recepción ({Describe(order.DispatchPriority)}); " +
                   "existencia surtida por FEFO.";
        }

        private string ImportOrders()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Importar pedidos desde JSON",
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return "Importación cancelada.";
            }

            OrderImportResult result = orderImportService.Import(dialog.FileName);
            ShowImportRejections(result);
            return $"Importación terminada: {result.AcceptedCount} pedido(s) aceptado(s) en el buffer de recepción " +
                   $"y {result.RejectedCount} línea(s) rechazada(s).";
        }

        private void ShowImportRejections(OrderImportResult result)
        {
            if (result.RejectedCount == 0)
            {
                return;
            }

            var details = new System.Text.StringBuilder("Líneas rechazadas (las demás sí se importaron):");
            foreach (ImportRejection rejection in result.GetRejected())
            {
                details.AppendLine().Append($"• Línea {rejection.LineNumber}: {rejection.Reason}");
            }

            MessageBox.Show(this, details.ToString(), "Importación con rechazos",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string MarkDelivered()
        {
            if (dgvDispatched.CurrentRow?.Cells[colDispatchedTracking.Index].Value is not string trackingNumber)
            {
                throw new DispatchException("marcar como entregado", "selecciona un pedido de la tabla de despachados");
            }

            DispatchRecord record = dispatchService.MarkDelivered(trackingNumber);
            return $"Pedido {record.Order.Id} entregado en {record.Order.Pharmacy.Name}; " +
                   $"el vehículo {record.Vehicle.Plate} vuelve a estar disponible.";
        }

        private string ExportDispatched()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Exportar despachados a JSON",
                Filter = "Archivos JSON (*.json)|*.json",
                FileName = "despachados.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return "Exportación cancelada.";
            }

            int exported = shipmentExporter.Export(dialog.FileName, dispatchService.GetDispatched());
            return $"Se exportaron {exported} despacho(s) a {dialog.FileName}.";
        }

        private string ClassifyReceived()
        {
            int classified = dispatchService.ClassifyReceived();
            return $"Se clasificaron {classified} pedido(s): pasaron del buffer a la cola de prioridad.";
        }

        private string DispatchNext()
        {
            DispatchRecord record = dispatchService.DispatchNext();
            return $"Pedido {record.Order.Id} ({Describe(record.Package.Urgency)}) despachado en el vehículo " +
                   $"{record.Vehicle.Plate} con la guía {record.Package.TrackingNumber}.";
        }

        private string UndoLast() => $"Se revirtió: {dispatchService.UndoLast()}.";

        private void RefreshDispatchView()
        {
            FillOrderLines();
            FillReceived();
            FillPending();
            FillDispatched();
            FillAuditLog();
            FillFleet();
            btnUndoLast.Enabled = dispatchService.AuditLogCount > 0;
            btnMarkDelivered.Enabled = dispatchService.DispatchedCount > 0;
            btnExportDispatched.Enabled = dispatchService.DispatchedCount > 0;
        }

        private void FillFleet()
        {
            dgvFleet.Rows.Clear();
            foreach (Vehicle vehicle in dispatchService.GetFleet())
            {
                dgvFleet.Rows.Add(vehicle.Plate, DescribeKind(vehicle), Describe(vehicle.Status),
                    DescribeLocation(vehicle));
            }

            lblAvailableVehicles.Text =
                $"Vehículos disponibles: {dispatchService.AvailableVehicleCount} de {dispatchService.VehicleCount}";
        }

        private void FillOrderLines()
        {
            dgvOrderLines.Rows.Clear();
            foreach (OrderLine line in orderDraft.GetLines())
            {
                dgvOrderLines.Rows.Add(line.Medicine.Code, line.Medicine.GenericName, line.Quantity);
            }
        }

        private void FillReceived()
        {
            dgvReceived.Rows.Clear();
            foreach (Order order in dispatchService.GetReceived())
            {
                dgvReceived.Rows.Add(order.Id, order.Pharmacy.Name,Describe(order.ServiceLevel),
                    Describe(order.DispatchPriority), order.ArrivalSequence);
            }

            grpReceived.Text = $"Recibidos (FIFO): {dispatchService.ReceivedCount}";
        }

        private void FillPending()
        {
            dgvPending.Rows.Clear();
            Order[] pending = dispatchService.GetPending();
            for (int position = 0; position < pending.Length; position++)
            {
                Order order = pending[position];
                dgvPending.Rows.Add(position + 1, order.Id, order.Pharmacy.Name,Describe(order.DispatchPriority),
                    order.ArrivalSequence, order.TotalWeightKg.ToString("0.00"), order.RequiresColdChain ? "Sí" : "No");
            }

            grpPending.Text = $"Cola de despacho (por prioridad): {pending.Length}";
        }

        private void FillDispatched()
        {
            dgvDispatched.Rows.Clear();
            foreach (DispatchRecord record in dispatchService.GetDispatched())
            {
                dgvDispatched.Rows.Add(record.Order.Id, record.Package.TrackingNumber, record.Order.Pharmacy.Name,
                    Describe(record.Package.Urgency), record.Vehicle.Plate, record.Package.WeightKg.ToString("0.00"),
                    Describe(record.Status));
            }

            grpDispatched.Text = $"Despachados: {dispatchService.DispatchedCount}";
        }

        // La pila se muestra de la cima al fondo: la operación más reciente queda arriba con el número mayor.
        private void FillAuditLog()
        {
            dgvAuditLog.Rows.Clear();
            string[] descriptions = dispatchService.GetAuditLog();
            for (int index = 0; index < descriptions.Length; index++)
            {
                dgvAuditLog.Rows.Add(descriptions.Length - index, descriptions[index]);
            }
        }
    }
}
