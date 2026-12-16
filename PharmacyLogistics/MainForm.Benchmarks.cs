using System.Text;
using PharmacyLogistics.Algorithms;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.UI;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    // Pestaña "Ordenamiento y Benchmarks" (Fase 6): QuickSort de paquetes y benchmarks en segundo plano.
    public partial class MainForm
    {
#if DEBUG
        private const string BuildNote = " Compilado en Debug: los tiempos son mayores que en Release.";
#else
        private const string BuildNote = "";
#endif

        // Resultados de la pestaña "Ordenamiento y Benchmarks": se acumulan conforme llegan, así que una corrida
        // cancelada conserva lo que ya midió.
        private readonly LinkedSequence<SortBenchmarkResult> sortResults = new();
        private readonly LinkedSequence<SearchBenchmarkResult> searchResults = new();
        private PackageSortResult? sortedPackages;
        private CancellationTokenSource? benchmarkCancellation;
        private readonly Button btnExportBenchmark = new() { Dock = DockStyle.Top, Height = 42, Text = "Exportar resultados a CSV", Enabled = false };

        private void btnSortPackages_Click(object? sender, EventArgs e) =>
            RunUserAction(SortPackages, FillSortedPackages, lblSortSummary);

        private void cmbSortCriterion_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is PackageSortCriterion criterion)
            {
                e.Value = Describe(criterion);
            }
        }

        // Los dos botones de opción avisan al cambiar; solo se atiende al que quedó marcado.
        private void rdbBenchmarkKind_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton { Checked: true })
            {
                ShowBenchmarkResults();
            }
        }

        // async void solo aquí: WinForms exige esa firma en los manejadores de eventos.
        private async void btnStartBenchmark_Click(object? sender, EventArgs e) => await RunBenchmarkAsync();

        private void btnCancelBenchmark_Click(object? sender, EventArgs e)
        {
            benchmarkCancellation?.Cancel();
            lblBenchmarkStatus.Text = "Cancelando: termina la corrida en curso y se detiene…";
        }

        private void btnExportBenchmark_Click(object? sender, EventArgs e) => ExportBenchmarkResults();

        private void PrepareSortingTab()
        {
            tabBenchmarkResults.Controls.Add(btnExportBenchmark);
            btnExportBenchmark.Click += btnExportBenchmark_Click;
            cmbSortCriterion.Items.AddRange(new object[]
                { PackageSortCriterion.Urgency, PackageSortCriterion.Weight, PackageSortCriterion.PostalCode });
            cmbSortCriterion.SelectedIndex = 0;
            ShowBenchmarkResults();
        }

        private string SortPackages()
        {
            var criterion = (PackageSortCriterion)cmbSortCriterion.SelectedItem!;
            sortedPackages = packageSortingService.Sort(criterion);
            SortStatistics statistics = sortedPackages.Statistics;
            return $"{sortedPackages.Count} paquetes ordenados por {Describe(criterion).ToLowerInvariant()} con " +
                   $"QuickSort: {statistics.Comparisons:N0} comparaciones y {statistics.Swaps:N0} intercambios.";
        }

        private void FillSortedPackages()
        {
            dgvSortedPackages.Rows.Clear();
            tabSortingDetails.SelectedTab = tabSortedPackages;
            if (sortedPackages is null)
            {
                return;
            }

            Package[] packages = sortedPackages.GetPackages();
            for (int index = 0; index < packages.Length; index++)
            {
                Package package = packages[index];
                dgvSortedPackages.Rows.Add(index + 1, package.TrackingNumber, Describe(package.Urgency),
                    package.WeightKg.ToString("0.00"), package.PostalCode, package.Destination.Id);
            }
        }

        // ================= Benchmark en segundo plano (Task.Run con cancelación) =================

        private async Task RunBenchmarkAsync()
        {
            using var cancellation = new CancellationTokenSource();
            benchmarkCancellation = cancellation;
            EnterBenchmarkMode();
            string outcome = await TryRunBenchmarkAsync(cancellation.Token);
            benchmarkCancellation = null;
            if (IsDisposed)
            {
                return;
            }

            LeaveBenchmarkMode();
            lblBenchmarkStatus.Text = outcome + BuildNote;
        }

        // try/catch en su propia función: cancelar es un final normal del benchmark, no un error.
        private async Task<string> TryRunBenchmarkAsync(CancellationToken token)
        {
            try
            {
                int measurements = rdbSortingBenchmark.Checked
                    ? await RunSortBenchmarkAsync(token)
                    : await RunSearchBenchmarkAsync(token);
                return $"Benchmark terminado: {measurements} mediciones.";
            }
            catch (OperationCanceledException)
            {
                return "Benchmark cancelado; se conservan los resultados ya medidos.";
            }
        }

        // El benchmark corre en un hilo del grupo de hilos (Task.Run): la ventana sigue respondiendo. Progress<T>
        // entrega cada resultado en el hilo de la interfaz, donde sí se pueden tocar los controles.
        private async Task<int> RunSortBenchmarkAsync(CancellationToken token)
        {
            var benchmark = new SortBenchmark(new SortBenchmarkSettings(), new QuickSorter<int>());
            sortResults.Clear();
            StartProgress(benchmark.MeasurementCount);
            var progress = new Progress<SortBenchmarkResult>(AddSortResult);
            SortBenchmarkResult[] results = await Task.Run(() => benchmark.Run(progress, token), token);
            return results.Length;
        }

        private async Task<int> RunSearchBenchmarkAsync(CancellationToken token)
        {
            var benchmark = new SearchBenchmark(new SearchBenchmarkSettings());
            searchResults.Clear();
            StartProgress(benchmark.MeasurementCount);
            var progress = new Progress<SearchBenchmarkResult>(AddSearchResult);
            SearchBenchmarkResult[] results = await Task.Run(() => benchmark.Run(progress, token), token);
            return results.Length;
        }

        private void StartProgress(int measurementCount)
        {
            prgBenchmark.Maximum = measurementCount;
            prgBenchmark.Value = 0;
            ShowBenchmarkResults();
        }

        // Puede llegar justo después de cerrar la ventana: en ese caso ya no se toca ningún control.
        private void AddSortResult(SortBenchmarkResult result)
        {
            if (IsDisposed)
            {
                return;
            }

            sortResults.Add(result);
            AddSortRow(result);
            btnExportBenchmark.Enabled = true;
            AdvanceProgress(sortResults.Count);
        }

        private void AddSearchResult(SearchBenchmarkResult result)
        {
            if (IsDisposed)
            {
                return;
            }

            searchResults.Add(result);
            AddSearchRow(result);
            btnExportBenchmark.Enabled = true;
            AdvanceProgress(searchResults.Count);
        }

        private void AdvanceProgress(int completed)
        {
            prgBenchmark.Value = Math.Min(completed, prgBenchmark.Maximum);
            lblBenchmarkStatus.Text = $"Midiendo en segundo plano: {completed} de {prgBenchmark.Maximum}…";
            RefreshBenchmarkCharts();
        }

        // ================= Tabla y gráficas de resultados =================

        private void ShowBenchmarkResults()
        {
            dgvBenchmarkResults.Rows.Clear();
            bool isSorting = rdbSortingBenchmark.Checked;
            colResultTime.HeaderText = isSorting ? "Mediana (ms)" : "Promedio (ms)";
            colResultComparisons.HeaderText = isSorting ? "Comparaciones" : "Comp. por búsqueda";
            if (isSorting)
            {
                AddSortRows(sortResults.ToArray());
            }
            else
            {
                AddSearchRows(searchResults.ToArray());
            }

            btnExportBenchmark.Enabled = dgvBenchmarkResults.Rows.Count > 0;
            RefreshBenchmarkCharts();
        }

        private void ExportBenchmarkResults()
        {
            if (dgvBenchmarkResults.Rows.Count == 0)
            {
                MessageBox.Show(this, "Primero ejecuta un benchmark para generar resultados.", "Sin resultados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Exportar resultados del benchmark",
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = rdbSortingBenchmark.Checked ? "benchmark_ordenamiento.csv" : "benchmark_busqueda.csv",
                DefaultExt = "csv",
                AddExtension = true
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                File.WriteAllText(dialog.FileName, BuildBenchmarkCsv(), new UTF8Encoding(true));
                lblBenchmarkStatus.Text = $"Resultados exportados a {dialog.FileName}.";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"No se pudo guardar el CSV: {exception.Message}", "Error al exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildBenchmarkCsv()
        {
            var csv = new StringBuilder();
            for (int column = 0; column < dgvBenchmarkResults.Columns.Count; column++)
            {
                if (column > 0) csv.Append(',');
                AppendCsvField(csv, dgvBenchmarkResults.Columns[column].HeaderText);
            }
            csv.AppendLine();
            foreach (DataGridViewRow row in dgvBenchmarkResults.Rows)
            {
                for (int column = 0; column < dgvBenchmarkResults.Columns.Count; column++)
                {
                    if (column > 0) csv.Append(',');
                    AppendCsvField(csv, Convert.ToString(row.Cells[column].Value) ?? string.Empty);
                }
                csv.AppendLine();
            }
            return csv.ToString();
        }

        private static void AppendCsvField(StringBuilder csv, string value) =>
            csv.Append('"').Append(value.Replace("\"", "\"\"")).Append('"');

        private void AddSortRows(SortBenchmarkResult[] results)
        {
            foreach (SortBenchmarkResult result in results)
            {
                AddSortRow(result);
            }
        }

        private void AddSearchRows(SearchBenchmarkResult[] results)
        {
            foreach (SearchBenchmarkResult result in results)
            {
                AddSearchRow(result);
            }
        }

        // Una corrida que no quedó ordenada (o una búsqueda con resultado equivocado) se marca como ERROR en rojo.
        private void AddSortRow(SortBenchmarkResult result)
        {
            int row = dgvBenchmarkResults.Rows.Add(result.Algorithm, result.Size.ToString("N0"),
                Describe(result.DataKind), result.MedianMilliseconds.ToString("0.000"),
                result.Comparisons.ToString("N0"), result.Swaps.ToString("N0"), result.TheoreticalComplexity,
                result.IsVerified ? "Sí" : "ERROR");
            if (!result.IsVerified)
            {
                MarkRowAsError(row);
            }
        }

        private void AddSearchRow(SearchBenchmarkResult result)
        {
            int row = dgvBenchmarkResults.Rows.Add(Describe(result.Structure), result.Size.ToString("N0"),
                $"{result.QueryCount:N0} búsquedas", result.AverageMilliseconds.ToString("0.000"),
                result.AverageComparisonsPerSearch.ToString("0.00"), "—", result.TheoreticalComplexity,
                result.IsVerified ? "Sí" : "ERROR");
            if (!result.IsVerified)
            {
                MarkRowAsError(row);
            }
        }

        private void MarkRowAsError(int row) =>
            dgvBenchmarkResults.Rows[row].DefaultCellStyle.BackColor = Color.MistyRose;

        private void RefreshBenchmarkCharts()
        {
            if (rdbSortingBenchmark.Checked)
            {
                SortBenchmarkResult[] results = sortResults.ToArray();
                pnlTimeChart.ShowChart(BenchmarkCharts.SortTimes(results));
                pnlOperationsChart.ShowChart(BenchmarkCharts.SortComparisons(results));
                return;
            }

            SearchBenchmarkResult[] measured = searchResults.ToArray();
            pnlTimeChart.ShowChart(BenchmarkCharts.SearchTimes(measured));
            pnlOperationsChart.ShowChart(BenchmarkCharts.SearchComparisons(measured));
        }

        private void EnterBenchmarkMode()
        {
            btnStartBenchmark.Enabled = false;
            btnSortPackages.Enabled = false;
            rdbSortingBenchmark.Enabled = false;
            rdbSearchBenchmark.Enabled = false;
            btnCancelBenchmark.Enabled = true;
            tabSortingDetails.SelectedTab = tabBenchmarkResults;
            lblBenchmarkStatus.Text = "Preparando datos y calentando el código…";
        }

        private void LeaveBenchmarkMode()
        {
            btnStartBenchmark.Enabled = true;
            btnSortPackages.Enabled = true;
            rdbSortingBenchmark.Enabled = true;
            rdbSearchBenchmark.Enabled = true;
            btnCancelBenchmark.Enabled = false;
        }
    }
}
