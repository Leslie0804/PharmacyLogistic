namespace PharmacyLogistics
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tabMain = new TabControl();
            tabOrdersDispatch = new TabPage();
            grpPending = new GroupBox();
            dgvPending = new DataGridView();
            colPendingPosition = new DataGridViewTextBoxColumn();
            colPendingOrder = new DataGridViewTextBoxColumn();
            colPendingPharmacy = new DataGridViewTextBoxColumn();
            colPendingPriority = new DataGridViewTextBoxColumn();
            colPendingArrival = new DataGridViewTextBoxColumn();
            colPendingWeight = new DataGridViewTextBoxColumn();
            colPendingColdChain = new DataGridViewTextBoxColumn();
            grpDispatched = new GroupBox();
            dgvDispatched = new DataGridView();
            pnlDispatchedActions = new Panel();
            btnMarkDelivered = new Button();
            btnExportDispatched = new Button();
            colDispatchedPharmacy = new DataGridViewTextBoxColumn();
            colDispatchedStatus = new DataGridViewTextBoxColumn();
            colDispatchedOrder = new DataGridViewTextBoxColumn();
            colDispatchedTracking = new DataGridViewTextBoxColumn();
            colDispatchedPriority = new DataGridViewTextBoxColumn();
            colDispatchedVehicle = new DataGridViewTextBoxColumn();
            colDispatchedWeight = new DataGridViewTextBoxColumn();
            grpReceived = new GroupBox();
            dgvReceived = new DataGridView();
            colReceivedOrder = new DataGridViewTextBoxColumn();
            colReceivedPharmacy = new DataGridViewTextBoxColumn();
            colReceivedServiceLevel = new DataGridViewTextBoxColumn();
            colReceivedPriority = new DataGridViewTextBoxColumn();
            colReceivedArrival = new DataGridViewTextBoxColumn();
            pnlDispatchActions = new Panel();
            btnClassifyReceived = new Button();
            btnDispatchNext = new Button();
            btnUndoLast = new Button();
            btnImportOrders = new Button();
            lblDispatchStatus = new Label();
            pnlRightColumn = new Panel();
            grpFleet = new GroupBox();
            dgvFleet = new DataGridView();
            colFleetPlate = new DataGridViewTextBoxColumn();
            colFleetType = new DataGridViewTextBoxColumn();
            colFleetStatus = new DataGridViewTextBoxColumn();
            colFleetLocation = new DataGridViewTextBoxColumn();
            lblAvailableVehicles = new Label();
            grpAuditLog = new GroupBox();
            dgvAuditLog = new DataGridView();
            colAuditNumber = new DataGridViewTextBoxColumn();
            colAuditDescription = new DataGridViewTextBoxColumn();
            grpNewOrder = new GroupBox();
            lblPharmacy = new Label();
            cmbPharmacy = new ComboBox();
            lblServiceLevel = new Label();
            rdbStandard = new RadioButton();
            rdbExpress = new RadioButton();
            lblMedicine = new Label();
            cmbMedicine = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            btnAddLine = new Button();
            dgvOrderLines = new DataGridView();
            colLineCode = new DataGridViewTextBoxColumn();
            colLineMedicine = new DataGridViewTextBoxColumn();
            colLineQuantity = new DataGridViewTextBoxColumn();
            btnRemoveLine = new Button();
            btnRegisterOrder = new Button();
            tabCatalogSearch = new TabPage();
            grpCatalog = new GroupBox();
            dgvCatalog = new DataGridView();
            colCatalogCode = new DataGridViewTextBoxColumn();
            colCatalogName = new DataGridViewTextBoxColumn();
            colCatalogStorage = new DataGridViewTextBoxColumn();
            colCatalogWeight = new DataGridViewTextBoxColumn();
            colCatalogPrice = new DataGridViewTextBoxColumn();
            colCatalogStock = new DataGridViewTextBoxColumn();
            colCatalogStatus = new DataGridViewTextBoxColumn();
            pnlCatalogSearch = new Panel();
            lblMedicineCode = new Label();
            txtMedicineCode = new TextBox();
            btnSearchMedicine = new Button();
            lblCatalogInfo = new Label();
            grpMedicineDetail = new GroupBox();
            dgvBatches = new DataGridView();
            colBatchNumber = new DataGridViewTextBoxColumn();
            colBatchExpiration = new DataGridViewTextBoxColumn();
            colBatchQuantity = new DataGridViewTextBoxColumn();
            colBatchStatus = new DataGridViewTextBoxColumn();
            btnRemoveMedicine = new Button();
            grpNewMedicine = new GroupBox();
            lblMedicineName = new Label();
            txtMedicineName = new TextBox();
            lblStorageType = new Label();
            cmbStorageType = new ComboBox();
            lblWeight = new Label();
            nudWeightKg = new NumericUpDown();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblBatchQuantity = new Label();
            nudBatchQuantity = new NumericUpDown();
            lblExpiration = new Label();
            dtpExpiration = new DateTimePicker();
            btnAddMedicine = new Button();
            grpTrackingSearch = new GroupBox();
            lblTrackingNumber = new Label();
            txtTrackingNumber = new TextBox();
            btnSearchTracking = new Button();
            lblTrackingResult = new Label();
            tabRoutes = new TabPage();
            pnlNetworkMap = new PharmacyLogistics.UI.NetworkMapPanel();
            tabRouteDetails = new TabControl();
            tabRouteSheet = new TabPage();
            dgvRouteSheet = new DataGridView();
            colLegNumber = new DataGridViewTextBoxColumn();
            colLegFrom = new DataGridViewTextBoxColumn();
            colLegTo = new DataGridViewTextBoxColumn();
            colLegNodeType = new DataGridViewTextBoxColumn();
            colLegKm = new DataGridViewTextBoxColumn();
            colLegCumulativeKm = new DataGridViewTextBoxColumn();
            colLegCumulativeMinutes = new DataGridViewTextBoxColumn();
            tabDijkstraTrace = new TabPage();
            dgvDijkstraTrace = new DataGridView();
            colTraceStep = new DataGridViewTextBoxColumn();
            colTraceAction = new DataGridViewTextBoxColumn();
            colTraceNode = new DataGridViewTextBoxColumn();
            colTraceNodeDistance = new DataGridViewTextBoxColumn();
            colTraceNeighbor = new DataGridViewTextBoxColumn();
            colTraceWeight = new DataGridViewTextBoxColumn();
            colTracePrevious = new DataGridViewTextBoxColumn();
            colTraceCandidate = new DataGridViewTextBoxColumn();
            colTraceHeapSize = new DataGridViewTextBoxColumn();
            tabRoadClosures = new TabPage();
            dgvClosedRoads = new DataGridView();
            colClosedFrom = new DataGridViewTextBoxColumn();
            colClosedTo = new DataGridViewTextBoxColumn();
            colClosedKm = new DataGridViewTextBoxColumn();
            pnlRoadClosureActions = new Panel();
            btnReopenRoad = new Button();
            btnReopenAllRoads = new Button();
            pnlRouteControls = new Panel();
            lblOrigin = new Label();
            cmbOrigin = new ComboBox();
            lblDestination = new Label();
            cmbDestination = new ComboBox();
            btnCalculateRoute = new Button();
            btnAnimateTrace = new Button();
            btnCancelAnimation = new Button();
            lblAnimationSpeed = new Label();
            trkAnimationSpeed = new TrackBar();
            btnCloseRoad = new Button();
            lblSelectedRoad = new Label();
            lblRouteSummary = new Label();
            tabSortingBenchmarks = new TabPage();
            splCharts = new SplitContainer();
            pnlTimeChart = new PharmacyLogistics.UI.ComplexityChartPanel();
            pnlOperationsChart = new PharmacyLogistics.UI.ComplexityChartPanel();
            tabSortingDetails = new TabControl();
            tabSortedPackages = new TabPage();
            dgvSortedPackages = new DataGridView();
            colSortedPosition = new DataGridViewTextBoxColumn();
            colSortedTracking = new DataGridViewTextBoxColumn();
            colSortedUrgency = new DataGridViewTextBoxColumn();
            colSortedWeight = new DataGridViewTextBoxColumn();
            colSortedPostalCode = new DataGridViewTextBoxColumn();
            colSortedDestination = new DataGridViewTextBoxColumn();
            tabBenchmarkResults = new TabPage();
            dgvBenchmarkResults = new DataGridView();
            colResultAlgorithm = new DataGridViewTextBoxColumn();
            colResultSize = new DataGridViewTextBoxColumn();
            colResultDataKind = new DataGridViewTextBoxColumn();
            colResultTime = new DataGridViewTextBoxColumn();
            colResultComparisons = new DataGridViewTextBoxColumn();
            colResultSwaps = new DataGridViewTextBoxColumn();
            colResultComplexity = new DataGridViewTextBoxColumn();
            colResultVerified = new DataGridViewTextBoxColumn();
            pnlSortingControls = new Panel();
            lblSortCriterion = new Label();
            cmbSortCriterion = new ComboBox();
            btnSortPackages = new Button();
            lblSortSummary = new Label();
            lblBenchmarkKind = new Label();
            rdbSortingBenchmark = new RadioButton();
            rdbSearchBenchmark = new RadioButton();
            btnStartBenchmark = new Button();
            btnCancelBenchmark = new Button();
            prgBenchmark = new ProgressBar();
            lblBenchmarkStatus = new Label();
            lblScenarioSummary = new Label();
            tabMain.SuspendLayout();
            tabOrdersDispatch.SuspendLayout();
            grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPending).BeginInit();
            grpDispatched.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDispatched).BeginInit();
            pnlDispatchedActions.SuspendLayout();
            grpReceived.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReceived).BeginInit();
            pnlDispatchActions.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            grpFleet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFleet).BeginInit();
            grpAuditLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).BeginInit();
            grpNewOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderLines).BeginInit();
            tabCatalogSearch.SuspendLayout();
            grpCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
            pnlCatalogSearch.SuspendLayout();
            grpMedicineDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatches).BeginInit();
            grpNewMedicine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeightKg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBatchQuantity).BeginInit();
            grpTrackingSearch.SuspendLayout();
            tabRoutes.SuspendLayout();
            tabRouteDetails.SuspendLayout();
            tabRouteSheet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRouteSheet).BeginInit();
            tabDijkstraTrace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDijkstraTrace).BeginInit();
            tabRoadClosures.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClosedRoads).BeginInit();
            pnlRoadClosureActions.SuspendLayout();
            pnlRouteControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkAnimationSpeed).BeginInit();
            tabSortingBenchmarks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splCharts).BeginInit();
            splCharts.Panel1.SuspendLayout();
            splCharts.Panel2.SuspendLayout();
            splCharts.SuspendLayout();
            tabSortingDetails.SuspendLayout();
            tabSortedPackages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSortedPackages).BeginInit();
            tabBenchmarkResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkResults).BeginInit();
            pnlSortingControls.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabOrdersDispatch);
            tabMain.Controls.Add(tabCatalogSearch);
            tabMain.Controls.Add(tabRoutes);
            tabMain.Controls.Add(tabSortingBenchmarks);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1371, 963);
            tabMain.TabIndex = 0;
            // 
            // tabOrdersDispatch
            // 
            tabOrdersDispatch.Controls.Add(grpPending);
            tabOrdersDispatch.Controls.Add(grpDispatched);
            tabOrdersDispatch.Controls.Add(grpReceived);
            tabOrdersDispatch.Controls.Add(pnlDispatchActions);
            tabOrdersDispatch.Controls.Add(pnlRightColumn);
            tabOrdersDispatch.Controls.Add(grpNewOrder);
            tabOrdersDispatch.Location = new Point(4, 29);
            tabOrdersDispatch.Margin = new Padding(3, 4, 3, 4);
            tabOrdersDispatch.Name = "tabOrdersDispatch";
            tabOrdersDispatch.Padding = new Padding(3, 4, 3, 4);
            tabOrdersDispatch.Size = new Size(1363, 930);
            tabOrdersDispatch.TabIndex = 0;
            tabOrdersDispatch.Text = "Pedidos y Despacho";
            tabOrdersDispatch.UseVisualStyleBackColor = true;
            // 
            // grpPending
            // 
            grpPending.Controls.Add(dgvPending);
            grpPending.Dock = DockStyle.Fill;
            grpPending.Location = new Point(346, 289);
            grpPending.Margin = new Padding(3, 4, 3, 4);
            grpPending.Name = "grpPending";
            grpPending.Padding = new Padding(3, 4, 3, 4);
            grpPending.Size = new Size(634, 337);
            grpPending.TabIndex = 3;
            grpPending.TabStop = false;
            grpPending.Text = "Cola de despacho (por prioridad)";
            // 
            // dgvPending
            // 
            dgvPending.AllowUserToAddRows = false;
            dgvPending.AllowUserToDeleteRows = false;
            dgvPending.AllowUserToResizeRows = false;
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPending.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPending.Columns.AddRange(new DataGridViewColumn[] { colPendingPosition, colPendingOrder, colPendingPharmacy, colPendingPriority, colPendingArrival, colPendingWeight, colPendingColdChain });
            dgvPending.Dock = DockStyle.Fill;
            dgvPending.Location = new Point(3, 24);
            dgvPending.Margin = new Padding(3, 4, 3, 4);
            dgvPending.MultiSelect = false;
            dgvPending.Name = "dgvPending";
            dgvPending.ReadOnly = true;
            dgvPending.RowHeadersVisible = false;
            dgvPending.RowHeadersWidth = 51;
            dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPending.Size = new Size(711, 342);
            dgvPending.TabIndex = 0;
            // 
            // colPendingPosition
            // 
            colPendingPosition.FillWeight = 40F;
            colPendingPosition.HeaderText = "#";
            colPendingPosition.MinimumWidth = 6;
            colPendingPosition.Name = "colPendingPosition";
            colPendingPosition.ReadOnly = true;
            // 
            // colPendingOrder
            // 
            colPendingOrder.FillWeight = 80F;
            colPendingOrder.HeaderText = "Pedido";
            colPendingOrder.MinimumWidth = 6;
            colPendingOrder.Name = "colPendingOrder";
            colPendingOrder.ReadOnly = true;
            // 
            // colPendingPharmacy
            // 
            colPendingPharmacy.FillWeight = 150F;
            colPendingPharmacy.HeaderText = "Farmacia";
            colPendingPharmacy.MinimumWidth = 6;
            colPendingPharmacy.Name = "colPendingPharmacy";
            colPendingPharmacy.ReadOnly = true;
            // 
            // colPendingPriority
            // 
            colPendingPriority.FillWeight = 90F;
            colPendingPriority.HeaderText = "Prioridad";
            colPendingPriority.MinimumWidth = 6;
            colPendingPriority.Name = "colPendingPriority";
            colPendingPriority.ReadOnly = true;
            // 
            // colPendingArrival
            // 
            colPendingArrival.FillWeight = 60F;
            colPendingArrival.HeaderText = "Llegada";
            colPendingArrival.MinimumWidth = 6;
            colPendingArrival.Name = "colPendingArrival";
            colPendingArrival.ReadOnly = true;
            // 
            // colPendingWeight
            // 
            colPendingWeight.FillWeight = 70F;
            colPendingWeight.HeaderText = "Peso (kg)";
            colPendingWeight.MinimumWidth = 6;
            colPendingWeight.Name = "colPendingWeight";
            colPendingWeight.ReadOnly = true;
            // 
            // colPendingColdChain
            // 
            colPendingColdChain.FillWeight = 50F;
            colPendingColdChain.HeaderText = "Frío";
            colPendingColdChain.MinimumWidth = 6;
            colPendingColdChain.Name = "colPendingColdChain";
            colPendingColdChain.ReadOnly = true;
            // 
            // grpDispatched
            // 
            grpDispatched.Controls.Add(dgvDispatched);
            grpDispatched.Controls.Add(pnlDispatchedActions);
            grpDispatched.Dock = DockStyle.Bottom;
            grpDispatched.Location = new Point(346, 626);
            grpDispatched.Margin = new Padding(3, 4, 3, 4);
            grpDispatched.Name = "grpDispatched";
            grpDispatched.Padding = new Padding(3, 4, 3, 4);
            grpDispatched.Size = new Size(634, 300);
            grpDispatched.TabIndex = 4;
            grpDispatched.TabStop = false;
            grpDispatched.Text = "Despachados";
            // 
            // dgvDispatched
            // 
            dgvDispatched.AllowUserToAddRows = false;
            dgvDispatched.AllowUserToDeleteRows = false;
            dgvDispatched.AllowUserToResizeRows = false;
            dgvDispatched.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDispatched.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDispatched.Columns.AddRange(new DataGridViewColumn[] { colDispatchedOrder, colDispatchedTracking, colDispatchedPharmacy, colDispatchedPriority, colDispatchedVehicle, colDispatchedWeight, colDispatchedStatus });
            dgvDispatched.Dock = DockStyle.Fill;
            dgvDispatched.Location = new Point(3, 72);
            dgvDispatched.Margin = new Padding(3, 4, 3, 4);
            dgvDispatched.MultiSelect = false;
            dgvDispatched.Name = "dgvDispatched";
            dgvDispatched.ReadOnly = true;
            dgvDispatched.RowHeadersVisible = false;
            dgvDispatched.RowHeadersWidth = 51;
            dgvDispatched.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDispatched.Size = new Size(628, 224);
            dgvDispatched.TabIndex = 0;
            // 
            // colDispatchedOrder
            // 
            colDispatchedOrder.HeaderText = "Pedido";
            colDispatchedOrder.MinimumWidth = 6;
            colDispatchedOrder.Name = "colDispatchedOrder";
            colDispatchedOrder.ReadOnly = true;
            // 
            // colDispatchedTracking
            // 
            colDispatchedTracking.HeaderText = "Guía";
            colDispatchedTracking.MinimumWidth = 6;
            colDispatchedTracking.Name = "colDispatchedTracking";
            colDispatchedTracking.ReadOnly = true;
            // 
            // colDispatchedPriority
            // 
            colDispatchedPriority.HeaderText = "Prioridad";
            colDispatchedPriority.MinimumWidth = 6;
            colDispatchedPriority.Name = "colDispatchedPriority";
            colDispatchedPriority.ReadOnly = true;
            // 
            // colDispatchedVehicle
            // 
            colDispatchedVehicle.HeaderText = "Vehículo";
            colDispatchedVehicle.MinimumWidth = 6;
            colDispatchedVehicle.Name = "colDispatchedVehicle";
            colDispatchedVehicle.ReadOnly = true;
            // 
            // colDispatchedWeight
            // 
            colDispatchedWeight.HeaderText = "Peso (kg)";
            colDispatchedWeight.MinimumWidth = 6;
            colDispatchedWeight.Name = "colDispatchedWeight";
            colDispatchedWeight.ReadOnly = true;
            //
            // colDispatchedPharmacy
            //
            colDispatchedPharmacy.FillWeight = 150F;
            colDispatchedPharmacy.HeaderText = "Farmacia";
            colDispatchedPharmacy.MinimumWidth = 6;
            colDispatchedPharmacy.Name = "colDispatchedPharmacy";
            colDispatchedPharmacy.ReadOnly = true;
            //
            // colDispatchedStatus
            //
            colDispatchedStatus.HeaderText = "Estado";
            colDispatchedStatus.MinimumWidth = 6;
            colDispatchedStatus.Name = "colDispatchedStatus";
            colDispatchedStatus.ReadOnly = true;
            //
            // pnlDispatchedActions
            //
            pnlDispatchedActions.Controls.Add(btnMarkDelivered);
            pnlDispatchedActions.Controls.Add(btnExportDispatched);
            pnlDispatchedActions.Dock = DockStyle.Top;
            pnlDispatchedActions.Location = new Point(3, 24);
            pnlDispatchedActions.Margin = new Padding(3, 4, 3, 4);
            pnlDispatchedActions.Name = "pnlDispatchedActions";
            pnlDispatchedActions.Size = new Size(628, 48);
            pnlDispatchedActions.TabIndex = 1;
            //
            // btnMarkDelivered
            //
            btnMarkDelivered.Location = new Point(4, 4);
            btnMarkDelivered.Margin = new Padding(3, 4, 3, 4);
            btnMarkDelivered.Name = "btnMarkDelivered";
            btnMarkDelivered.Size = new Size(190, 40);
            btnMarkDelivered.TabIndex = 0;
            btnMarkDelivered.Text = "Marcar como entregado";
            btnMarkDelivered.UseVisualStyleBackColor = true;
            btnMarkDelivered.Click += btnMarkDelivered_Click;
            //
            // btnExportDispatched
            //
            btnExportDispatched.Location = new Point(200, 4);
            btnExportDispatched.Margin = new Padding(3, 4, 3, 4);
            btnExportDispatched.Name = "btnExportDispatched";
            btnExportDispatched.Size = new Size(190, 40);
            btnExportDispatched.TabIndex = 1;
            btnExportDispatched.Text = "Exportar a JSON";
            btnExportDispatched.UseVisualStyleBackColor = true;
            btnExportDispatched.Click += btnExportDispatched_Click;
            // 
            // grpReceived
            // 
            grpReceived.Controls.Add(dgvReceived);
            grpReceived.Dock = DockStyle.Top;
            grpReceived.Location = new Point(346, 89);
            grpReceived.Margin = new Padding(3, 4, 3, 4);
            grpReceived.Name = "grpReceived";
            grpReceived.Padding = new Padding(3, 4, 3, 4);
            grpReceived.Size = new Size(634, 200);
            grpReceived.TabIndex = 2;
            grpReceived.TabStop = false;
            grpReceived.Text = "Recibidos (FIFO)";
            // 
            // dgvReceived
            // 
            dgvReceived.AllowUserToAddRows = false;
            dgvReceived.AllowUserToDeleteRows = false;
            dgvReceived.AllowUserToResizeRows = false;
            dgvReceived.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceived.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceived.Columns.AddRange(new DataGridViewColumn[] { colReceivedOrder, colReceivedPharmacy, colReceivedServiceLevel, colReceivedPriority, colReceivedArrival });
            dgvReceived.Dock = DockStyle.Fill;
            dgvReceived.Location = new Point(3, 24);
            dgvReceived.Margin = new Padding(3, 4, 3, 4);
            dgvReceived.MultiSelect = false;
            dgvReceived.Name = "dgvReceived";
            dgvReceived.ReadOnly = true;
            dgvReceived.RowHeadersVisible = false;
            dgvReceived.RowHeadersWidth = 51;
            dgvReceived.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceived.Size = new Size(711, 172);
            dgvReceived.TabIndex = 0;
            // 
            // colReceivedOrder
            // 
            colReceivedOrder.HeaderText = "Pedido";
            colReceivedOrder.MinimumWidth = 6;
            colReceivedOrder.Name = "colReceivedOrder";
            colReceivedOrder.ReadOnly = true;
            // 
            // colReceivedPharmacy
            // 
            colReceivedPharmacy.FillWeight = 150F;
            colReceivedPharmacy.HeaderText = "Farmacia";
            colReceivedPharmacy.MinimumWidth = 6;
            colReceivedPharmacy.Name = "colReceivedPharmacy";
            colReceivedPharmacy.ReadOnly = true;
            // 
            // colReceivedServiceLevel
            // 
            colReceivedServiceLevel.HeaderText = "Servicio";
            colReceivedServiceLevel.MinimumWidth = 6;
            colReceivedServiceLevel.Name = "colReceivedServiceLevel";
            colReceivedServiceLevel.ReadOnly = true;
            // 
            // colReceivedPriority
            // 
            colReceivedPriority.HeaderText = "Prioridad";
            colReceivedPriority.MinimumWidth = 6;
            colReceivedPriority.Name = "colReceivedPriority";
            colReceivedPriority.ReadOnly = true;
            // 
            // colReceivedArrival
            // 
            colReceivedArrival.FillWeight = 60F;
            colReceivedArrival.HeaderText = "Llegada";
            colReceivedArrival.MinimumWidth = 6;
            colReceivedArrival.Name = "colReceivedArrival";
            colReceivedArrival.ReadOnly = true;
            // 
            // pnlDispatchActions
            // 
            pnlDispatchActions.Controls.Add(btnClassifyReceived);
            pnlDispatchActions.Controls.Add(btnDispatchNext);
            pnlDispatchActions.Controls.Add(btnUndoLast);
            pnlDispatchActions.Controls.Add(btnImportOrders);
            pnlDispatchActions.Controls.Add(lblDispatchStatus);
            pnlDispatchActions.Dock = DockStyle.Top;
            pnlDispatchActions.Location = new Point(346, 4);
            pnlDispatchActions.Margin = new Padding(3, 4, 3, 4);
            pnlDispatchActions.Name = "pnlDispatchActions";
            pnlDispatchActions.Size = new Size(634, 85);
            pnlDispatchActions.TabIndex = 1;
            // 
            // btnClassifyReceived
            // 
            btnClassifyReceived.Location = new Point(7, 8);
            btnClassifyReceived.Margin = new Padding(3, 4, 3, 4);
            btnClassifyReceived.Name = "btnClassifyReceived";
            btnClassifyReceived.Size = new Size(137, 40);
            btnClassifyReceived.TabIndex = 0;
            btnClassifyReceived.Text = "Clasificar recibidos";
            btnClassifyReceived.UseVisualStyleBackColor = true;
            btnClassifyReceived.Click += btnClassifyReceived_Click;
            // 
            // btnDispatchNext
            // 
            btnDispatchNext.Location = new Point(151, 8);
            btnDispatchNext.Margin = new Padding(3, 4, 3, 4);
            btnDispatchNext.Name = "btnDispatchNext";
            btnDispatchNext.Size = new Size(137, 40);
            btnDispatchNext.TabIndex = 1;
            btnDispatchNext.Text = "Despachar siguiente";
            btnDispatchNext.UseVisualStyleBackColor = true;
            btnDispatchNext.Click += btnDispatchNext_Click;
            // 
            // btnUndoLast
            // 
            btnUndoLast.Location = new Point(295, 8);
            btnUndoLast.Margin = new Padding(3, 4, 3, 4);
            btnUndoLast.Name = "btnUndoLast";
            btnUndoLast.Size = new Size(194, 40);
            btnUndoLast.TabIndex = 2;
            btnUndoLast.Text = "Revertir última operación";
            btnUndoLast.UseVisualStyleBackColor = true;
            btnUndoLast.Click += btnUndoLast_Click;
            //
            // btnImportOrders
            //
            btnImportOrders.Location = new Point(496, 8);
            btnImportOrders.Margin = new Padding(3, 4, 3, 4);
            btnImportOrders.Name = "btnImportOrders";
            btnImportOrders.Size = new Size(170, 40);
            btnImportOrders.TabIndex = 4;
            btnImportOrders.Text = "Importar pedidos (JSON)";
            btnImportOrders.UseVisualStyleBackColor = true;
            btnImportOrders.Click += btnImportOrders_Click;
            // 
            // lblDispatchStatus
            // 
            lblDispatchStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDispatchStatus.AutoEllipsis = true;
            lblDispatchStatus.Location = new Point(7, 53);
            lblDispatchStatus.Name = "lblDispatchStatus";
            lblDispatchStatus.Size = new Size(621, 27);
            lblDispatchStatus.TabIndex = 3;
            lblDispatchStatus.Text = "Listo.";
            lblDispatchStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlRightColumn
            //
            pnlRightColumn.Controls.Add(grpAuditLog);
            pnlRightColumn.Controls.Add(grpFleet);
            pnlRightColumn.Dock = DockStyle.Right;
            pnlRightColumn.Location = new Point(980, 4);
            pnlRightColumn.Margin = new Padding(3, 4, 3, 4);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Size = new Size(380, 922);
            pnlRightColumn.TabIndex = 5;
            //
            // grpFleet
            //
            grpFleet.Controls.Add(dgvFleet);
            grpFleet.Controls.Add(lblAvailableVehicles);
            grpFleet.Dock = DockStyle.Bottom;
            grpFleet.Location = new Point(0, 572);
            grpFleet.Margin = new Padding(3, 4, 3, 4);
            grpFleet.Name = "grpFleet";
            grpFleet.Padding = new Padding(3, 4, 3, 4);
            grpFleet.Size = new Size(380, 350);
            grpFleet.TabIndex = 1;
            grpFleet.TabStop = false;
            grpFleet.Text = "Flota";
            //
            // lblAvailableVehicles
            //
            lblAvailableVehicles.Dock = DockStyle.Top;
            lblAvailableVehicles.Location = new Point(3, 24);
            lblAvailableVehicles.Name = "lblAvailableVehicles";
            lblAvailableVehicles.Size = new Size(374, 28);
            lblAvailableVehicles.TabIndex = 0;
            lblAvailableVehicles.Text = "VehÃ­culos disponibles:";
            lblAvailableVehicles.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dgvFleet
            //
            dgvFleet.AllowUserToAddRows = false;
            dgvFleet.AllowUserToDeleteRows = false;
            dgvFleet.AllowUserToResizeRows = false;
            dgvFleet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFleet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFleet.Columns.AddRange(new DataGridViewColumn[] { colFleetPlate, colFleetType, colFleetStatus, colFleetLocation });
            dgvFleet.Dock = DockStyle.Fill;
            dgvFleet.Location = new Point(3, 52);
            dgvFleet.Margin = new Padding(3, 4, 3, 4);
            dgvFleet.MultiSelect = false;
            dgvFleet.Name = "dgvFleet";
            dgvFleet.ReadOnly = true;
            dgvFleet.RowHeadersVisible = false;
            dgvFleet.RowHeadersWidth = 51;
            dgvFleet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFleet.Size = new Size(374, 294);
            dgvFleet.TabIndex = 1;
            //
            // colFleetPlate
            //
            colFleetPlate.FillWeight = 60F;
            colFleetPlate.HeaderText = "Placa";
            colFleetPlate.MinimumWidth = 6;
            colFleetPlate.Name = "colFleetPlate";
            colFleetPlate.ReadOnly = true;
            //
            // colFleetType
            //
            colFleetType.FillWeight = 70F;
            colFleetType.HeaderText = "Tipo";
            colFleetType.MinimumWidth = 6;
            colFleetType.Name = "colFleetType";
            colFleetType.ReadOnly = true;
            //
            // colFleetStatus
            //
            colFleetStatus.FillWeight = 65F;
            colFleetStatus.HeaderText = "Estado";
            colFleetStatus.MinimumWidth = 6;
            colFleetStatus.Name = "colFleetStatus";
            colFleetStatus.ReadOnly = true;
            //
            // colFleetLocation
            //
            colFleetLocation.FillWeight = 160F;
            colFleetLocation.HeaderText = "UbicaciÃ³n";
            colFleetLocation.MinimumWidth = 6;
            colFleetLocation.Name = "colFleetLocation";
            colFleetLocation.ReadOnly = true;
            //
            // grpAuditLog
            // 
            grpAuditLog.Controls.Add(dgvAuditLog);
            grpAuditLog.Dock = DockStyle.Fill;
            grpAuditLog.Location = new Point(0, 0);
            grpAuditLog.Margin = new Padding(3, 4, 3, 4);
            grpAuditLog.Name = "grpAuditLog";
            grpAuditLog.Padding = new Padding(3, 4, 3, 4);
            grpAuditLog.Size = new Size(380, 572);
            grpAuditLog.TabIndex = 0;
            grpAuditLog.TabStop = false;
            grpAuditLog.Text = "Bitácora de auditoría";
            // 
            // dgvAuditLog
            // 
            dgvAuditLog.AllowUserToAddRows = false;
            dgvAuditLog.AllowUserToDeleteRows = false;
            dgvAuditLog.AllowUserToResizeRows = false;
            dgvAuditLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuditLog.Columns.AddRange(new DataGridViewColumn[] { colAuditNumber, colAuditDescription });
            dgvAuditLog.Dock = DockStyle.Fill;
            dgvAuditLog.Location = new Point(3, 24);
            dgvAuditLog.Margin = new Padding(3, 4, 3, 4);
            dgvAuditLog.MultiSelect = false;
            dgvAuditLog.Name = "dgvAuditLog";
            dgvAuditLog.ReadOnly = true;
            dgvAuditLog.RowHeadersVisible = false;
            dgvAuditLog.RowHeadersWidth = 51;
            dgvAuditLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditLog.Size = new Size(374, 544);
            dgvAuditLog.TabIndex = 0;
            // 
            // colAuditNumber
            // 
            colAuditNumber.FillWeight = 25F;
            colAuditNumber.HeaderText = "#";
            colAuditNumber.MinimumWidth = 6;
            colAuditNumber.Name = "colAuditNumber";
            colAuditNumber.ReadOnly = true;
            // 
            // colAuditDescription
            // 
            colAuditDescription.HeaderText = "Operación (la más reciente arriba)";
            colAuditDescription.MinimumWidth = 6;
            colAuditDescription.Name = "colAuditDescription";
            colAuditDescription.ReadOnly = true;
            // 
            // grpNewOrder
            // 
            grpNewOrder.Controls.Add(lblPharmacy);
            grpNewOrder.Controls.Add(cmbPharmacy);
            grpNewOrder.Controls.Add(lblServiceLevel);
            grpNewOrder.Controls.Add(rdbStandard);
            grpNewOrder.Controls.Add(rdbExpress);
            grpNewOrder.Controls.Add(lblMedicine);
            grpNewOrder.Controls.Add(cmbMedicine);
            grpNewOrder.Controls.Add(lblQuantity);
            grpNewOrder.Controls.Add(nudQuantity);
            grpNewOrder.Controls.Add(btnAddLine);
            grpNewOrder.Controls.Add(dgvOrderLines);
            grpNewOrder.Controls.Add(btnRemoveLine);
            grpNewOrder.Controls.Add(btnRegisterOrder);
            grpNewOrder.Dock = DockStyle.Left;
            grpNewOrder.Location = new Point(3, 4);
            grpNewOrder.Margin = new Padding(3, 4, 3, 4);
            grpNewOrder.Name = "grpNewOrder";
            grpNewOrder.Padding = new Padding(3, 4, 3, 4);
            grpNewOrder.Size = new Size(343, 922);
            grpNewOrder.TabIndex = 0;
            grpNewOrder.TabStop = false;
            grpNewOrder.Text = "Registrar pedido";
            // 
            // lblPharmacy
            // 
            lblPharmacy.AutoSize = true;
            lblPharmacy.Location = new Point(14, 32);
            lblPharmacy.Name = "lblPharmacy";
            lblPharmacy.Size = new Size(58, 20);
            lblPharmacy.TabIndex = 0;
            lblPharmacy.Text = "Farmacia:";
            // 
            // cmbPharmacy
            // 
            cmbPharmacy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbPharmacy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPharmacy.DropDownWidth = 360;
            cmbPharmacy.FormattingEnabled = true;
            cmbPharmacy.Location = new Point(14, 59);
            cmbPharmacy.Margin = new Padding(3, 4, 3, 4);
            cmbPharmacy.Name = "cmbPharmacy";
            cmbPharmacy.Size = new Size(315, 28);
            cmbPharmacy.TabIndex = 1;
            cmbPharmacy.Format += cmbPharmacy_Format;
            // 
            // lblServiceLevel
            // 
            lblServiceLevel.AutoSize = true;
            lblServiceLevel.Location = new Point(14, 101);
            lblServiceLevel.Name = "lblServiceLevel";
            lblServiceLevel.Size = new Size(121, 20);
            lblServiceLevel.TabIndex = 2;
            lblServiceLevel.Text = "Nivel de servicio:";
            // 
            // rdbStandard
            // 
            rdbStandard.AutoSize = true;
            rdbStandard.Checked = true;
            rdbStandard.Location = new Point(14, 128);
            rdbStandard.Margin = new Padding(3, 4, 3, 4);
            rdbStandard.Name = "rdbStandard";
            rdbStandard.Size = new Size(87, 24);
            rdbStandard.TabIndex = 3;
            rdbStandard.TabStop = true;
            rdbStandard.Text = "Estándar";
            rdbStandard.UseVisualStyleBackColor = true;
            // 
            // rdbExpress
            // 
            rdbExpress.AutoSize = true;
            rdbExpress.Location = new Point(114, 128);
            rdbExpress.Margin = new Padding(3, 4, 3, 4);
            rdbExpress.Name = "rdbExpress";
            rdbExpress.Size = new Size(79, 24);
            rdbExpress.TabIndex = 4;
            rdbExpress.Text = "Express";
            rdbExpress.UseVisualStyleBackColor = true;
            // 
            // lblMedicine
            // 
            lblMedicine.AutoSize = true;
            lblMedicine.Location = new Point(14, 168);
            lblMedicine.Name = "lblMedicine";
            lblMedicine.Size = new Size(104, 20);
            lblMedicine.TabIndex = 5;
            lblMedicine.Text = "Medicamento:";
            // 
            // cmbMedicine
            // 
            cmbMedicine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.DropDownWidth = 460;
            cmbMedicine.FormattingEnabled = true;
            cmbMedicine.Location = new Point(14, 195);
            cmbMedicine.Margin = new Padding(3, 4, 3, 4);
            cmbMedicine.Name = "cmbMedicine";
            cmbMedicine.Size = new Size(315, 28);
            cmbMedicine.TabIndex = 6;
            cmbMedicine.Format += cmbMedicine_Format;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(14, 237);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(72, 20);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Cantidad:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(14, 264);
            nudQuantity.Margin = new Padding(3, 4, 3, 4);
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(80, 27);
            nudQuantity.TabIndex = 8;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddLine
            // 
            btnAddLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddLine.Location = new Point(103, 261);
            btnAddLine.Margin = new Padding(3, 4, 3, 4);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(226, 36);
            btnAddLine.TabIndex = 9;
            btnAddLine.Text = "Agregar renglón";
            btnAddLine.UseVisualStyleBackColor = true;
            btnAddLine.Click += btnAddLine_Click;
            // 
            // dgvOrderLines
            // 
            dgvOrderLines.AllowUserToAddRows = false;
            dgvOrderLines.AllowUserToDeleteRows = false;
            dgvOrderLines.AllowUserToResizeRows = false;
            dgvOrderLines.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderLines.Columns.AddRange(new DataGridViewColumn[] { colLineCode, colLineMedicine, colLineQuantity });
            dgvOrderLines.Location = new Point(14, 309);
            dgvOrderLines.Margin = new Padding(3, 4, 3, 4);
            dgvOrderLines.MultiSelect = false;
            dgvOrderLines.Name = "dgvOrderLines";
            dgvOrderLines.ReadOnly = true;
            dgvOrderLines.RowHeadersVisible = false;
            dgvOrderLines.RowHeadersWidth = 51;
            dgvOrderLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderLines.Size = new Size(315, 538);
            dgvOrderLines.TabIndex = 10;
            // 
            // colLineCode
            // 
            colLineCode.FillWeight = 70F;
            colLineCode.HeaderText = "Clave";
            colLineCode.MinimumWidth = 6;
            colLineCode.Name = "colLineCode";
            colLineCode.ReadOnly = true;
            // 
            // colLineMedicine
            // 
            colLineMedicine.FillWeight = 160F;
            colLineMedicine.HeaderText = "Medicamento";
            colLineMedicine.MinimumWidth = 6;
            colLineMedicine.Name = "colLineMedicine";
            colLineMedicine.ReadOnly = true;
            // 
            // colLineQuantity
            // 
            colLineQuantity.FillWeight = 45F;
            colLineQuantity.HeaderText = "Cant.";
            colLineQuantity.MinimumWidth = 6;
            colLineQuantity.Name = "colLineQuantity";
            colLineQuantity.ReadOnly = true;
            // 
            // btnRemoveLine
            // 
            btnRemoveLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemoveLine.Location = new Point(14, 861);
            btnRemoveLine.Margin = new Padding(3, 4, 3, 4);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(149, 43);
            btnRemoveLine.TabIndex = 11;
            btnRemoveLine.Text = "Eliminar pedido";
            btnRemoveLine.UseVisualStyleBackColor = true;
            btnRemoveLine.Click += btnRemoveLine_Click;
            // 
            // btnRegisterOrder
            // 
            btnRegisterOrder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegisterOrder.Location = new Point(181, 861);
            btnRegisterOrder.Margin = new Padding(3, 4, 3, 4);
            btnRegisterOrder.Name = "btnRegisterOrder";
            btnRegisterOrder.Size = new Size(149, 43);
            btnRegisterOrder.TabIndex = 12;
            btnRegisterOrder.Text = "Registrar pedido";
            btnRegisterOrder.UseVisualStyleBackColor = true;
            btnRegisterOrder.Click += btnRegisterOrder_Click;
            // 
            // tabCatalogSearch
            // 
            tabCatalogSearch.Controls.Add(grpCatalog);
            tabCatalogSearch.Controls.Add(grpMedicineDetail);
            tabCatalogSearch.Controls.Add(grpNewMedicine);
            tabCatalogSearch.Controls.Add(grpTrackingSearch);
            tabCatalogSearch.Location = new Point(4, 29);
            tabCatalogSearch.Margin = new Padding(3, 4, 3, 4);
            tabCatalogSearch.Name = "tabCatalogSearch";
            tabCatalogSearch.Padding = new Padding(3, 4, 3, 4);
            tabCatalogSearch.Size = new Size(1363, 930);
            tabCatalogSearch.TabIndex = 1;
            tabCatalogSearch.Text = "Catálogo y Búsqueda";
            tabCatalogSearch.UseVisualStyleBackColor = true;
            // 
            // grpCatalog
            // 
            grpCatalog.Controls.Add(dgvCatalog);
            grpCatalog.Controls.Add(pnlCatalogSearch);
            grpCatalog.Dock = DockStyle.Fill;
            grpCatalog.Location = new Point(3, 151);
            grpCatalog.Margin = new Padding(3, 4, 3, 4);
            grpCatalog.Name = "grpCatalog";
            grpCatalog.Padding = new Padding(3, 4, 3, 4);
            grpCatalog.Size = new Size(1014, 548);
            grpCatalog.TabIndex = 1;
            grpCatalog.TabStop = false;
            grpCatalog.Text = "Catálogo (recorrido in-order del ABB)";
            // 
            // dgvCatalog
            // 
            dgvCatalog.AllowUserToAddRows = false;
            dgvCatalog.AllowUserToDeleteRows = false;
            dgvCatalog.AllowUserToResizeRows = false;
            dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCatalog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalog.Columns.AddRange(new DataGridViewColumn[] { colCatalogCode, colCatalogName, colCatalogStorage, colCatalogWeight, colCatalogPrice, colCatalogStock, colCatalogStatus });
            dgvCatalog.Dock = DockStyle.Fill;
            dgvCatalog.Location = new Point(3, 77);
            dgvCatalog.Margin = new Padding(3, 4, 3, 4);
            dgvCatalog.MultiSelect = false;
            dgvCatalog.Name = "dgvCatalog";
            dgvCatalog.ReadOnly = true;
            dgvCatalog.RowHeadersVisible = false;
            dgvCatalog.RowHeadersWidth = 51;
            dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalog.Size = new Size(1008, 467);
            dgvCatalog.TabIndex = 1;
            dgvCatalog.SelectionChanged += dgvCatalog_SelectionChanged;
            // 
            // colCatalogCode
            // 
            colCatalogCode.FillWeight = 60F;
            colCatalogCode.HeaderText = "Clave";
            colCatalogCode.MinimumWidth = 6;
            colCatalogCode.Name = "colCatalogCode";
            colCatalogCode.ReadOnly = true;
            // 
            // colCatalogName
            // 
            colCatalogName.FillWeight = 220F;
            colCatalogName.HeaderText = "Nombre genérico";
            colCatalogName.MinimumWidth = 6;
            colCatalogName.Name = "colCatalogName";
            colCatalogName.ReadOnly = true;
            // 
            // colCatalogStorage
            // 
            colCatalogStorage.FillWeight = 80F;
            colCatalogStorage.HeaderText = "Almacenamiento";
            colCatalogStorage.MinimumWidth = 6;
            colCatalogStorage.Name = "colCatalogStorage";
            colCatalogStorage.ReadOnly = true;
            // 
            // colCatalogWeight
            // 
            colCatalogWeight.FillWeight = 55F;
            colCatalogWeight.HeaderText = "Peso (kg)";
            colCatalogWeight.MinimumWidth = 6;
            colCatalogWeight.Name = "colCatalogWeight";
            colCatalogWeight.ReadOnly = true;
            // 
            // colCatalogPrice
            // 
            colCatalogPrice.FillWeight = 60F;
            colCatalogPrice.HeaderText = "Precio ($)";
            colCatalogPrice.MinimumWidth = 6;
            colCatalogPrice.Name = "colCatalogPrice";
            colCatalogPrice.ReadOnly = true;
            // 
            // colCatalogStock
            // 
            colCatalogStock.FillWeight = 60F;
            colCatalogStock.HeaderText = "Existencias";
            colCatalogStock.MinimumWidth = 6;
            colCatalogStock.Name = "colCatalogStock";
            colCatalogStock.ReadOnly = true;
            //
            // colCatalogStatus
            //
            colCatalogStatus.FillWeight = 60F;
            colCatalogStatus.HeaderText = "Estado";
            colCatalogStatus.MinimumWidth = 6;
            colCatalogStatus.Name = "colCatalogStatus";
            colCatalogStatus.ReadOnly = true;
            // 
            // pnlCatalogSearch
            // 
            pnlCatalogSearch.Controls.Add(lblMedicineCode);
            pnlCatalogSearch.Controls.Add(txtMedicineCode);
            pnlCatalogSearch.Controls.Add(btnSearchMedicine);
            pnlCatalogSearch.Controls.Add(lblCatalogInfo);
            pnlCatalogSearch.Dock = DockStyle.Top;
            pnlCatalogSearch.Location = new Point(3, 24);
            pnlCatalogSearch.Margin = new Padding(3, 4, 3, 4);
            pnlCatalogSearch.Name = "pnlCatalogSearch";
            pnlCatalogSearch.Size = new Size(1008, 53);
            pnlCatalogSearch.TabIndex = 0;
            // 
            // lblMedicineCode
            // 
            lblMedicineCode.AutoSize = true;
            lblMedicineCode.Location = new Point(7, 16);
            lblMedicineCode.Name = "lblMedicineCode";
            lblMedicineCode.Size = new Size(48, 20);
            lblMedicineCode.TabIndex = 0;
            lblMedicineCode.Text = "Clave:";
            // 
            // txtMedicineCode
            // 
            txtMedicineCode.Location = new Point(59, 11);
            txtMedicineCode.Margin = new Padding(3, 4, 3, 4);
            txtMedicineCode.Name = "txtMedicineCode";
            txtMedicineCode.PlaceholderText = "MED-0001";
            txtMedicineCode.Size = new Size(137, 27);
            txtMedicineCode.TabIndex = 1;
            // 
            // btnSearchMedicine
            // 
            btnSearchMedicine.Location = new Point(206, 9);
            btnSearchMedicine.Margin = new Padding(3, 4, 3, 4);
            btnSearchMedicine.Name = "btnSearchMedicine";
            btnSearchMedicine.Size = new Size(149, 36);
            btnSearchMedicine.TabIndex = 2;
            btnSearchMedicine.Text = "Buscar por clave";
            btnSearchMedicine.UseVisualStyleBackColor = true;
            btnSearchMedicine.Click += btnSearchMedicine_Click;
            // 
            // lblCatalogInfo
            // 
            lblCatalogInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCatalogInfo.AutoEllipsis = true;
            lblCatalogInfo.Location = new Point(366, 11);
            lblCatalogInfo.Name = "lblCatalogInfo";
            lblCatalogInfo.Size = new Size(635, 32);
            lblCatalogInfo.TabIndex = 3;
            lblCatalogInfo.Text = "Selecciona un medicamento para ver sus lotes.";
            lblCatalogInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpMedicineDetail
            // 
            grpMedicineDetail.Controls.Add(dgvBatches);
            grpMedicineDetail.Controls.Add(btnRemoveMedicine);
            grpMedicineDetail.Dock = DockStyle.Bottom;
            grpMedicineDetail.Location = new Point(3, 699);
            grpMedicineDetail.Margin = new Padding(3, 4, 3, 4);
            grpMedicineDetail.Name = "grpMedicineDetail";
            grpMedicineDetail.Padding = new Padding(3, 4, 3, 4);
            grpMedicineDetail.Size = new Size(1014, 227);
            grpMedicineDetail.TabIndex = 2;
            grpMedicineDetail.TabStop = false;
            grpMedicineDetail.Text = "Lotes del medicamento";
            // 
            // dgvBatches
            // 
            dgvBatches.AllowUserToAddRows = false;
            dgvBatches.AllowUserToDeleteRows = false;
            dgvBatches.AllowUserToResizeRows = false;
            dgvBatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBatches.Columns.AddRange(new DataGridViewColumn[] { colBatchNumber, colBatchExpiration, colBatchQuantity, colBatchStatus });
            dgvBatches.Location = new Point(14, 29);
            dgvBatches.Margin = new Padding(3, 4, 3, 4);
            dgvBatches.MultiSelect = false;
            dgvBatches.Name = "dgvBatches";
            dgvBatches.ReadOnly = true;
            dgvBatches.RowHeadersVisible = false;
            dgvBatches.RowHeadersWidth = 51;
            dgvBatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatches.Size = new Size(801, 181);
            dgvBatches.TabIndex = 0;
            // 
            // colBatchNumber
            // 
            colBatchNumber.HeaderText = "Lote";
            colBatchNumber.MinimumWidth = 6;
            colBatchNumber.Name = "colBatchNumber";
            colBatchNumber.ReadOnly = true;
            // 
            // colBatchExpiration
            // 
            colBatchExpiration.HeaderText = "Caducidad";
            colBatchExpiration.MinimumWidth = 6;
            colBatchExpiration.Name = "colBatchExpiration";
            colBatchExpiration.ReadOnly = true;
            // 
            // colBatchQuantity
            // 
            colBatchQuantity.HeaderText = "Cantidad";
            colBatchQuantity.MinimumWidth = 6;
            colBatchQuantity.Name = "colBatchQuantity";
            colBatchQuantity.ReadOnly = true;
            //
            // colBatchStatus
            //
            colBatchStatus.HeaderText = "Estado";
            colBatchStatus.MinimumWidth = 6;
            colBatchStatus.Name = "colBatchStatus";
            colBatchStatus.ReadOnly = true;
            // 
            // btnRemoveMedicine
            // 
            btnRemoveMedicine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveMedicine.Location = new Point(828, 29);
            btnRemoveMedicine.Margin = new Padding(3, 4, 3, 4);
            btnRemoveMedicine.Name = "btnRemoveMedicine";
            btnRemoveMedicine.Size = new Size(171, 43);
            btnRemoveMedicine.TabIndex = 1;
            btnRemoveMedicine.Text = "Dar de baja";
            btnRemoveMedicine.UseVisualStyleBackColor = true;
            btnRemoveMedicine.Click += btnRemoveMedicine_Click;
            // 
            // grpNewMedicine
            // 
            grpNewMedicine.Controls.Add(lblMedicineName);
            grpNewMedicine.Controls.Add(txtMedicineName);
            grpNewMedicine.Controls.Add(lblStorageType);
            grpNewMedicine.Controls.Add(cmbStorageType);
            grpNewMedicine.Controls.Add(lblWeight);
            grpNewMedicine.Controls.Add(nudWeightKg);
            grpNewMedicine.Controls.Add(lblPrice);
            grpNewMedicine.Controls.Add(nudPrice);
            grpNewMedicine.Controls.Add(lblBatchQuantity);
            grpNewMedicine.Controls.Add(nudBatchQuantity);
            grpNewMedicine.Controls.Add(lblExpiration);
            grpNewMedicine.Controls.Add(dtpExpiration);
            grpNewMedicine.Controls.Add(btnAddMedicine);
            grpNewMedicine.Dock = DockStyle.Right;
            grpNewMedicine.Location = new Point(1017, 151);
            grpNewMedicine.Margin = new Padding(3, 4, 3, 4);
            grpNewMedicine.Name = "grpNewMedicine";
            grpNewMedicine.Padding = new Padding(3, 4, 3, 4);
            grpNewMedicine.Size = new Size(343, 775);
            grpNewMedicine.TabIndex = 3;
            grpNewMedicine.TabStop = false;
            grpNewMedicine.Text = "Alta de medicamento";
            // 
            // lblMedicineName
            // 
            lblMedicineName.AutoSize = true;
            lblMedicineName.Location = new Point(14, 35);
            lblMedicineName.Name = "lblMedicineName";
            lblMedicineName.Size = new Size(129, 20);
            lblMedicineName.TabIndex = 0;
            lblMedicineName.Text = "Nombre genérico:";
            // 
            // txtMedicineName
            // 
            txtMedicineName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMedicineName.Location = new Point(14, 61);
            txtMedicineName.Margin = new Padding(3, 4, 3, 4);
            txtMedicineName.Name = "txtMedicineName";
            txtMedicineName.Size = new Size(315, 27);
            txtMedicineName.TabIndex = 1;
            // 
            // lblStorageType
            // 
            lblStorageType.AutoSize = true;
            lblStorageType.Location = new Point(14, 104);
            lblStorageType.Name = "lblStorageType";
            lblStorageType.Size = new Size(125, 20);
            lblStorageType.TabIndex = 2;
            lblStorageType.Text = "Almacenamiento:";
            // 
            // cmbStorageType
            // 
            cmbStorageType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbStorageType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStorageType.FormattingEnabled = true;
            cmbStorageType.Location = new Point(14, 131);
            cmbStorageType.Margin = new Padding(3, 4, 3, 4);
            cmbStorageType.Name = "cmbStorageType";
            cmbStorageType.Size = new Size(315, 28);
            cmbStorageType.TabIndex = 3;
            cmbStorageType.Format += cmbStorageType_Format;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(14, 173);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(72, 20);
            lblWeight.TabIndex = 4;
            lblWeight.Text = "Peso (kg):";
            // 
            // nudWeightKg
            // 
            nudWeightKg.DecimalPlaces = 2;
            nudWeightKg.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudWeightKg.Location = new Point(14, 200);
            nudWeightKg.Margin = new Padding(3, 4, 3, 4);
            nudWeightKg.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudWeightKg.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudWeightKg.Name = "nudWeightKg";
            nudWeightKg.Size = new Size(149, 27);
            nudWeightKg.TabIndex = 5;
            nudWeightKg.Value = new decimal(new int[] { 25, 0, 0, 131072 });
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(171, 173);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(75, 20);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Precio ($):";
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Location = new Point(171, 200);
            nudPrice.Margin = new Padding(3, 4, 3, 4);
            nudPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrice.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(158, 27);
            nudPrice.TabIndex = 7;
            nudPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblBatchQuantity
            // 
            lblBatchQuantity.AutoSize = true;
            lblBatchQuantity.Location = new Point(14, 243);
            lblBatchQuantity.Name = "lblBatchQuantity";
            lblBatchQuantity.Size = new Size(127, 20);
            lblBatchQuantity.TabIndex = 8;
            lblBatchQuantity.Text = "Cantidad del lote:";
            // 
            // nudBatchQuantity
            // 
            nudBatchQuantity.Location = new Point(14, 269);
            nudBatchQuantity.Margin = new Padding(3, 4, 3, 4);
            nudBatchQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudBatchQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBatchQuantity.Name = "nudBatchQuantity";
            nudBatchQuantity.Size = new Size(149, 27);
            nudBatchQuantity.TabIndex = 9;
            nudBatchQuantity.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblExpiration
            // 
            lblExpiration.AutoSize = true;
            lblExpiration.Location = new Point(171, 243);
            lblExpiration.Name = "lblExpiration";
            lblExpiration.Size = new Size(138, 20);
            lblExpiration.TabIndex = 10;
            lblExpiration.Text = "Caducidad del lote:";
            // 
            // dtpExpiration
            // 
            dtpExpiration.Format = DateTimePickerFormat.Short;
            dtpExpiration.Location = new Point(171, 269);
            dtpExpiration.Margin = new Padding(3, 4, 3, 4);
            dtpExpiration.Name = "dtpExpiration";
            dtpExpiration.Size = new Size(157, 27);
            dtpExpiration.TabIndex = 11;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddMedicine.Location = new Point(14, 320);
            btnAddMedicine.Margin = new Padding(3, 4, 3, 4);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(315, 43);
            btnAddMedicine.TabIndex = 12;
            btnAddMedicine.Text = "Dar de alta";
            btnAddMedicine.UseVisualStyleBackColor = true;
            btnAddMedicine.Click += btnAddMedicine_Click;
            // 
            // grpTrackingSearch
            // 
            grpTrackingSearch.Controls.Add(lblTrackingNumber);
            grpTrackingSearch.Controls.Add(txtTrackingNumber);
            grpTrackingSearch.Controls.Add(btnSearchTracking);
            grpTrackingSearch.Controls.Add(lblTrackingResult);
            grpTrackingSearch.Dock = DockStyle.Top;
            grpTrackingSearch.Location = new Point(3, 4);
            grpTrackingSearch.Margin = new Padding(3, 4, 3, 4);
            grpTrackingSearch.Name = "grpTrackingSearch";
            grpTrackingSearch.Padding = new Padding(3, 4, 3, 4);
            grpTrackingSearch.Size = new Size(1357, 147);
            grpTrackingSearch.TabIndex = 0;
            grpTrackingSearch.TabStop = false;
            grpTrackingSearch.Text = "Buscar envío por número de guía (tabla hash)";
            // 
            // lblTrackingNumber
            // 
            lblTrackingNumber.AutoSize = true;
            lblTrackingNumber.Location = new Point(14, 40);
            lblTrackingNumber.Name = "lblTrackingNumber";
            lblTrackingNumber.Size = new Size(120, 20);
            lblTrackingNumber.TabIndex = 0;
            lblTrackingNumber.Text = "Número de guía:";
            // 
            // txtTrackingNumber
            // 
            txtTrackingNumber.Location = new Point(137, 35);
            txtTrackingNumber.Margin = new Padding(3, 4, 3, 4);
            txtTrackingNumber.Name = "txtTrackingNumber";
            txtTrackingNumber.PlaceholderText = "PL-000001";
            txtTrackingNumber.Size = new Size(182, 27);
            txtTrackingNumber.TabIndex = 1;
            // 
            // btnSearchTracking
            // 
            btnSearchTracking.Location = new Point(331, 33);
            btnSearchTracking.Margin = new Padding(3, 4, 3, 4);
            btnSearchTracking.Name = "btnSearchTracking";
            btnSearchTracking.Size = new Size(149, 36);
            btnSearchTracking.TabIndex = 2;
            btnSearchTracking.Text = "Buscar envío";
            btnSearchTracking.UseVisualStyleBackColor = true;
            btnSearchTracking.Click += btnSearchTracking_Click;
            // 
            // lblTrackingResult
            // 
            lblTrackingResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTrackingResult.AutoEllipsis = true;
            lblTrackingResult.Location = new Point(14, 80);
            lblTrackingResult.Name = "lblTrackingResult";
            lblTrackingResult.Size = new Size(1330, 53);
            lblTrackingResult.TabIndex = 3;
            lblTrackingResult.Text = "Escribe una guía (por ejemplo, PL-000001) y presiona \"Buscar envío\".";
            // 
            // tabRoutes
            // 
            tabRoutes.Controls.Add(pnlNetworkMap);
            tabRoutes.Controls.Add(tabRouteDetails);
            tabRoutes.Controls.Add(pnlRouteControls);
            tabRoutes.Location = new Point(4, 29);
            tabRoutes.Margin = new Padding(3, 4, 3, 4);
            tabRoutes.Name = "tabRoutes";
            tabRoutes.Padding = new Padding(3, 4, 3, 4);
            tabRoutes.Size = new Size(1363, 930);
            tabRoutes.TabIndex = 2;
            tabRoutes.Text = "Rutas";
            tabRoutes.UseVisualStyleBackColor = true;
            // 
            // pnlNetworkMap
            // 
            pnlNetworkMap.BackColor = Color.White;
            pnlNetworkMap.BorderStyle = BorderStyle.FixedSingle;
            pnlNetworkMap.Dock = DockStyle.Fill;
            pnlNetworkMap.Location = new Point(3, 105);
            pnlNetworkMap.Margin = new Padding(3, 4, 3, 4);
            pnlNetworkMap.Name = "pnlNetworkMap";
            pnlNetworkMap.Size = new Size(831, 821);
            pnlNetworkMap.TabIndex = 1;
            pnlNetworkMap.NodeClicked += pnlNetworkMap_NodeClicked;
            pnlNetworkMap.RoadClicked += pnlNetworkMap_RoadClicked;
            // 
            // tabRouteDetails
            // 
            tabRouteDetails.Controls.Add(tabRouteSheet);
            tabRouteDetails.Controls.Add(tabDijkstraTrace);
            tabRouteDetails.Controls.Add(tabRoadClosures);
            tabRouteDetails.Dock = DockStyle.Right;
            tabRouteDetails.Location = new Point(834, 105);
            tabRouteDetails.Margin = new Padding(3, 4, 3, 4);
            tabRouteDetails.Name = "tabRouteDetails";
            tabRouteDetails.SelectedIndex = 0;
            tabRouteDetails.Size = new Size(526, 821);
            tabRouteDetails.TabIndex = 2;
            // 
            // tabRouteSheet
            // 
            tabRouteSheet.Controls.Add(dgvRouteSheet);
            tabRouteSheet.Location = new Point(4, 29);
            tabRouteSheet.Margin = new Padding(3, 4, 3, 4);
            tabRouteSheet.Name = "tabRouteSheet";
            tabRouteSheet.Padding = new Padding(3, 4, 3, 4);
            tabRouteSheet.Size = new Size(518, 788);
            tabRouteSheet.TabIndex = 0;
            tabRouteSheet.Text = "Hoja de ruta";
            tabRouteSheet.UseVisualStyleBackColor = true;
            // 
            // dgvRouteSheet
            // 
            dgvRouteSheet.AllowUserToAddRows = false;
            dgvRouteSheet.AllowUserToDeleteRows = false;
            dgvRouteSheet.AllowUserToResizeRows = false;
            dgvRouteSheet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRouteSheet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRouteSheet.Columns.AddRange(new DataGridViewColumn[] { colLegNumber, colLegFrom, colLegTo, colLegNodeType, colLegKm, colLegCumulativeKm, colLegCumulativeMinutes });
            dgvRouteSheet.Dock = DockStyle.Fill;
            dgvRouteSheet.Location = new Point(3, 4);
            dgvRouteSheet.Margin = new Padding(3, 4, 3, 4);
            dgvRouteSheet.MultiSelect = false;
            dgvRouteSheet.Name = "dgvRouteSheet";
            dgvRouteSheet.ReadOnly = true;
            dgvRouteSheet.RowHeadersVisible = false;
            dgvRouteSheet.RowHeadersWidth = 51;
            dgvRouteSheet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRouteSheet.Size = new Size(512, 780);
            dgvRouteSheet.TabIndex = 0;
            // 
            // colLegNumber
            // 
            colLegNumber.FillWeight = 30F;
            colLegNumber.HeaderText = "N.º";
            colLegNumber.MinimumWidth = 6;
            colLegNumber.Name = "colLegNumber";
            colLegNumber.ReadOnly = true;
            // 
            // colLegFrom
            // 
            colLegFrom.FillWeight = 70F;
            colLegFrom.HeaderText = "Desde";
            colLegFrom.MinimumWidth = 6;
            colLegFrom.Name = "colLegFrom";
            colLegFrom.ReadOnly = true;
            // 
            // colLegTo
            // 
            colLegTo.FillWeight = 70F;
            colLegTo.HeaderText = "Hasta";
            colLegTo.MinimumWidth = 6;
            colLegTo.Name = "colLegTo";
            colLegTo.ReadOnly = true;
            // 
            // colLegNodeType
            // 
            colLegNodeType.HeaderText = "Tipo de destino";
            colLegNodeType.MinimumWidth = 6;
            colLegNodeType.Name = "colLegNodeType";
            colLegNodeType.ReadOnly = true;
            // 
            // colLegKm
            // 
            colLegKm.FillWeight = 55F;
            colLegKm.HeaderText = "Km tramo";
            colLegKm.MinimumWidth = 6;
            colLegKm.Name = "colLegKm";
            colLegKm.ReadOnly = true;
            // 
            // colLegCumulativeKm
            // 
            colLegCumulativeKm.FillWeight = 60F;
            colLegCumulativeKm.HeaderText = "Km acum.";
            colLegCumulativeKm.MinimumWidth = 6;
            colLegCumulativeKm.Name = "colLegCumulativeKm";
            colLegCumulativeKm.ReadOnly = true;
            // 
            // colLegCumulativeMinutes
            // 
            colLegCumulativeMinutes.FillWeight = 60F;
            colLegCumulativeMinutes.HeaderText = "Min. acum.*";
            colLegCumulativeMinutes.MinimumWidth = 6;
            colLegCumulativeMinutes.Name = "colLegCumulativeMinutes";
            colLegCumulativeMinutes.ReadOnly = true;
            // 
            // tabDijkstraTrace
            // 
            tabDijkstraTrace.Controls.Add(dgvDijkstraTrace);
            tabDijkstraTrace.Location = new Point(4, 29);
            tabDijkstraTrace.Margin = new Padding(3, 4, 3, 4);
            tabDijkstraTrace.Name = "tabDijkstraTrace";
            tabDijkstraTrace.Padding = new Padding(3, 4, 3, 4);
            tabDijkstraTrace.Size = new Size(518, 783);
            tabDijkstraTrace.TabIndex = 1;
            tabDijkstraTrace.Text = "Traza de Dijkstra";
            tabDijkstraTrace.UseVisualStyleBackColor = true;
            // 
            // dgvDijkstraTrace
            // 
            dgvDijkstraTrace.AllowUserToAddRows = false;
            dgvDijkstraTrace.AllowUserToDeleteRows = false;
            dgvDijkstraTrace.AllowUserToResizeRows = false;
            dgvDijkstraTrace.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDijkstraTrace.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDijkstraTrace.Columns.AddRange(new DataGridViewColumn[] { colTraceStep, colTraceAction, colTraceNode, colTraceNodeDistance, colTraceNeighbor, colTraceWeight, colTracePrevious, colTraceCandidate, colTraceHeapSize });
            dgvDijkstraTrace.Dock = DockStyle.Fill;
            dgvDijkstraTrace.Location = new Point(3, 4);
            dgvDijkstraTrace.Margin = new Padding(3, 4, 3, 4);
            dgvDijkstraTrace.MultiSelect = false;
            dgvDijkstraTrace.Name = "dgvDijkstraTrace";
            dgvDijkstraTrace.ReadOnly = true;
            dgvDijkstraTrace.RowHeadersVisible = false;
            dgvDijkstraTrace.RowHeadersWidth = 51;
            dgvDijkstraTrace.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDijkstraTrace.Size = new Size(512, 775);
            dgvDijkstraTrace.TabIndex = 0;
            // 
            // colTraceStep
            // 
            colTraceStep.FillWeight = 28F;
            colTraceStep.HeaderText = "#";
            colTraceStep.MinimumWidth = 6;
            colTraceStep.Name = "colTraceStep";
            colTraceStep.ReadOnly = true;
            // 
            // colTraceAction
            // 
            colTraceAction.FillWeight = 85F;
            colTraceAction.HeaderText = "Acción";
            colTraceAction.MinimumWidth = 6;
            colTraceAction.Name = "colTraceAction";
            colTraceAction.ReadOnly = true;
            // 
            // colTraceNode
            // 
            colTraceNode.FillWeight = 58F;
            colTraceNode.HeaderText = "Nodo";
            colTraceNode.MinimumWidth = 6;
            colTraceNode.Name = "colTraceNode";
            colTraceNode.ReadOnly = true;
            // 
            // colTraceNodeDistance
            // 
            colTraceNodeDistance.FillWeight = 40F;
            colTraceNodeDistance.HeaderText = "Dist.";
            colTraceNodeDistance.MinimumWidth = 6;
            colTraceNodeDistance.Name = "colTraceNodeDistance";
            colTraceNodeDistance.ReadOnly = true;
            // 
            // colTraceNeighbor
            // 
            colTraceNeighbor.FillWeight = 58F;
            colTraceNeighbor.HeaderText = "Vecino";
            colTraceNeighbor.MinimumWidth = 6;
            colTraceNeighbor.Name = "colTraceNeighbor";
            colTraceNeighbor.ReadOnly = true;
            // 
            // colTraceWeight
            // 
            colTraceWeight.FillWeight = 38F;
            colTraceWeight.HeaderText = "Peso";
            colTraceWeight.MinimumWidth = 6;
            colTraceWeight.Name = "colTraceWeight";
            colTraceWeight.ReadOnly = true;
            // 
            // colTracePrevious
            // 
            colTracePrevious.FillWeight = 40F;
            colTracePrevious.HeaderText = "Antes";
            colTracePrevious.MinimumWidth = 6;
            colTracePrevious.Name = "colTracePrevious";
            colTracePrevious.ReadOnly = true;
            // 
            // colTraceCandidate
            // 
            colTraceCandidate.FillWeight = 42F;
            colTraceCandidate.HeaderText = "Nueva";
            colTraceCandidate.MinimumWidth = 6;
            colTraceCandidate.Name = "colTraceCandidate";
            colTraceCandidate.ReadOnly = true;
            // 
            // colTraceHeapSize
            // 
            colTraceHeapSize.FillWeight = 38F;
            colTraceHeapSize.HeaderText = "Heap";
            colTraceHeapSize.MinimumWidth = 6;
            colTraceHeapSize.Name = "colTraceHeapSize";
            colTraceHeapSize.ReadOnly = true;
            // 
            // tabRoadClosures
            // 
            tabRoadClosures.Controls.Add(dgvClosedRoads);
            tabRoadClosures.Controls.Add(pnlRoadClosureActions);
            tabRoadClosures.Location = new Point(4, 29);
            tabRoadClosures.Margin = new Padding(3, 4, 3, 4);
            tabRoadClosures.Name = "tabRoadClosures";
            tabRoadClosures.Padding = new Padding(3, 4, 3, 4);
            tabRoadClosures.Size = new Size(518, 783);
            tabRoadClosures.TabIndex = 2;
            tabRoadClosures.Text = "Tramos cerrados";
            tabRoadClosures.UseVisualStyleBackColor = true;
            // 
            // dgvClosedRoads
            // 
            dgvClosedRoads.AllowUserToAddRows = false;
            dgvClosedRoads.AllowUserToDeleteRows = false;
            dgvClosedRoads.AllowUserToResizeRows = false;
            dgvClosedRoads.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClosedRoads.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClosedRoads.Columns.AddRange(new DataGridViewColumn[] { colClosedFrom, colClosedTo, colClosedKm });
            dgvClosedRoads.Dock = DockStyle.Fill;
            dgvClosedRoads.Location = new Point(3, 4);
            dgvClosedRoads.Margin = new Padding(3, 4, 3, 4);
            dgvClosedRoads.MultiSelect = false;
            dgvClosedRoads.Name = "dgvClosedRoads";
            dgvClosedRoads.ReadOnly = true;
            dgvClosedRoads.RowHeadersVisible = false;
            dgvClosedRoads.RowHeadersWidth = 51;
            dgvClosedRoads.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClosedRoads.Size = new Size(512, 716);
            dgvClosedRoads.TabIndex = 0;
            // 
            // colClosedFrom
            // 
            colClosedFrom.HeaderText = "Desde";
            colClosedFrom.MinimumWidth = 6;
            colClosedFrom.Name = "colClosedFrom";
            colClosedFrom.ReadOnly = true;
            // 
            // colClosedTo
            // 
            colClosedTo.HeaderText = "Hasta";
            colClosedTo.MinimumWidth = 6;
            colClosedTo.Name = "colClosedTo";
            colClosedTo.ReadOnly = true;
            // 
            // colClosedKm
            // 
            colClosedKm.HeaderText = "Km";
            colClosedKm.MinimumWidth = 6;
            colClosedKm.Name = "colClosedKm";
            colClosedKm.ReadOnly = true;
            // 
            // pnlRoadClosureActions
            // 
            pnlRoadClosureActions.Controls.Add(btnReopenRoad);
            pnlRoadClosureActions.Controls.Add(btnReopenAllRoads);
            pnlRoadClosureActions.Dock = DockStyle.Bottom;
            pnlRoadClosureActions.Location = new Point(3, 720);
            pnlRoadClosureActions.Margin = new Padding(3, 4, 3, 4);
            pnlRoadClosureActions.Name = "pnlRoadClosureActions";
            pnlRoadClosureActions.Size = new Size(512, 59);
            pnlRoadClosureActions.TabIndex = 1;
            // 
            // btnReopenRoad
            // 
            btnReopenRoad.Location = new Point(7, 11);
            btnReopenRoad.Margin = new Padding(3, 4, 3, 4);
            btnReopenRoad.Name = "btnReopenRoad";
            btnReopenRoad.Size = new Size(183, 37);
            btnReopenRoad.TabIndex = 0;
            btnReopenRoad.Text = "Reabrir seleccionado";
            btnReopenRoad.UseVisualStyleBackColor = true;
            btnReopenRoad.Click += btnReopenRoad_Click;
            // 
            // btnReopenAllRoads
            // 
            btnReopenAllRoads.Location = new Point(199, 11);
            btnReopenAllRoads.Margin = new Padding(3, 4, 3, 4);
            btnReopenAllRoads.Name = "btnReopenAllRoads";
            btnReopenAllRoads.Size = new Size(183, 37);
            btnReopenAllRoads.TabIndex = 1;
            btnReopenAllRoads.Text = "Reabrir todos";
            btnReopenAllRoads.UseVisualStyleBackColor = true;
            btnReopenAllRoads.Click += btnReopenAllRoads_Click;
            // 
            // pnlRouteControls
            // 
            pnlRouteControls.Controls.Add(lblOrigin);
            pnlRouteControls.Controls.Add(cmbOrigin);
            pnlRouteControls.Controls.Add(lblDestination);
            pnlRouteControls.Controls.Add(cmbDestination);
            pnlRouteControls.Controls.Add(btnCalculateRoute);
            pnlRouteControls.Controls.Add(btnAnimateTrace);
            pnlRouteControls.Controls.Add(btnCancelAnimation);
            pnlRouteControls.Controls.Add(lblAnimationSpeed);
            pnlRouteControls.Controls.Add(trkAnimationSpeed);
            pnlRouteControls.Controls.Add(btnCloseRoad);
            pnlRouteControls.Controls.Add(lblSelectedRoad);
            pnlRouteControls.Controls.Add(lblRouteSummary);
            pnlRouteControls.Dock = DockStyle.Top;
            pnlRouteControls.Location = new Point(3, 4);
            pnlRouteControls.Margin = new Padding(3, 4, 3, 4);
            pnlRouteControls.Name = "pnlRouteControls";
            pnlRouteControls.Size = new Size(1357, 101);
            pnlRouteControls.TabIndex = 0;
            // 
            // lblOrigin
            // 
            lblOrigin.AutoSize = true;
            lblOrigin.Location = new Point(7, 17);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(57, 20);
            lblOrigin.TabIndex = 0;
            lblOrigin.Text = "Origen:";
            // 
            // cmbOrigin
            // 
            cmbOrigin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigin.FormattingEnabled = true;
            cmbOrigin.Location = new Point(66, 12);
            cmbOrigin.Margin = new Padding(3, 4, 3, 4);
            cmbOrigin.Name = "cmbOrigin";
            cmbOrigin.Size = new Size(251, 28);
            cmbOrigin.TabIndex = 1;
            cmbOrigin.Format += cmbRouteNode_Format;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(329, 17);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(63, 20);
            lblDestination.TabIndex = 2;
            lblDestination.Text = "Destino:";
            // 
            // cmbDestination
            // 
            cmbDestination.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestination.FormattingEnabled = true;
            cmbDestination.Location = new Point(393, 12);
            cmbDestination.Margin = new Padding(3, 4, 3, 4);
            cmbDestination.Name = "cmbDestination";
            cmbDestination.Size = new Size(251, 28);
            cmbDestination.TabIndex = 3;
            cmbDestination.Format += cmbRouteNode_Format;
            // 
            // btnCalculateRoute
            // 
            btnCalculateRoute.Location = new Point(656, 9);
            btnCalculateRoute.Margin = new Padding(3, 4, 3, 4);
            btnCalculateRoute.Name = "btnCalculateRoute";
            btnCalculateRoute.Size = new Size(137, 37);
            btnCalculateRoute.TabIndex = 4;
            btnCalculateRoute.Text = "Calcular ruta";
            btnCalculateRoute.UseVisualStyleBackColor = true;
            btnCalculateRoute.Click += btnCalculateRoute_Click;
            // 
            // btnAnimateTrace
            // 
            btnAnimateTrace.Enabled = false;
            btnAnimateTrace.Location = new Point(802, 9);
            btnAnimateTrace.Margin = new Padding(3, 4, 3, 4);
            btnAnimateTrace.Name = "btnAnimateTrace";
            btnAnimateTrace.Size = new Size(137, 37);
            btnAnimateTrace.TabIndex = 5;
            btnAnimateTrace.Text = "Animar traza";
            btnAnimateTrace.UseVisualStyleBackColor = true;
            btnAnimateTrace.Click += btnAnimateTrace_Click;
            // 
            // btnCancelAnimation
            // 
            btnCancelAnimation.Enabled = false;
            btnCancelAnimation.Location = new Point(946, 9);
            btnCancelAnimation.Margin = new Padding(3, 4, 3, 4);
            btnCancelAnimation.Name = "btnCancelAnimation";
            btnCancelAnimation.Size = new Size(103, 37);
            btnCancelAnimation.TabIndex = 6;
            btnCancelAnimation.Text = "Cancelar";
            btnCancelAnimation.UseVisualStyleBackColor = true;
            btnCancelAnimation.Click += btnCancelAnimation_Click;
            // 
            // lblAnimationSpeed
            // 
            lblAnimationSpeed.AutoSize = true;
            lblAnimationSpeed.Location = new Point(1061, 17);
            lblAnimationSpeed.Name = "lblAnimationSpeed";
            lblAnimationSpeed.Size = new Size(78, 20);
            lblAnimationSpeed.TabIndex = 7;
            lblAnimationSpeed.Text = "Velocidad:";
            // 
            // trkAnimationSpeed
            // 
            trkAnimationSpeed.AutoSize = false;
            trkAnimationSpeed.LargeChange = 2;
            trkAnimationSpeed.Location = new Point(1134, 9);
            trkAnimationSpeed.Margin = new Padding(3, 4, 3, 4);
            trkAnimationSpeed.Minimum = 1;
            trkAnimationSpeed.Name = "trkAnimationSpeed";
            trkAnimationSpeed.Size = new Size(171, 40);
            trkAnimationSpeed.TabIndex = 8;
            trkAnimationSpeed.Value = 6;
            // 
            // btnCloseRoad
            // 
            btnCloseRoad.Enabled = false;
            btnCloseRoad.Location = new Point(7, 56);
            btnCloseRoad.Margin = new Padding(3, 4, 3, 4);
            btnCloseRoad.Name = "btnCloseRoad";
            btnCloseRoad.Size = new Size(194, 37);
            btnCloseRoad.TabIndex = 9;
            btnCloseRoad.Text = "Cerrar tramo seleccionado";
            btnCloseRoad.UseVisualStyleBackColor = true;
            btnCloseRoad.Click += btnCloseRoad_Click;
            // 
            // lblSelectedRoad
            // 
            lblSelectedRoad.AutoEllipsis = true;
            lblSelectedRoad.Location = new Point(208, 56);
            lblSelectedRoad.Name = "lblSelectedRoad";
            lblSelectedRoad.Size = new Size(437, 37);
            lblSelectedRoad.TabIndex = 10;
            lblSelectedRoad.Text = "Clic en un tramo del mapa para seleccionarlo. Clic izq./der. en un nodo: origen/destino.";
            lblSelectedRoad.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRouteSummary
            // 
            lblRouteSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRouteSummary.AutoEllipsis = true;
            lblRouteSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteSummary.Location = new Point(656, 56);
            lblRouteSummary.Name = "lblRouteSummary";
            lblRouteSummary.Size = new Size(695, 37);
            lblRouteSummary.TabIndex = 11;
            lblRouteSummary.Text = "Elige origen y destino y presiona \"Calcular ruta\".";
            lblRouteSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSortingBenchmarks
            // 
            tabSortingBenchmarks.Controls.Add(splCharts);
            tabSortingBenchmarks.Controls.Add(tabSortingDetails);
            tabSortingBenchmarks.Controls.Add(pnlSortingControls);
            tabSortingBenchmarks.Location = new Point(4, 29);
            tabSortingBenchmarks.Margin = new Padding(3, 4, 3, 4);
            tabSortingBenchmarks.Name = "tabSortingBenchmarks";
            tabSortingBenchmarks.Padding = new Padding(3, 4, 3, 4);
            tabSortingBenchmarks.Size = new Size(1363, 930);
            tabSortingBenchmarks.TabIndex = 3;
            tabSortingBenchmarks.Text = "Ordenamiento y Benchmarks";
            tabSortingBenchmarks.UseVisualStyleBackColor = true;
            // 
            // splCharts
            // 
            splCharts.Dock = DockStyle.Fill;
            splCharts.Location = new Point(712, 105);
            splCharts.Margin = new Padding(3, 4, 3, 4);
            splCharts.Name = "splCharts";
            splCharts.Orientation = Orientation.Horizontal;
            // 
            // splCharts.Panel1
            // 
            splCharts.Panel1.Controls.Add(pnlTimeChart);
            // 
            // splCharts.Panel2
            // 
            splCharts.Panel2.Controls.Add(pnlOperationsChart);
            splCharts.Size = new Size(648, 821);
            splCharts.SplitterDistance = 407;
            splCharts.SplitterWidth = 5;
            splCharts.TabIndex = 2;
            // 
            // pnlTimeChart
            // 
            pnlTimeChart.BackColor = Color.White;
            pnlTimeChart.BorderStyle = BorderStyle.FixedSingle;
            pnlTimeChart.Dock = DockStyle.Fill;
            pnlTimeChart.Location = new Point(0, 0);
            pnlTimeChart.Margin = new Padding(3, 4, 3, 4);
            pnlTimeChart.Name = "pnlTimeChart";
            pnlTimeChart.Size = new Size(648, 407);
            pnlTimeChart.TabIndex = 0;
            // 
            // pnlOperationsChart
            // 
            pnlOperationsChart.BackColor = Color.White;
            pnlOperationsChart.BorderStyle = BorderStyle.FixedSingle;
            pnlOperationsChart.Dock = DockStyle.Fill;
            pnlOperationsChart.Location = new Point(0, 0);
            pnlOperationsChart.Margin = new Padding(3, 4, 3, 4);
            pnlOperationsChart.Name = "pnlOperationsChart";
            pnlOperationsChart.Size = new Size(648, 409);
            pnlOperationsChart.TabIndex = 0;
            // 
            // tabSortingDetails
            // 
            tabSortingDetails.Controls.Add(tabSortedPackages);
            tabSortingDetails.Controls.Add(tabBenchmarkResults);
            tabSortingDetails.Dock = DockStyle.Left;
            tabSortingDetails.Location = new Point(3, 105);
            tabSortingDetails.Margin = new Padding(3, 4, 3, 4);
            tabSortingDetails.Name = "tabSortingDetails";
            tabSortingDetails.SelectedIndex = 0;
            tabSortingDetails.Size = new Size(709, 821);
            tabSortingDetails.TabIndex = 1;
            // 
            // tabSortedPackages
            // 
            tabSortedPackages.Controls.Add(dgvSortedPackages);
            tabSortedPackages.Location = new Point(4, 29);
            tabSortedPackages.Margin = new Padding(3, 4, 3, 4);
            tabSortedPackages.Name = "tabSortedPackages";
            tabSortedPackages.Padding = new Padding(3, 4, 3, 4);
            tabSortedPackages.Size = new Size(701, 788);
            tabSortedPackages.TabIndex = 0;
            tabSortedPackages.Text = "Paquetes ordenados";
            tabSortedPackages.UseVisualStyleBackColor = true;
            // 
            // dgvSortedPackages
            // 
            dgvSortedPackages.AllowUserToAddRows = false;
            dgvSortedPackages.AllowUserToDeleteRows = false;
            dgvSortedPackages.AllowUserToResizeRows = false;
            dgvSortedPackages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSortedPackages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSortedPackages.Columns.AddRange(new DataGridViewColumn[] { colSortedPosition, colSortedTracking, colSortedUrgency, colSortedWeight, colSortedPostalCode, colSortedDestination });
            dgvSortedPackages.Dock = DockStyle.Fill;
            dgvSortedPackages.Location = new Point(3, 4);
            dgvSortedPackages.Margin = new Padding(3, 4, 3, 4);
            dgvSortedPackages.MultiSelect = false;
            dgvSortedPackages.Name = "dgvSortedPackages";
            dgvSortedPackages.ReadOnly = true;
            dgvSortedPackages.RowHeadersVisible = false;
            dgvSortedPackages.RowHeadersWidth = 51;
            dgvSortedPackages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSortedPackages.Size = new Size(695, 780);
            dgvSortedPackages.TabIndex = 0;
            // 
            // colSortedPosition
            // 
            colSortedPosition.FillWeight = 30F;
            colSortedPosition.HeaderText = "#";
            colSortedPosition.MinimumWidth = 6;
            colSortedPosition.Name = "colSortedPosition";
            colSortedPosition.ReadOnly = true;
            // 
            // colSortedTracking
            // 
            colSortedTracking.FillWeight = 85F;
            colSortedTracking.HeaderText = "Guía";
            colSortedTracking.MinimumWidth = 6;
            colSortedTracking.Name = "colSortedTracking";
            colSortedTracking.ReadOnly = true;
            // 
            // colSortedUrgency
            // 
            colSortedUrgency.FillWeight = 80F;
            colSortedUrgency.HeaderText = "Urgencia";
            colSortedUrgency.MinimumWidth = 6;
            colSortedUrgency.Name = "colSortedUrgency";
            colSortedUrgency.ReadOnly = true;
            // 
            // colSortedWeight
            // 
            colSortedWeight.FillWeight = 60F;
            colSortedWeight.HeaderText = "Peso (kg)";
            colSortedWeight.MinimumWidth = 6;
            colSortedWeight.Name = "colSortedWeight";
            colSortedWeight.ReadOnly = true;
            // 
            // colSortedPostalCode
            // 
            colSortedPostalCode.FillWeight = 55F;
            colSortedPostalCode.HeaderText = "C.P.";
            colSortedPostalCode.MinimumWidth = 6;
            colSortedPostalCode.Name = "colSortedPostalCode";
            colSortedPostalCode.ReadOnly = true;
            // 
            // colSortedDestination
            // 
            colSortedDestination.FillWeight = 65F;
            colSortedDestination.HeaderText = "Destino";
            colSortedDestination.MinimumWidth = 6;
            colSortedDestination.Name = "colSortedDestination";
            colSortedDestination.ReadOnly = true;
            // 
            // tabBenchmarkResults
            // 
            tabBenchmarkResults.Controls.Add(dgvBenchmarkResults);
            tabBenchmarkResults.Location = new Point(4, 29);
            tabBenchmarkResults.Margin = new Padding(3, 4, 3, 4);
            tabBenchmarkResults.Name = "tabBenchmarkResults";
            tabBenchmarkResults.Padding = new Padding(3, 4, 3, 4);
            tabBenchmarkResults.Size = new Size(701, 783);
            tabBenchmarkResults.TabIndex = 1;
            tabBenchmarkResults.Text = "Resultados del benchmark";
            tabBenchmarkResults.UseVisualStyleBackColor = true;
            // 
            // dgvBenchmarkResults
            // 
            dgvBenchmarkResults.AllowUserToAddRows = false;
            dgvBenchmarkResults.AllowUserToDeleteRows = false;
            dgvBenchmarkResults.AllowUserToResizeRows = false;
            dgvBenchmarkResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenchmarkResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvBenchmarkResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenchmarkResults.Columns.AddRange(new DataGridViewColumn[] { colResultAlgorithm, colResultSize, colResultDataKind, colResultTime, colResultComparisons, colResultSwaps, colResultComplexity, colResultVerified });
            dgvBenchmarkResults.Dock = DockStyle.Fill;
            dgvBenchmarkResults.Location = new Point(3, 4);
            dgvBenchmarkResults.Margin = new Padding(3, 4, 3, 4);
            dgvBenchmarkResults.MultiSelect = false;
            dgvBenchmarkResults.Name = "dgvBenchmarkResults";
            dgvBenchmarkResults.ReadOnly = true;
            dgvBenchmarkResults.RowHeadersVisible = false;
            dgvBenchmarkResults.RowHeadersWidth = 51;
            dgvBenchmarkResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmarkResults.Size = new Size(695, 775);
            dgvBenchmarkResults.TabIndex = 0;
            // 
            // colResultAlgorithm
            // 
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            colResultAlgorithm.DefaultCellStyle = dataGridViewCellStyle1;
            colResultAlgorithm.FillWeight = 120F;
            colResultAlgorithm.HeaderText = "Algoritmo / estructura";
            colResultAlgorithm.MinimumWidth = 6;
            colResultAlgorithm.Name = "colResultAlgorithm";
            colResultAlgorithm.ReadOnly = true;
            // 
            // colResultSize
            // 
            colResultSize.FillWeight = 55F;
            colResultSize.HeaderText = "n";
            colResultSize.MinimumWidth = 6;
            colResultSize.Name = "colResultSize";
            colResultSize.ReadOnly = true;
            // 
            // colResultDataKind
            // 
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            colResultDataKind.DefaultCellStyle = dataGridViewCellStyle2;
            colResultDataKind.FillWeight = 70F;
            colResultDataKind.HeaderText = "Datos";
            colResultDataKind.MinimumWidth = 6;
            colResultDataKind.Name = "colResultDataKind";
            colResultDataKind.ReadOnly = true;
            // 
            // colResultTime
            // 
            colResultTime.FillWeight = 62F;
            colResultTime.HeaderText = "Mediana (ms)";
            colResultTime.MinimumWidth = 6;
            colResultTime.Name = "colResultTime";
            colResultTime.ReadOnly = true;
            // 
            // colResultComparisons
            // 
            colResultComparisons.FillWeight = 96F;
            colResultComparisons.HeaderText = "Comparaciones";
            colResultComparisons.MinimumWidth = 6;
            colResultComparisons.Name = "colResultComparisons";
            colResultComparisons.ReadOnly = true;
            // 
            // colResultSwaps
            // 
            colResultSwaps.FillWeight = 80F;
            colResultSwaps.HeaderText = "Intercambios";
            colResultSwaps.MinimumWidth = 6;
            colResultSwaps.Name = "colResultSwaps";
            colResultSwaps.ReadOnly = true;
            // 
            // colResultComplexity
            // 
            colResultComplexity.FillWeight = 75F;
            colResultComplexity.HeaderText = "Teórica";
            colResultComplexity.MinimumWidth = 6;
            colResultComplexity.Name = "colResultComplexity";
            colResultComplexity.ReadOnly = true;
            // 
            // colResultVerified
            // 
            colResultVerified.FillWeight = 62F;
            colResultVerified.HeaderText = "Verificado";
            colResultVerified.MinimumWidth = 6;
            colResultVerified.Name = "colResultVerified";
            colResultVerified.ReadOnly = true;
            // 
            // pnlSortingControls
            // 
            pnlSortingControls.Controls.Add(lblSortCriterion);
            pnlSortingControls.Controls.Add(cmbSortCriterion);
            pnlSortingControls.Controls.Add(btnSortPackages);
            pnlSortingControls.Controls.Add(lblSortSummary);
            pnlSortingControls.Controls.Add(lblBenchmarkKind);
            pnlSortingControls.Controls.Add(rdbSortingBenchmark);
            pnlSortingControls.Controls.Add(rdbSearchBenchmark);
            pnlSortingControls.Controls.Add(btnStartBenchmark);
            pnlSortingControls.Controls.Add(btnCancelBenchmark);
            pnlSortingControls.Controls.Add(prgBenchmark);
            pnlSortingControls.Controls.Add(lblBenchmarkStatus);
            pnlSortingControls.Dock = DockStyle.Top;
            pnlSortingControls.Location = new Point(3, 4);
            pnlSortingControls.Margin = new Padding(3, 4, 3, 4);
            pnlSortingControls.Name = "pnlSortingControls";
            pnlSortingControls.Size = new Size(1357, 101);
            pnlSortingControls.TabIndex = 0;
            // 
            // lblSortCriterion
            // 
            lblSortCriterion.AutoSize = true;
            lblSortCriterion.Location = new Point(7, 17);
            lblSortCriterion.Name = "lblSortCriterion";
            lblSortCriterion.Size = new Size(158, 20);
            lblSortCriterion.TabIndex = 0;
            lblSortCriterion.Text = "Ordenar paquetes por:";
            // 
            // cmbSortCriterion
            // 
            cmbSortCriterion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortCriterion.FormattingEnabled = true;
            cmbSortCriterion.Location = new Point(157, 12);
            cmbSortCriterion.Margin = new Padding(3, 4, 3, 4);
            cmbSortCriterion.Name = "cmbSortCriterion";
            cmbSortCriterion.Size = new Size(251, 28);
            cmbSortCriterion.TabIndex = 1;
            cmbSortCriterion.Format += cmbSortCriterion_Format;
            // 
            // btnSortPackages
            // 
            btnSortPackages.Location = new Point(419, 9);
            btnSortPackages.Margin = new Padding(3, 4, 3, 4);
            btnSortPackages.Name = "btnSortPackages";
            btnSortPackages.Size = new Size(149, 37);
            btnSortPackages.TabIndex = 2;
            btnSortPackages.Text = "Ordenar paquetes";
            btnSortPackages.UseVisualStyleBackColor = true;
            btnSortPackages.Click += btnSortPackages_Click;
            // 
            // lblSortSummary
            // 
            lblSortSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSortSummary.AutoEllipsis = true;
            lblSortSummary.Location = new Point(577, 9);
            lblSortSummary.Name = "lblSortSummary";
            lblSortSummary.Size = new Size(773, 37);
            lblSortSummary.TabIndex = 3;
            lblSortSummary.Text = "Elige un criterio y presiona \"Ordenar paquetes\" (QuickSort con mediana de tres).";
            lblSortSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBenchmarkKind
            // 
            lblBenchmarkKind.AutoSize = true;
            lblBenchmarkKind.Location = new Point(7, 65);
            lblBenchmarkKind.Name = "lblBenchmarkKind";
            lblBenchmarkKind.Size = new Size(85, 20);
            lblBenchmarkKind.TabIndex = 4;
            lblBenchmarkKind.Text = "Benchmark:";
            // 
            // rdbSortingBenchmark
            // 
            rdbSortingBenchmark.AutoSize = true;
            rdbSortingBenchmark.Checked = true;
            rdbSortingBenchmark.Location = new Point(91, 63);
            rdbSortingBenchmark.Margin = new Padding(3, 4, 3, 4);
            rdbSortingBenchmark.Name = "rdbSortingBenchmark";
            rdbSortingBenchmark.Size = new Size(126, 24);
            rdbSortingBenchmark.TabIndex = 5;
            rdbSortingBenchmark.TabStop = true;
            rdbSortingBenchmark.Text = "Ordenamiento";
            rdbSortingBenchmark.UseVisualStyleBackColor = true;
            rdbSortingBenchmark.CheckedChanged += rdbBenchmarkKind_CheckedChanged;
            // 
            // rdbSearchBenchmark
            // 
            rdbSearchBenchmark.AutoSize = true;
            rdbSearchBenchmark.Location = new Point(210, 63);
            rdbSearchBenchmark.Margin = new Padding(3, 4, 3, 4);
            rdbSearchBenchmark.Name = "rdbSearchBenchmark";
            rdbSearchBenchmark.Size = new Size(95, 24);
            rdbSearchBenchmark.TabIndex = 6;
            rdbSearchBenchmark.Text = "Búsqueda";
            rdbSearchBenchmark.UseVisualStyleBackColor = true;
            rdbSearchBenchmark.CheckedChanged += rdbBenchmarkKind_CheckedChanged;
            // 
            // btnStartBenchmark
            // 
            btnStartBenchmark.Location = new Point(309, 56);
            btnStartBenchmark.Margin = new Padding(3, 4, 3, 4);
            btnStartBenchmark.Name = "btnStartBenchmark";
            btnStartBenchmark.Size = new Size(149, 37);
            btnStartBenchmark.TabIndex = 7;
            btnStartBenchmark.Text = "Iniciar benchmark";
            btnStartBenchmark.UseVisualStyleBackColor = true;
            btnStartBenchmark.Click += btnStartBenchmark_Click;
            // 
            // btnCancelBenchmark
            // 
            btnCancelBenchmark.Enabled = false;
            btnCancelBenchmark.Location = new Point(464, 56);
            btnCancelBenchmark.Margin = new Padding(3, 4, 3, 4);
            btnCancelBenchmark.Name = "btnCancelBenchmark";
            btnCancelBenchmark.Size = new Size(103, 37);
            btnCancelBenchmark.TabIndex = 8;
            btnCancelBenchmark.Text = "Cancelar";
            btnCancelBenchmark.UseVisualStyleBackColor = true;
            btnCancelBenchmark.Click += btnCancelBenchmark_Click;
            // 
            // prgBenchmark
            // 
            prgBenchmark.Location = new Point(576, 60);
            prgBenchmark.Margin = new Padding(3, 4, 3, 4);
            prgBenchmark.Name = "prgBenchmark";
            prgBenchmark.Size = new Size(229, 29);
            prgBenchmark.TabIndex = 9;
            // 
            // lblBenchmarkStatus
            // 
            lblBenchmarkStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBenchmarkStatus.AutoEllipsis = true;
            lblBenchmarkStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBenchmarkStatus.Location = new Point(814, 56);
            lblBenchmarkStatus.Name = "lblBenchmarkStatus";
            lblBenchmarkStatus.Size = new Size(537, 37);
            lblBenchmarkStatus.TabIndex = 10;
            lblBenchmarkStatus.Text = "10,000 / 50,000 / 100,000 elementos; 5 repeticiones por medición.";
            lblBenchmarkStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblScenarioSummary
            // 
            lblScenarioSummary.Dock = DockStyle.Bottom;
            lblScenarioSummary.Location = new Point(0, 963);
            lblScenarioSummary.Name = "lblScenarioSummary";
            lblScenarioSummary.Padding = new Padding(7, 0, 7, 0);
            lblScenarioSummary.Size = new Size(1371, 37);
            lblScenarioSummary.TabIndex = 1;
            lblScenarioSummary.Text = "Datos de ejemplo: sin cargar";
            lblScenarioSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 1000);
            Controls.Add(tabMain);
            Controls.Add(lblScenarioSummary);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 851);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PharmacyLogistics — Logística de farmacias";
            tabMain.ResumeLayout(false);
            tabOrdersDispatch.ResumeLayout(false);
            grpPending.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPending).EndInit();
            grpDispatched.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDispatched).EndInit();
            pnlDispatchedActions.ResumeLayout(false);
            grpReceived.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReceived).EndInit();
            pnlDispatchActions.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            grpFleet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFleet).EndInit();
            grpAuditLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).EndInit();
            grpNewOrder.ResumeLayout(false);
            grpNewOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderLines).EndInit();
            tabCatalogSearch.ResumeLayout(false);
            grpCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
            pnlCatalogSearch.ResumeLayout(false);
            pnlCatalogSearch.PerformLayout();
            grpMedicineDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBatches).EndInit();
            grpNewMedicine.ResumeLayout(false);
            grpNewMedicine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeightKg).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBatchQuantity).EndInit();
            grpTrackingSearch.ResumeLayout(false);
            grpTrackingSearch.PerformLayout();
            tabRoutes.ResumeLayout(false);
            tabRouteDetails.ResumeLayout(false);
            tabRouteSheet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRouteSheet).EndInit();
            tabDijkstraTrace.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDijkstraTrace).EndInit();
            tabRoadClosures.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClosedRoads).EndInit();
            pnlRoadClosureActions.ResumeLayout(false);
            pnlRouteControls.ResumeLayout(false);
            pnlRouteControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkAnimationSpeed).EndInit();
            tabSortingBenchmarks.ResumeLayout(false);
            splCharts.Panel1.ResumeLayout(false);
            splCharts.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splCharts).EndInit();
            splCharts.ResumeLayout(false);
            tabSortingDetails.ResumeLayout(false);
            tabSortedPackages.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSortedPackages).EndInit();
            tabBenchmarkResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkResults).EndInit();
            pnlSortingControls.ResumeLayout(false);
            pnlSortingControls.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabOrdersDispatch;
        private TabPage tabCatalogSearch;
        private TabPage tabRoutes;
        private TabPage tabSortingBenchmarks;
        private Label lblScenarioSummary;
        private GroupBox grpNewOrder;
        private Label lblPharmacy;
        private ComboBox cmbPharmacy;
        private Label lblServiceLevel;
        private RadioButton rdbStandard;
        private RadioButton rdbExpress;
        private Label lblMedicine;
        private ComboBox cmbMedicine;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnAddLine;
        private DataGridView dgvOrderLines;
        private DataGridViewTextBoxColumn colLineCode;
        private DataGridViewTextBoxColumn colLineMedicine;
        private DataGridViewTextBoxColumn colLineQuantity;
        private Button btnRemoveLine;
        private Button btnRegisterOrder;
        private Panel pnlRightColumn;
        private GroupBox grpFleet;
        private DataGridView dgvFleet;
        private DataGridViewTextBoxColumn colFleetPlate;
        private DataGridViewTextBoxColumn colFleetType;
        private DataGridViewTextBoxColumn colFleetStatus;
        private DataGridViewTextBoxColumn colFleetLocation;
        private Label lblAvailableVehicles;
        private GroupBox grpAuditLog;
        private DataGridView dgvAuditLog;
        private DataGridViewTextBoxColumn colAuditNumber;
        private DataGridViewTextBoxColumn colAuditDescription;
        private Panel pnlDispatchActions;
        private Button btnClassifyReceived;
        private Button btnDispatchNext;
        private Button btnUndoLast;
        private Button btnImportOrders;
        private Label lblDispatchStatus;
        private GroupBox grpReceived;
        private DataGridView dgvReceived;
        private DataGridViewTextBoxColumn colReceivedOrder;
        private DataGridViewTextBoxColumn colReceivedPharmacy;
        private DataGridViewTextBoxColumn colReceivedServiceLevel;
        private DataGridViewTextBoxColumn colReceivedPriority;
        private DataGridViewTextBoxColumn colReceivedArrival;
        private GroupBox grpDispatched;
        private Panel pnlDispatchedActions;
        private Button btnMarkDelivered;
        private Button btnExportDispatched;
        private DataGridViewTextBoxColumn colDispatchedPharmacy;
        private DataGridViewTextBoxColumn colDispatchedStatus;
        private DataGridView dgvDispatched;
        private DataGridViewTextBoxColumn colDispatchedOrder;
        private DataGridViewTextBoxColumn colDispatchedTracking;
        private DataGridViewTextBoxColumn colDispatchedPriority;
        private DataGridViewTextBoxColumn colDispatchedVehicle;
        private DataGridViewTextBoxColumn colDispatchedWeight;
        private GroupBox grpPending;
        private DataGridView dgvPending;
        private DataGridViewTextBoxColumn colPendingPosition;
        private DataGridViewTextBoxColumn colPendingOrder;
        private DataGridViewTextBoxColumn colPendingPharmacy;
        private DataGridViewTextBoxColumn colPendingPriority;
        private DataGridViewTextBoxColumn colPendingArrival;
        private DataGridViewTextBoxColumn colPendingWeight;
        private DataGridViewTextBoxColumn colPendingColdChain;
        private GroupBox grpTrackingSearch;
        private Label lblTrackingNumber;
        private TextBox txtTrackingNumber;
        private Button btnSearchTracking;
        private Label lblTrackingResult;
        private GroupBox grpCatalog;
        private Panel pnlCatalogSearch;
        private Label lblMedicineCode;
        private TextBox txtMedicineCode;
        private Button btnSearchMedicine;
        private Label lblCatalogInfo;
        private DataGridView dgvCatalog;
        private DataGridViewTextBoxColumn colCatalogCode;
        private DataGridViewTextBoxColumn colCatalogName;
        private DataGridViewTextBoxColumn colCatalogStorage;
        private DataGridViewTextBoxColumn colCatalogWeight;
        private DataGridViewTextBoxColumn colCatalogPrice;
        private DataGridViewTextBoxColumn colCatalogStock;
        private DataGridViewTextBoxColumn colCatalogStatus;
        private GroupBox grpMedicineDetail;
        private DataGridView dgvBatches;
        private DataGridViewTextBoxColumn colBatchNumber;
        private DataGridViewTextBoxColumn colBatchExpiration;
        private DataGridViewTextBoxColumn colBatchQuantity;
        private DataGridViewTextBoxColumn colBatchStatus;
        private Button btnRemoveMedicine;
        private GroupBox grpNewMedicine;
        private Label lblMedicineName;
        private TextBox txtMedicineName;
        private Label lblStorageType;
        private ComboBox cmbStorageType;
        private Label lblWeight;
        private NumericUpDown nudWeightKg;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblBatchQuantity;
        private NumericUpDown nudBatchQuantity;
        private Label lblExpiration;
        private DateTimePicker dtpExpiration;
        private Button btnAddMedicine;
        private Panel pnlRouteControls;
        private Label lblOrigin;
        private ComboBox cmbOrigin;
        private Label lblDestination;
        private ComboBox cmbDestination;
        private Button btnCalculateRoute;
        private Button btnAnimateTrace;
        private Button btnCancelAnimation;
        private Label lblAnimationSpeed;
        private TrackBar trkAnimationSpeed;
        private Button btnCloseRoad;
        private Label lblSelectedRoad;
        private Label lblRouteSummary;
        private PharmacyLogistics.UI.NetworkMapPanel pnlNetworkMap;
        private TabControl tabRouteDetails;
        private TabPage tabRouteSheet;
        private DataGridView dgvRouteSheet;
        private DataGridViewTextBoxColumn colLegNumber;
        private DataGridViewTextBoxColumn colLegFrom;
        private DataGridViewTextBoxColumn colLegTo;
        private DataGridViewTextBoxColumn colLegNodeType;
        private DataGridViewTextBoxColumn colLegKm;
        private DataGridViewTextBoxColumn colLegCumulativeKm;
        private DataGridViewTextBoxColumn colLegCumulativeMinutes;
        private TabPage tabDijkstraTrace;
        private DataGridView dgvDijkstraTrace;
        private DataGridViewTextBoxColumn colTraceStep;
        private DataGridViewTextBoxColumn colTraceAction;
        private DataGridViewTextBoxColumn colTraceNode;
        private DataGridViewTextBoxColumn colTraceNodeDistance;
        private DataGridViewTextBoxColumn colTraceNeighbor;
        private DataGridViewTextBoxColumn colTraceWeight;
        private DataGridViewTextBoxColumn colTracePrevious;
        private DataGridViewTextBoxColumn colTraceCandidate;
        private DataGridViewTextBoxColumn colTraceHeapSize;
        private TabPage tabRoadClosures;
        private DataGridView dgvClosedRoads;
        private DataGridViewTextBoxColumn colClosedFrom;
        private DataGridViewTextBoxColumn colClosedTo;
        private DataGridViewTextBoxColumn colClosedKm;
        private Panel pnlRoadClosureActions;
        private Button btnReopenRoad;
        private Button btnReopenAllRoads;
        private Panel pnlSortingControls;
        private Label lblSortCriterion;
        private ComboBox cmbSortCriterion;
        private Button btnSortPackages;
        private Label lblSortSummary;
        private Label lblBenchmarkKind;
        private RadioButton rdbSortingBenchmark;
        private RadioButton rdbSearchBenchmark;
        private Button btnStartBenchmark;
        private Button btnCancelBenchmark;
        private ProgressBar prgBenchmark;
        private Label lblBenchmarkStatus;
        private TabControl tabSortingDetails;
        private TabPage tabSortedPackages;
        private DataGridView dgvSortedPackages;
        private DataGridViewTextBoxColumn colSortedPosition;
        private DataGridViewTextBoxColumn colSortedTracking;
        private DataGridViewTextBoxColumn colSortedUrgency;
        private DataGridViewTextBoxColumn colSortedWeight;
        private DataGridViewTextBoxColumn colSortedPostalCode;
        private DataGridViewTextBoxColumn colSortedDestination;
        private TabPage tabBenchmarkResults;
        private DataGridView dgvBenchmarkResults;
        private DataGridViewTextBoxColumn colResultAlgorithm;
        private DataGridViewTextBoxColumn colResultSize;
        private DataGridViewTextBoxColumn colResultDataKind;
        private DataGridViewTextBoxColumn colResultTime;
        private DataGridViewTextBoxColumn colResultComparisons;
        private DataGridViewTextBoxColumn colResultSwaps;
        private DataGridViewTextBoxColumn colResultComplexity;
        private DataGridViewTextBoxColumn colResultVerified;
        private SplitContainer splCharts;
        private PharmacyLogistics.UI.ComplexityChartPanel pnlTimeChart;
        private PharmacyLogistics.UI.ComplexityChartPanel pnlOperationsChart;
    }
}
