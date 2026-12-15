using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    // Pestaña "Catálogo y Búsqueda" (Fase 4): catálogo (ABB y tabla hash) y seguimiento por número de guía.
    public partial class MainForm
    {
        private void btnSearchTracking_Click(object? sender, EventArgs e) =>
            RunUserAction(SearchShipment, KeepCurrentView, lblTrackingResult);

        private void btnSearchMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(SearchMedicineByCode, KeepCurrentView, lblCatalogInfo);

        private void btnAddMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(RegisterMedicine, RefreshCatalogView, lblCatalogInfo);

        private void btnRemoveMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(RemoveSelectedMedicine, RefreshCatalogView, lblCatalogInfo);

        private void dgvCatalog_SelectionChanged(object? sender, EventArgs e) => ShowSelectedBatches();

        private void cmbStorageType_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is StorageType storageType)
            {
                e.Value = Describe(storageType);
            }
        }

        private void PrepareCatalogTab()
        {
            cmbStorageType.Items.AddRange(
                new object[] { StorageType.Ambient, StorageType.Refrigerated, StorageType.Controlled });
            cmbStorageType.SelectedIndex = 0;
            dtpExpiration.Value = SampleScenarioGenerator.ReferenceDate.AddDays(365).ToDateTime(TimeOnly.MinValue);
        }

        private string SearchShipment()
        {
            ShipmentReport report = dispatchService.TrackShipment(txtTrackingNumber.Text);
            Package package = report.Package;
            return $"{package.TrackingNumber}: pedido {report.Order.Id}, {report.Order.Origin.Name} → " +
                   $"{package.Destination.Name} (CP {package.PostalCode}), {package.WeightKg:0.00} kg, " +
                   $"prioridad {Describe(package.Urgency)}. Estado: {Describe(report)}.";
        }

        private string SearchMedicineByCode()
        {
            Medicine medicine = catalog.FindByCode(txtMedicineCode.Text);
            SelectCatalogRow(medicine.Code);
            return $"{medicine.Code}: {medicine.GenericName} — {Describe(medicine.StorageType)}, " +
                   $"{medicine.TotalStock} piezas en {medicine.BatchCount} lote(s), " +
                   $"{medicine.AvailableStockOn(catalog.ReferenceDate)} vigentes " +
                   $"({Describe(medicine.StatusOn(catalog.ReferenceDate))}).";
        }

        private string RegisterMedicine()
        {
            Medicine medicine = catalog.Register(new MedicineRegistration
            {
                GenericName = txtMedicineName.Text.Trim(),
                StorageType = (StorageType)cmbStorageType.SelectedItem!,
                WeightKg = (double)nudWeightKg.Value,
                Price = nudPrice.Value,
                BatchExpirationDate = DateOnly.FromDateTime(dtpExpiration.Value),
                BatchQuantity = (int)nudBatchQuantity.Value
            });
            txtMedicineName.Clear();
            return $"Alta de {medicine.Code}: {medicine.GenericName}.";
        }

        private string RemoveSelectedMedicine()
        {
            if (dgvCatalog.CurrentRow?.Cells[colCatalogCode.Index].Value is not string medicineCode)
            {
                throw new CatalogException("dar de baja el medicamento", "selecciona un medicamento del catálogo");
            }

            Medicine removed = catalog.Remove(medicineCode);
            return $"Baja de {removed.Code}: {removed.GenericName}. Los pedidos que ya lo tienen lo conservan.";
        }

        // Actualiza la tabla del catálogo y el combo de medicamentos de la pestaña de pedidos.
        private void RefreshCatalogView()
        {
            Medicine[] alphabetical = catalog.GetAlphabetical();
            dgvCatalog.Rows.Clear();
            foreach (Medicine medicine in alphabetical)
            {
                dgvCatalog.Rows.Add(medicine.Code, medicine.GenericName, Describe(medicine.StorageType),
                    medicine.WeightKg.ToString("0.00"), medicine.Price.ToString("0.00"), medicine.TotalStock,
                    Describe(medicine.StatusOn(catalog.ReferenceDate)));
            }

            cmbMedicine.Items.Clear();
            cmbMedicine.Items.AddRange(alphabetical);
            cmbMedicine.SelectedIndex = alphabetical.Length > 0 ? 0 : -1;
            grpCatalog.Text = $"Catálogo (recorrido in-order del ABB): {catalog.Count} medicamentos · " +
                              $"altura del ABB {catalog.TreeHeight} · tabla hash de {catalog.HashCapacity} cubetas";
        }

        private void SelectCatalogRow(string medicineCode)
        {
            foreach (DataGridViewRow row in dgvCatalog.Rows)
            {
                if (row.Cells[colCatalogCode.Index].Value is string code && code == medicineCode)
                {
                    dgvCatalog.CurrentCell = row.Cells[colCatalogCode.Index];
                    return;
                }
            }
        }

        private void ShowSelectedBatches()
        {
            dgvBatches.Rows.Clear();
            if (dgvCatalog.CurrentRow?.Cells[colCatalogCode.Index].Value is not string medicineCode
                || !catalog.TryFindByCode(medicineCode, out Medicine? medicine))
            {
                grpMedicineDetail.Text = "Lotes del medicamento";
                return;
            }

            foreach (Batch batch in medicine.GetBatches())
            {
                dgvBatches.Rows.Add(batch.BatchNumber, batch.ExpirationDate.ToString("dd/MM/yyyy"), batch.Quantity,
                    DescribeExpiration(batch, catalog.ReferenceDate));
            }

            grpMedicineDetail.Text = $"Lotes de {medicine.Code} — {medicine.GenericName}";
        }
    }
}
