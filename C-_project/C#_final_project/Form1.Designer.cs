namespace C__final_project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlPages = new C__final_project.CardPanel();
            this.pnlTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSearchHost = new System.Windows.Forms.Panel();
            this.tblCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardClosed = new C__final_project.CardPanel();
            this.lblClosed = new System.Windows.Forms.Label();
            this.lblClosedHint = new System.Windows.Forms.Label();
            this.lblClosedTitle = new System.Windows.Forms.Label();
            this.picClosed = new System.Windows.Forms.PictureBox();
            this.cardTasks = new C__final_project.CardPanel();
            this.lblTasks = new System.Windows.Forms.Label();
            this.lblTasksHint = new System.Windows.Forms.Label();
            this.lblTasksTitle = new System.Windows.Forms.Label();
            this.picTasks = new System.Windows.Forms.PictureBox();
            this.cardLeads = new C__final_project.CardPanel();
            this.lblLeads = new System.Windows.Forms.Label();
            this.lblLeadsHint = new System.Windows.Forms.Label();
            this.lblLeadsTitle = new System.Windows.Forms.Label();
            this.picLeads = new System.Windows.Forms.PictureBox();
            this.cardTotal = new C__final_project.CardPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalHint = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.picTotal = new System.Windows.Forms.PictureBox();
            this.pnlSearch = new C__final_project.CardPanel();
            this.tblSearch = new System.Windows.Forms.TableLayoutPanel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.lblFilterType = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnTabCustomers = new System.Windows.Forms.Button();
            this.btnTabPipeline = new System.Windows.Forms.Button();
            this.btnTabInteractions = new System.Windows.Forms.Button();
            this.btnTabTasks = new System.Windows.Forms.Button();
            this.btnTabLog = new System.Windows.Forms.Button();
            this.btnTabReports = new System.Windows.Forms.Button();
            this.pageCustomers = new System.Windows.Forms.Panel();
            this.gridCustomers = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGridHint = new System.Windows.Forms.Label();
            this.lblRecords = new System.Windows.Forms.Label();
            this.pagePipeline = new System.Windows.Forms.Panel();
            this.tblStages = new System.Windows.Forms.TableLayoutPanel();
            this.cardStage1 = new C__final_project.CardPanel();
            this.listStage1 = new System.Windows.Forms.Panel();
            this.lblStage1 = new System.Windows.Forms.Label();
            this.cardStage2 = new C__final_project.CardPanel();
            this.listStage2 = new System.Windows.Forms.Panel();
            this.lblStage2 = new System.Windows.Forms.Label();
            this.cardStage3 = new C__final_project.CardPanel();
            this.listStage3 = new System.Windows.Forms.Panel();
            this.lblStage3 = new System.Windows.Forms.Label();
            this.cardStage4 = new C__final_project.CardPanel();
            this.listStage4 = new System.Windows.Forms.Panel();
            this.lblStage4 = new System.Windows.Forms.Label();
            this.lblPipeline = new System.Windows.Forms.Label();
            this.pageInteractions = new System.Windows.Forms.Panel();
            this.listInteractions = new System.Windows.Forms.Panel();
            this.tblNewInteraction = new System.Windows.Forms.TableLayoutPanel();
            this.btnSaveInteraction = new System.Windows.Forms.Button();
            this.txtInteractionNotes = new System.Windows.Forms.TextBox();
            this.lblInteractionNotes = new System.Windows.Forms.Label();
            this.cmbInteractionType = new System.Windows.Forms.ComboBox();
            this.lblInteractionType = new System.Windows.Forms.Label();
            this.lblInteractions = new System.Windows.Forms.Label();
            this.pageTasks = new System.Windows.Forms.Panel();
            this.listTasks = new System.Windows.Forms.Panel();
            this.tblNewTask = new System.Windows.Forms.TableLayoutPanel();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.txtNewTask = new System.Windows.Forms.TextBox();
            this.lblNewTask = new System.Windows.Forms.Label();
            this.lblTasksPage = new System.Windows.Forms.Label();
            this.pageLog = new System.Windows.Forms.Panel();
            this.gridLog = new System.Windows.Forms.DataGridView();
            this.colLogTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLog = new System.Windows.Forms.Label();
            this.pageReports = new System.Windows.Forms.Panel();
            this.tblCharts = new System.Windows.Forms.TableLayoutPanel();
            this.chartStages = new C__final_project.BarChart();
            this.chartSources = new C__final_project.DoughnutChart();
            this.pnlDetailsHost = new System.Windows.Forms.Panel();
            this.pnlDetails = new C__final_project.CardPanel();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblFormMode = new System.Windows.Forms.Label();
            this.lblCustomerId = new System.Windows.Forms.Label();
            this.txtCustomerId = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblStage = new System.Windows.Forms.Label();
            this.cmbStage = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.radActive = new System.Windows.Forms.RadioButton();
            this.radInactive = new System.Windows.Forms.RadioButton();
            this.lblSource = new System.Windows.Forms.Label();
            this.cmbSource = new System.Windows.Forms.ComboBox();
            this.lblRegistered = new System.Windows.Forms.Label();
            this.dtpRegistered = new System.Windows.Forms.DateTimePicker();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblReady = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFiles = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSwitchEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuInteractions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPipeline = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTasks = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.lblToast = new System.Windows.Forms.Label();
            this.toastTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picClosed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTasks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLeads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlPages.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlSearchHost.SuspendLayout();
            this.tblCards.SuspendLayout();
            this.cardClosed.SuspendLayout();
            this.cardTasks.SuspendLayout();
            this.cardLeads.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.tblSearch.SuspendLayout();
            this.pageCustomers.SuspendLayout();
            this.gridCustomers.SuspendLayout();
            this.pagePipeline.SuspendLayout();
            this.tblStages.SuspendLayout();
            this.cardStage1.SuspendLayout();
            this.cardStage2.SuspendLayout();
            this.cardStage3.SuspendLayout();
            this.cardStage4.SuspendLayout();
            this.pageInteractions.SuspendLayout();
            this.tblNewInteraction.SuspendLayout();
            this.pageTasks.SuspendLayout();
            this.tblNewTask.SuspendLayout();
            this.pageLog.SuspendLayout();
            this.gridLog.SuspendLayout();
            this.pageReports.SuspendLayout();
            this.tblCharts.SuspendLayout();
            this.pnlDetailsHost.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlPages);
            this.pnlMain.Controls.Add(this.pnlTabs);
            this.pnlMain.Controls.Add(this.pnlSearchHost);
            this.pnlMain.Controls.Add(this.tblCards);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 24);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(8, 8, 0, 8);
            this.pnlMain.Size = new System.Drawing.Size(950, 674);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlPages
            // 
            this.pnlPages.Controls.Add(this.pageCustomers);
            this.pnlPages.Controls.Add(this.pagePipeline);
            this.pnlPages.Controls.Add(this.pageInteractions);
            this.pnlPages.Controls.Add(this.pageTasks);
            this.pnlPages.Controls.Add(this.pageLog);
            this.pnlPages.Controls.Add(this.pageReports);
            this.pnlPages.BackColor = System.Drawing.Color.White;
            this.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPages.Location = new System.Drawing.Point(8, 204);
            this.pnlPages.Name = "pnlPages";
            this.pnlPages.Padding = new System.Windows.Forms.Padding(10);
            this.pnlPages.Size = new System.Drawing.Size(942, 462);
            this.pnlPages.TabIndex = 0;
            // 
            // pnlTabs
            // 
            this.pnlTabs.Controls.Add(this.btnTabCustomers);
            this.pnlTabs.Controls.Add(this.btnTabPipeline);
            this.pnlTabs.Controls.Add(this.btnTabInteractions);
            this.pnlTabs.Controls.Add(this.btnTabTasks);
            this.pnlTabs.Controls.Add(this.btnTabLog);
            this.pnlTabs.Controls.Add(this.btnTabReports);
            this.pnlTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabs.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlTabs.Location = new System.Drawing.Point(8, 170);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(942, 34);
            this.pnlTabs.TabIndex = 1;
            this.pnlTabs.WrapContents = false;
            // 
            // pnlSearchHost
            // 
            this.pnlSearchHost.Controls.Add(this.pnlSearch);
            this.pnlSearchHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchHost.Location = new System.Drawing.Point(8, 108);
            this.pnlSearchHost.Name = "pnlSearchHost";
            this.pnlSearchHost.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlSearchHost.Size = new System.Drawing.Size(942, 62);
            this.pnlSearchHost.TabIndex = 2;
            // 
            // tblCards
            // 
            this.tblCards.Controls.Add(this.cardClosed, 0, 0);
            this.tblCards.Controls.Add(this.cardTasks, 1, 0);
            this.tblCards.Controls.Add(this.cardLeads, 2, 0);
            this.tblCards.Controls.Add(this.cardTotal, 3, 0);
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCards.ColumnCount = 4;
            this.tblCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblCards.Location = new System.Drawing.Point(8, 8);
            this.tblCards.Name = "tblCards";
            this.tblCards.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblCards.RowCount = 1;
            this.tblCards.Size = new System.Drawing.Size(942, 100);
            this.tblCards.TabIndex = 3;
            // 
            // cardClosed
            // 
            this.cardClosed.Controls.Add(this.lblClosed);
            this.cardClosed.Controls.Add(this.lblClosedHint);
            this.cardClosed.Controls.Add(this.lblClosedTitle);
            this.cardClosed.Controls.Add(this.picClosed);
            this.cardClosed.BackColor = System.Drawing.Color.White;
            this.cardClosed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardClosed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardClosed.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.cardClosed.Name = "cardClosed";
            this.cardClosed.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.cardClosed.TabIndex = 0;
            this.cardClosed.Click += new System.EventHandler(this.card_Click);
            // 
            // lblClosed
            // 
            this.lblClosed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClosed.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblClosed.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblClosed.Name = "lblClosed";
            this.lblClosed.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblClosed.TabIndex = 0;
            this.lblClosed.Text = "0";
            this.lblClosed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblClosedHint
            // 
            this.lblClosedHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblClosedHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.lblClosedHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblClosedHint.Size = new System.Drawing.Size(200, 20);
            this.lblClosedHint.Name = "lblClosedHint";
            this.lblClosedHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblClosedHint.TabIndex = 1;
            this.lblClosedHint.Text = "فلترة الصفقات المغلقة";
            this.lblClosedHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblClosedTitle
            // 
            this.lblClosedTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClosedTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClosedTitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblClosedTitle.Size = new System.Drawing.Size(200, 22);
            this.lblClosedTitle.Name = "lblClosedTitle";
            this.lblClosedTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblClosedTitle.TabIndex = 2;
            this.lblClosedTitle.Text = "الصفقات المغلقة";
            this.lblClosedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picClosed
            // 
            this.picClosed.Dock = System.Windows.Forms.DockStyle.Left;
            this.picClosed.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.picClosed.Name = "picClosed";
            this.picClosed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picClosed.TabIndex = 3;
            this.picClosed.TabStop = false;
            this.picClosed.Size = new System.Drawing.Size(52, 60);
            // 
            // cardTasks
            // 
            this.cardTasks.Controls.Add(this.lblTasks);
            this.cardTasks.Controls.Add(this.lblTasksHint);
            this.cardTasks.Controls.Add(this.lblTasksTitle);
            this.cardTasks.Controls.Add(this.picTasks);
            this.cardTasks.BackColor = System.Drawing.Color.White;
            this.cardTasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTasks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardTasks.Name = "cardTasks";
            this.cardTasks.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.cardTasks.TabIndex = 1;
            this.cardTasks.Click += new System.EventHandler(this.card_Click);
            // 
            // lblTasks
            // 
            this.lblTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTasks.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTasks.ForeColor = System.Drawing.Color.FromArgb(147, 51, 234);
            this.lblTasks.Name = "lblTasks";
            this.lblTasks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTasks.TabIndex = 0;
            this.lblTasks.Text = "0";
            this.lblTasks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTasksHint
            // 
            this.lblTasksHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTasksHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.lblTasksHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTasksHint.Size = new System.Drawing.Size(200, 20);
            this.lblTasksHint.Name = "lblTasksHint";
            this.lblTasksHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTasksHint.TabIndex = 1;
            this.lblTasksHint.Text = "فتح المهام والتذكيرات";
            this.lblTasksHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTasksTitle
            // 
            this.lblTasksTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTasksTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTasksTitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTasksTitle.Size = new System.Drawing.Size(200, 22);
            this.lblTasksTitle.Name = "lblTasksTitle";
            this.lblTasksTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTasksTitle.TabIndex = 2;
            this.lblTasksTitle.Text = "متابعات اليوم";
            this.lblTasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picTasks
            // 
            this.picTasks.Dock = System.Windows.Forms.DockStyle.Left;
            this.picTasks.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.picTasks.Name = "picTasks";
            this.picTasks.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTasks.TabIndex = 3;
            this.picTasks.TabStop = false;
            this.picTasks.Size = new System.Drawing.Size(52, 60);
            // 
            // cardLeads
            // 
            this.cardLeads.Controls.Add(this.lblLeads);
            this.cardLeads.Controls.Add(this.lblLeadsHint);
            this.cardLeads.Controls.Add(this.lblLeadsTitle);
            this.cardLeads.Controls.Add(this.picLeads);
            this.cardLeads.BackColor = System.Drawing.Color.White;
            this.cardLeads.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardLeads.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLeads.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardLeads.Name = "cardLeads";
            this.cardLeads.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.cardLeads.TabIndex = 2;
            this.cardLeads.Click += new System.EventHandler(this.card_Click);
            // 
            // lblLeads
            // 
            this.lblLeads.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLeads.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLeads.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblLeads.Name = "lblLeads";
            this.lblLeads.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLeads.TabIndex = 0;
            this.lblLeads.Text = "0";
            this.lblLeads.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLeadsHint
            // 
            this.lblLeadsHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblLeadsHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.lblLeadsHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLeadsHint.Size = new System.Drawing.Size(200, 20);
            this.lblLeadsHint.Name = "lblLeadsHint";
            this.lblLeadsHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLeadsHint.TabIndex = 1;
            this.lblLeadsHint.Text = "فلترة المحتملين";
            this.lblLeadsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLeadsTitle
            // 
            this.lblLeadsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLeadsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLeadsTitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLeadsTitle.Size = new System.Drawing.Size(200, 22);
            this.lblLeadsTitle.Name = "lblLeadsTitle";
            this.lblLeadsTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLeadsTitle.TabIndex = 2;
            this.lblLeadsTitle.Text = "العملاء المحتملين";
            this.lblLeadsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picLeads
            // 
            this.picLeads.Dock = System.Windows.Forms.DockStyle.Left;
            this.picLeads.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.picLeads.Name = "picLeads";
            this.picLeads.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLeads.TabIndex = 3;
            this.picLeads.TabStop = false;
            this.picLeads.Size = new System.Drawing.Size(52, 60);
            // 
            // cardTotal
            // 
            this.cardTotal.Controls.Add(this.lblTotal);
            this.cardTotal.Controls.Add(this.lblTotalHint);
            this.cardTotal.Controls.Add(this.lblTotalTitle);
            this.cardTotal.Controls.Add(this.picTotal);
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotal.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.cardTotal.TabIndex = 3;
            this.cardTotal.Click += new System.EventHandler(this.card_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalHint
            // 
            this.lblTotalHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.lblTotalHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalHint.Size = new System.Drawing.Size(200, 20);
            this.lblTotalHint.Name = "lblTotalHint";
            this.lblTotalHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalHint.TabIndex = 1;
            this.lblTotalHint.Text = "انقر لعرض الكل";
            this.lblTotalHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTotalTitle.Size = new System.Drawing.Size(200, 22);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalTitle.TabIndex = 2;
            this.lblTotalTitle.Text = "إجمالي العملاء";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picTotal
            // 
            this.picTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.picTotal.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.picTotal.Name = "picTotal";
            this.picTotal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTotal.TabIndex = 3;
            this.picTotal.TabStop = false;
            this.picTotal.Size = new System.Drawing.Size(52, 60);
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.tblSearch);
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(8, 7, 8, 5);
            this.pnlSearch.TabIndex = 0;
            // 
            // tblSearch
            // 
            this.tblSearch.Controls.Add(this.btnReset, 0, 0);
            this.tblSearch.Controls.Add(this.btnSearch, 1, 0);
            this.tblSearch.Controls.Add(this.cmbFilterStatus, 2, 0);
            this.tblSearch.Controls.Add(this.lblFilterStatus, 3, 0);
            this.tblSearch.Controls.Add(this.cmbFilterType, 4, 0);
            this.tblSearch.Controls.Add(this.lblFilterType, 5, 0);
            this.tblSearch.Controls.Add(this.txtSearch, 6, 0);
            this.tblSearch.Controls.Add(this.lblSearch, 7, 0);
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.ColumnCount = 8;
            this.tblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSearch.Name = "tblSearch";
            this.tblSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblSearch.RowCount = 1;
            this.tblSearch.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnReset.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnReset.Name = "btnReset";
            this.btnReset.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "إعادة تعيين";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbFilterStatus.TabIndex = 2;
            this.cmbFilterStatus.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFilterStatus.TabIndex = 3;
            this.lblFilterStatus.Text = "الحالة:";
            this.lblFilterStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.FormattingEnabled = true;
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbFilterType.TabIndex = 4;
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblFilterType
            // 
            this.lblFilterType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterType.Name = "lblFilterType";
            this.lblFilterType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFilterType.TabIndex = 5;
            this.lblFilterType.Text = "النوع:";
            this.lblFilterType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblSearch
            // 
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "البحث والفلترة:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnTabCustomers
            // 
            this.btnTabCustomers.FlatAppearance.BorderSize = 0;
            this.btnTabCustomers.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabCustomers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabCustomers.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabCustomers.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabCustomers.Name = "btnTabCustomers";
            this.btnTabCustomers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabCustomers.Size = new System.Drawing.Size(105, 34);
            this.btnTabCustomers.TabIndex = 0;
            this.btnTabCustomers.Text = "قائمة العملاء";
            this.btnTabCustomers.UseVisualStyleBackColor = false;
            this.btnTabCustomers.Click += new System.EventHandler(this.tab_Click);
            // 
            // btnTabPipeline
            // 
            this.btnTabPipeline.FlatAppearance.BorderSize = 0;
            this.btnTabPipeline.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabPipeline.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabPipeline.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabPipeline.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabPipeline.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabPipeline.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabPipeline.Name = "btnTabPipeline";
            this.btnTabPipeline.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabPipeline.Size = new System.Drawing.Size(170, 34);
            this.btnTabPipeline.TabIndex = 1;
            this.btnTabPipeline.Text = "مراحل المبيعات (Pipeline)";
            this.btnTabPipeline.UseVisualStyleBackColor = false;
            this.btnTabPipeline.Click += new System.EventHandler(this.tab_Click);
            // 
            // btnTabInteractions
            // 
            this.btnTabInteractions.FlatAppearance.BorderSize = 0;
            this.btnTabInteractions.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabInteractions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabInteractions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabInteractions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabInteractions.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabInteractions.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabInteractions.Name = "btnTabInteractions";
            this.btnTabInteractions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabInteractions.Size = new System.Drawing.Size(100, 34);
            this.btnTabInteractions.TabIndex = 2;
            this.btnTabInteractions.Text = "سجل التفاعل";
            this.btnTabInteractions.UseVisualStyleBackColor = false;
            this.btnTabInteractions.Click += new System.EventHandler(this.tab_Click);
            // 
            // btnTabTasks
            // 
            this.btnTabTasks.FlatAppearance.BorderSize = 0;
            this.btnTabTasks.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabTasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabTasks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabTasks.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabTasks.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabTasks.Name = "btnTabTasks";
            this.btnTabTasks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabTasks.Size = new System.Drawing.Size(125, 34);
            this.btnTabTasks.TabIndex = 3;
            this.btnTabTasks.Text = "المهام والتذكيرات";
            this.btnTabTasks.UseVisualStyleBackColor = false;
            this.btnTabTasks.Click += new System.EventHandler(this.tab_Click);
            // 
            // btnTabLog
            // 
            this.btnTabLog.FlatAppearance.BorderSize = 0;
            this.btnTabLog.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabLog.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabLog.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabLog.Name = "btnTabLog";
            this.btnTabLog.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabLog.Size = new System.Drawing.Size(140, 34);
            this.btnTabLog.TabIndex = 4;
            this.btnTabLog.Text = "سجل النشاطات (Log)";
            this.btnTabLog.UseVisualStyleBackColor = false;
            this.btnTabLog.Click += new System.EventHandler(this.tab_Click);
            // 
            // btnTabReports
            // 
            this.btnTabReports.FlatAppearance.BorderSize = 0;
            this.btnTabReports.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTabReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTabReports.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabReports.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnTabReports.Name = "btnTabReports";
            this.btnTabReports.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnTabReports.Size = new System.Drawing.Size(160, 34);
            this.btnTabReports.TabIndex = 5;
            this.btnTabReports.Text = "التقارير والرسوم البيانية";
            this.btnTabReports.UseVisualStyleBackColor = false;
            this.btnTabReports.Click += new System.EventHandler(this.tab_Click);
            // 
            // pageCustomers
            // 
            this.pageCustomers.Controls.Add(this.gridCustomers);
            this.pageCustomers.Controls.Add(this.lblGridHint);
            this.pageCustomers.Controls.Add(this.lblRecords);
            this.pageCustomers.BackColor = System.Drawing.Color.White;
            this.pageCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageCustomers.Name = "pageCustomers";
            this.pageCustomers.TabIndex = 0;
            // 
            // gridCustomers
            // 
            this.gridCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colName,
            this.colPhone,
            this.colEmail,
            this.colStage,
            this.colStatus,
            this.colLast});
            this.gridCustomers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.gridCustomers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.gridCustomers.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.gridCustomers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gridCustomers.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.gridCustomers.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.gridCustomers.RowTemplate.Height = 32;
            this.gridCustomers.AllowUserToAddRows = false;
            this.gridCustomers.AllowUserToDeleteRows = false;
            this.gridCustomers.AllowUserToResizeRows = false;
            this.gridCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCustomers.BackgroundColor = System.Drawing.Color.White;
            this.gridCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCustomers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridCustomers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridCustomers.ColumnHeadersHeight = 34;
            this.gridCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCustomers.EnableHeadersVisualStyles = false;
            this.gridCustomers.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.gridCustomers.MultiSelect = false;
            this.gridCustomers.Name = "gridCustomers";
            this.gridCustomers.ReadOnly = true;
            this.gridCustomers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridCustomers.RowHeadersVisible = false;
            this.gridCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCustomers.TabIndex = 0;
            this.gridCustomers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCustomers_CellClick);
            // 
            // colId
            // 
            this.colId.FillWeight = 55F;
            this.colId.HeaderText = "م (ID)";
            this.colId.Name = "colId";
            // 
            // colName
            // 
            this.colName.FillWeight = 150F;
            this.colName.HeaderText = "الاسم الكامل";
            this.colName.Name = "colName";
            // 
            // colPhone
            // 
            this.colPhone.FillWeight = 95F;
            this.colPhone.HeaderText = "الهاتف";
            this.colPhone.Name = "colPhone";
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "البريد الإلكتروني";
            this.colEmail.Name = "colEmail";
            // 
            // colStage
            // 
            this.colStage.FillWeight = 100F;
            this.colStage.HeaderText = "المرحلة (Pipeline)";
            this.colStage.Name = "colStage";
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 65F;
            this.colStatus.HeaderText = "الحالة";
            this.colStatus.Name = "colStatus";
            // 
            // colLast
            // 
            this.colLast.FillWeight = 85F;
            this.colLast.HeaderText = "آخر متابعة";
            this.colLast.Name = "colLast";
            // 
            // lblGridHint
            // 
            this.lblGridHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGridHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGridHint.Size = new System.Drawing.Size(200, 24);
            this.lblGridHint.Name = "lblGridHint";
            this.lblGridHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblGridHint.TabIndex = 1;
            this.lblGridHint.Text = "انقر على أي صف في الجدول لعرض بيانات العميل في اللوحة الجانبية.";
            this.lblGridHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecords
            // 
            this.lblRecords.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecords.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRecords.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblRecords.Size = new System.Drawing.Size(200, 28);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRecords.TabIndex = 2;
            this.lblRecords.Text = "قائمة السجلات والعملاء (Customer Records)";
            this.lblRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pagePipeline
            // 
            this.pagePipeline.Controls.Add(this.tblStages);
            this.pagePipeline.Controls.Add(this.lblPipeline);
            this.pagePipeline.BackColor = System.Drawing.Color.White;
            this.pagePipeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagePipeline.Name = "pagePipeline";
            this.pagePipeline.TabIndex = 1;
            // 
            // tblStages
            // 
            this.tblStages.Controls.Add(this.cardStage1, 3, 0);
            this.tblStages.Controls.Add(this.cardStage2, 2, 0);
            this.tblStages.Controls.Add(this.cardStage3, 1, 0);
            this.tblStages.Controls.Add(this.cardStage4, 0, 0);
            this.tblStages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblStages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblStages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblStages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblStages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblStages.ColumnCount = 4;
            this.tblStages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblStages.Name = "tblStages";
            this.tblStages.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblStages.RowCount = 1;
            this.tblStages.TabIndex = 0;
            // 
            // cardStage1
            // 
            this.cardStage1.Controls.Add(this.listStage1);
            this.cardStage1.Controls.Add(this.lblStage1);
            this.cardStage1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cardStage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStage1.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.cardStage1.Name = "cardStage1";
            this.cardStage1.Padding = new System.Windows.Forms.Padding(6);
            this.cardStage1.TabIndex = 0;
            // 
            // listStage1
            // 
            this.listStage1.AutoScroll = true;
            this.listStage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listStage1.Name = "listStage1";
            this.listStage1.TabIndex = 0;
            // 
            // lblStage1
            // 
            this.lblStage1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStage1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStage1.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblStage1.Size = new System.Drawing.Size(200, 30);
            this.lblStage1.Name = "lblStage1";
            this.lblStage1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStage1.TabIndex = 1;
            this.lblStage1.Text = "عميل محتمل";
            this.lblStage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardStage2
            // 
            this.cardStage2.Controls.Add(this.listStage2);
            this.cardStage2.Controls.Add(this.lblStage2);
            this.cardStage2.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cardStage2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStage2.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.cardStage2.Name = "cardStage2";
            this.cardStage2.Padding = new System.Windows.Forms.Padding(6);
            this.cardStage2.TabIndex = 1;
            // 
            // listStage2
            // 
            this.listStage2.AutoScroll = true;
            this.listStage2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listStage2.Name = "listStage2";
            this.listStage2.TabIndex = 0;
            // 
            // lblStage2
            // 
            this.lblStage2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStage2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStage2.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblStage2.Size = new System.Drawing.Size(200, 30);
            this.lblStage2.Name = "lblStage2";
            this.lblStage2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStage2.TabIndex = 1;
            this.lblStage2.Text = "تم التواصل";
            this.lblStage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardStage3
            // 
            this.cardStage3.Controls.Add(this.listStage3);
            this.cardStage3.Controls.Add(this.lblStage3);
            this.cardStage3.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cardStage3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStage3.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.cardStage3.Name = "cardStage3";
            this.cardStage3.Padding = new System.Windows.Forms.Padding(6);
            this.cardStage3.TabIndex = 2;
            // 
            // listStage3
            // 
            this.listStage3.AutoScroll = true;
            this.listStage3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listStage3.Name = "listStage3";
            this.listStage3.TabIndex = 0;
            // 
            // lblStage3
            // 
            this.lblStage3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStage3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStage3.ForeColor = System.Drawing.Color.FromArgb(147, 51, 234);
            this.lblStage3.Size = new System.Drawing.Size(200, 30);
            this.lblStage3.Name = "lblStage3";
            this.lblStage3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStage3.TabIndex = 1;
            this.lblStage3.Text = "إرسال العرض";
            this.lblStage3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardStage4
            // 
            this.cardStage4.Controls.Add(this.listStage4);
            this.cardStage4.Controls.Add(this.lblStage4);
            this.cardStage4.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cardStage4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStage4.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.cardStage4.Name = "cardStage4";
            this.cardStage4.Padding = new System.Windows.Forms.Padding(6);
            this.cardStage4.TabIndex = 3;
            // 
            // listStage4
            // 
            this.listStage4.AutoScroll = true;
            this.listStage4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listStage4.Name = "listStage4";
            this.listStage4.TabIndex = 0;
            // 
            // lblStage4
            // 
            this.lblStage4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStage4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStage4.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblStage4.Size = new System.Drawing.Size(200, 30);
            this.lblStage4.Name = "lblStage4";
            this.lblStage4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStage4.TabIndex = 1;
            this.lblStage4.Text = "تم الإغلاق";
            this.lblStage4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPipeline
            // 
            this.lblPipeline.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPipeline.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPipeline.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPipeline.Size = new System.Drawing.Size(200, 28);
            this.lblPipeline.Name = "lblPipeline";
            this.lblPipeline.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPipeline.TabIndex = 1;
            this.lblPipeline.Text = "لوحة مراحل المبيعات (Sales Pipeline)";
            this.lblPipeline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pageInteractions
            // 
            this.pageInteractions.Controls.Add(this.listInteractions);
            this.pageInteractions.Controls.Add(this.tblNewInteraction);
            this.pageInteractions.Controls.Add(this.lblInteractions);
            this.pageInteractions.BackColor = System.Drawing.Color.White;
            this.pageInteractions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageInteractions.Name = "pageInteractions";
            this.pageInteractions.TabIndex = 2;
            // 
            // listInteractions
            // 
            this.listInteractions.AutoScroll = true;
            this.listInteractions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listInteractions.Name = "listInteractions";
            this.listInteractions.TabIndex = 0;
            // 
            // tblNewInteraction
            // 
            this.tblNewInteraction.Controls.Add(this.btnSaveInteraction, 0, 0);
            this.tblNewInteraction.Controls.Add(this.txtInteractionNotes, 1, 0);
            this.tblNewInteraction.Controls.Add(this.lblInteractionNotes, 2, 0);
            this.tblNewInteraction.Controls.Add(this.cmbInteractionType, 3, 0);
            this.tblNewInteraction.Controls.Add(this.lblInteractionType, 4, 0);
            this.tblNewInteraction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblNewInteraction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblNewInteraction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tblNewInteraction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tblNewInteraction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tblNewInteraction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblNewInteraction.ColumnCount = 5;
            this.tblNewInteraction.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblNewInteraction.Size = new System.Drawing.Size(200, 44);
            this.tblNewInteraction.Name = "tblNewInteraction";
            this.tblNewInteraction.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.tblNewInteraction.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblNewInteraction.RowCount = 1;
            this.tblNewInteraction.TabIndex = 1;
            // 
            // btnSaveInteraction
            // 
            this.btnSaveInteraction.FlatAppearance.BorderSize = 0;
            this.btnSaveInteraction.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSaveInteraction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveInteraction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveInteraction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveInteraction.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveInteraction.ForeColor = System.Drawing.Color.White;
            this.btnSaveInteraction.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSaveInteraction.Name = "btnSaveInteraction";
            this.btnSaveInteraction.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSaveInteraction.TabIndex = 0;
            this.btnSaveInteraction.Text = "حفظ التفاعل";
            this.btnSaveInteraction.UseVisualStyleBackColor = false;
            this.btnSaveInteraction.Click += new System.EventHandler(this.btnSaveInteraction_Click);
            // 
            // txtInteractionNotes
            // 
            this.txtInteractionNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInteractionNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInteractionNotes.Name = "txtInteractionNotes";
            this.txtInteractionNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtInteractionNotes.TabIndex = 1;
            // 
            // lblInteractionNotes
            // 
            this.lblInteractionNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInteractionNotes.Name = "lblInteractionNotes";
            this.lblInteractionNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblInteractionNotes.TabIndex = 2;
            this.lblInteractionNotes.Text = "ملاحظات:";
            this.lblInteractionNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbInteractionType
            // 
            this.cmbInteractionType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbInteractionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInteractionType.FormattingEnabled = true;
            this.cmbInteractionType.Name = "cmbInteractionType";
            this.cmbInteractionType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbInteractionType.TabIndex = 3;
            // 
            // lblInteractionType
            // 
            this.lblInteractionType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInteractionType.Name = "lblInteractionType";
            this.lblInteractionType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblInteractionType.TabIndex = 4;
            this.lblInteractionType.Text = "نوع التواصل:";
            this.lblInteractionType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInteractions
            // 
            this.lblInteractions.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInteractions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInteractions.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblInteractions.Size = new System.Drawing.Size(200, 28);
            this.lblInteractions.Name = "lblInteractions";
            this.lblInteractions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblInteractions.TabIndex = 2;
            this.lblInteractions.Text = "سجل التفاعل مع العميل";
            this.lblInteractions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pageTasks
            // 
            this.pageTasks.Controls.Add(this.listTasks);
            this.pageTasks.Controls.Add(this.tblNewTask);
            this.pageTasks.Controls.Add(this.lblTasksPage);
            this.pageTasks.BackColor = System.Drawing.Color.White;
            this.pageTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageTasks.Name = "pageTasks";
            this.pageTasks.TabIndex = 3;
            // 
            // listTasks
            // 
            this.listTasks.AutoScroll = true;
            this.listTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listTasks.Name = "listTasks";
            this.listTasks.TabIndex = 0;
            // 
            // tblNewTask
            // 
            this.tblNewTask.Controls.Add(this.btnAddTask, 0, 0);
            this.tblNewTask.Controls.Add(this.txtNewTask, 1, 0);
            this.tblNewTask.Controls.Add(this.lblNewTask, 2, 0);
            this.tblNewTask.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblNewTask.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblNewTask.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tblNewTask.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblNewTask.ColumnCount = 3;
            this.tblNewTask.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblNewTask.Size = new System.Drawing.Size(200, 44);
            this.tblNewTask.Name = "tblNewTask";
            this.tblNewTask.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.tblNewTask.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblNewTask.RowCount = 1;
            this.tblNewTask.TabIndex = 1;
            // 
            // btnAddTask
            // 
            this.btnAddTask.FlatAppearance.BorderSize = 0;
            this.btnAddTask.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnAddTask.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddTask.ForeColor = System.Drawing.Color.White;
            this.btnAddTask.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddTask.TabIndex = 0;
            this.btnAddTask.Text = "إضافة";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // txtNewTask
            // 
            this.txtNewTask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewTask.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewTask.Name = "txtNewTask";
            this.txtNewTask.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNewTask.TabIndex = 1;
            // 
            // lblNewTask
            // 
            this.lblNewTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewTask.Name = "lblNewTask";
            this.lblNewTask.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNewTask.TabIndex = 2;
            this.lblNewTask.Text = "مهمة جديدة:";
            this.lblNewTask.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTasksPage
            // 
            this.lblTasksPage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTasksPage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTasksPage.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTasksPage.Size = new System.Drawing.Size(200, 28);
            this.lblTasksPage.Name = "lblTasksPage";
            this.lblTasksPage.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTasksPage.TabIndex = 2;
            this.lblTasksPage.Text = "المهام والتذكيرات اليومية للموظفين";
            this.lblTasksPage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pageLog
            // 
            this.pageLog.Controls.Add(this.gridLog);
            this.pageLog.Controls.Add(this.lblLog);
            this.pageLog.BackColor = System.Drawing.Color.White;
            this.pageLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLog.Name = "pageLog";
            this.pageLog.TabIndex = 4;
            // 
            // gridLog
            // 
            this.gridLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLogTime,
            this.colLogEmployee,
            this.colLogAction,
            this.colLogDetails});
            this.gridLog.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.gridLog.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.gridLog.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.gridLog.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gridLog.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.gridLog.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.gridLog.RowTemplate.Height = 32;
            this.gridLog.AllowUserToAddRows = false;
            this.gridLog.AllowUserToDeleteRows = false;
            this.gridLog.AllowUserToResizeRows = false;
            this.gridLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridLog.BackgroundColor = System.Drawing.Color.White;
            this.gridLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridLog.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridLog.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridLog.ColumnHeadersHeight = 34;
            this.gridLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLog.EnableHeadersVisualStyles = false;
            this.gridLog.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.gridLog.MultiSelect = false;
            this.gridLog.Name = "gridLog";
            this.gridLog.ReadOnly = true;
            this.gridLog.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridLog.RowHeadersVisible = false;
            this.gridLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridLog.TabIndex = 0;
            // 
            // colLogTime
            // 
            this.colLogTime.FillWeight = 90F;
            this.colLogTime.HeaderText = "التاريخ والوقت";
            this.colLogTime.Name = "colLogTime";
            // 
            // colLogEmployee
            // 
            this.colLogEmployee.FillWeight = 80F;
            this.colLogEmployee.HeaderText = "الموظف";
            this.colLogEmployee.Name = "colLogEmployee";
            // 
            // colLogAction
            // 
            this.colLogAction.FillWeight = 70F;
            this.colLogAction.HeaderText = "نوع العملية";
            this.colLogAction.Name = "colLogAction";
            // 
            // colLogDetails
            // 
            this.colLogDetails.FillWeight = 230F;
            this.colLogDetails.HeaderText = "التفاصيل";
            this.colLogDetails.Name = "colLogDetails";
            // 
            // lblLog
            // 
            this.lblLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLog.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLog.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLog.Size = new System.Drawing.Size(200, 28);
            this.lblLog.Name = "lblLog";
            this.lblLog.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLog.TabIndex = 1;
            this.lblLog.Text = "سجل نشاطات الموظفين (activity_log.txt)";
            this.lblLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pageReports
            // 
            this.pageReports.Controls.Add(this.tblCharts);
            this.pageReports.BackColor = System.Drawing.Color.White;
            this.pageReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageReports.Name = "pageReports";
            this.pageReports.TabIndex = 5;
            // 
            // tblCharts
            // 
            this.tblCharts.Controls.Add(this.chartStages, 0, 0);
            this.tblCharts.Controls.Add(this.chartSources, 1, 0);
            this.tblCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCharts.ColumnCount = 2;
            this.tblCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCharts.Name = "tblCharts";
            this.tblCharts.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblCharts.RowCount = 1;
            this.tblCharts.TabIndex = 0;
            // 
            // chartStages
            // 
            this.chartStages.BackColor = System.Drawing.Color.White;
            this.chartStages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartStages.Name = "chartStages";
            this.chartStages.TabIndex = 0;
            this.chartStages.Title = "توزيع العملاء حسب مراحل المبيعات (Pipeline)";
            // 
            // chartSources
            // 
            this.chartSources.BackColor = System.Drawing.Color.White;
            this.chartSources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSources.Name = "chartSources";
            this.chartSources.TabIndex = 1;
            this.chartSources.Title = "توزيع العملاء حسب المصدر";
            // 
            // pnlDetailsHost
            // 
            this.pnlDetailsHost.Controls.Add(this.pnlDetails);
            this.pnlDetailsHost.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetailsHost.Location = new System.Drawing.Point(950, 24);
            this.pnlDetailsHost.Name = "pnlDetailsHost";
            this.pnlDetailsHost.Padding = new System.Windows.Forms.Padding(8);
            this.pnlDetailsHost.Size = new System.Drawing.Size(330, 674);
            this.pnlDetailsHost.TabIndex = 1;
            // 
            // pnlDetails
            // 
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblFormMode);
            this.pnlDetails.Controls.Add(this.lblCustomerId);
            this.pnlDetails.Controls.Add(this.txtCustomerId);
            this.pnlDetails.Controls.Add(this.lblCustomerName);
            this.pnlDetails.Controls.Add(this.txtCustomerName);
            this.pnlDetails.Controls.Add(this.lblPhone);
            this.pnlDetails.Controls.Add(this.txtPhone);
            this.pnlDetails.Controls.Add(this.lblEmail);
            this.pnlDetails.Controls.Add(this.txtEmail);
            this.pnlDetails.Controls.Add(this.lblType);
            this.pnlDetails.Controls.Add(this.cmbType);
            this.pnlDetails.Controls.Add(this.lblStage);
            this.pnlDetails.Controls.Add(this.cmbStage);
            this.pnlDetails.Controls.Add(this.lblStatus);
            this.pnlDetails.Controls.Add(this.radActive);
            this.pnlDetails.Controls.Add(this.radInactive);
            this.pnlDetails.Controls.Add(this.lblSource);
            this.pnlDetails.Controls.Add(this.cmbSource);
            this.pnlDetails.Controls.Add(this.lblRegistered);
            this.pnlDetails.Controls.Add(this.dtpRegistered);
            this.pnlDetails.Controls.Add(this.lblNotes);
            this.pnlDetails.Controls.Add(this.txtNotes);
            this.pnlDetails.Controls.Add(this.btnAdd);
            this.pnlDetails.Controls.Add(this.btnEdit);
            this.pnlDetails.Controls.Add(this.btnDelete);
            this.pnlDetails.Controls.Add(this.btnClear);
            this.pnlDetails.Controls.Add(this.btnExport);
            this.pnlDetails.AutoScroll = true;
            this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.pnlDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetails.Location = new System.Drawing.Point(8, 8);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(314, 658);
            this.pnlDetails.TabIndex = 0;
            // 
            // lblDetails
            // 
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetails.Location = new System.Drawing.Point(100, 8);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDetails.Size = new System.Drawing.Size(204, 26);
            this.lblDetails.TabIndex = 0;
            this.lblDetails.Text = "بيانات العميل (Customer Details)";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFormMode
            // 
            this.lblFormMode.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblFormMode.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblFormMode.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblFormMode.Location = new System.Drawing.Point(10, 9);
            this.lblFormMode.Name = "lblFormMode";
            this.lblFormMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFormMode.Size = new System.Drawing.Size(88, 24);
            this.lblFormMode.TabIndex = 1;
            this.lblFormMode.Text = "عميل جديد";
            this.lblFormMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustomerId
            // 
            this.lblCustomerId.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCustomerId.Location = new System.Drawing.Point(202, 44);
            this.lblCustomerId.Name = "lblCustomerId";
            this.lblCustomerId.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCustomerId.Size = new System.Drawing.Size(102, 24);
            this.lblCustomerId.TabIndex = 2;
            this.lblCustomerId.Text = "كود العميل (ID):";
            this.lblCustomerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerId
            // 
            this.txtCustomerId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerId.Location = new System.Drawing.Point(10, 44);
            this.txtCustomerId.Name = "txtCustomerId";
            this.txtCustomerId.ReadOnly = true;
            this.txtCustomerId.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCustomerId.Size = new System.Drawing.Size(188, 24);
            this.txtCustomerId.TabIndex = 3;
            this.txtCustomerId.TabStop = false;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCustomerName.Location = new System.Drawing.Point(202, 76);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCustomerName.Size = new System.Drawing.Size(102, 24);
            this.lblCustomerName.TabIndex = 4;
            this.lblCustomerName.Text = "اسم العميل:";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Location = new System.Drawing.Point(10, 76);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCustomerName.Size = new System.Drawing.Size(188, 24);
            this.txtCustomerName.TabIndex = 5;
            // 
            // lblPhone
            // 
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPhone.Location = new System.Drawing.Point(202, 108);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPhone.Size = new System.Drawing.Size(102, 24);
            this.lblPhone.TabIndex = 6;
            this.lblPhone.Text = "رقم الهاتف:";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Location = new System.Drawing.Point(10, 108);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPhone.Size = new System.Drawing.Size(188, 24);
            this.txtPhone.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblEmail.Location = new System.Drawing.Point(202, 140);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEmail.Size = new System.Drawing.Size(102, 24);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "البريد الإلكتروني:";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Location = new System.Drawing.Point(10, 140);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtEmail.Size = new System.Drawing.Size(188, 24);
            this.txtEmail.TabIndex = 9;
            // 
            // lblType
            // 
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblType.Location = new System.Drawing.Point(202, 172);
            this.lblType.Name = "lblType";
            this.lblType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblType.Size = new System.Drawing.Size(102, 24);
            this.lblType.TabIndex = 10;
            this.lblType.Text = "نوع العميل:";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(10, 172);
            this.cmbType.Name = "cmbType";
            this.cmbType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbType.Size = new System.Drawing.Size(188, 24);
            this.cmbType.TabIndex = 11;
            // 
            // lblStage
            // 
            this.lblStage.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblStage.Location = new System.Drawing.Point(202, 204);
            this.lblStage.Name = "lblStage";
            this.lblStage.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStage.Size = new System.Drawing.Size(102, 24);
            this.lblStage.TabIndex = 12;
            this.lblStage.Text = "المرحلة (Pipeline):";
            this.lblStage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStage
            // 
            this.cmbStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStage.FormattingEnabled = true;
            this.cmbStage.Location = new System.Drawing.Point(10, 204);
            this.cmbStage.Name = "cmbStage";
            this.cmbStage.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbStage.Size = new System.Drawing.Size(188, 24);
            this.cmbStage.TabIndex = 13;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblStatus.Location = new System.Drawing.Point(202, 236);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStatus.Size = new System.Drawing.Size(102, 24);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "الحالة (Status):";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radActive
            // 
            this.radActive.Checked = true;
            this.radActive.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.radActive.Location = new System.Drawing.Point(118, 236);
            this.radActive.Name = "radActive";
            this.radActive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.radActive.Size = new System.Drawing.Size(80, 24);
            this.radActive.TabIndex = 15;
            this.radActive.TabStop = true;
            this.radActive.Text = "نشط";
            // 
            // radInactive
            // 
            this.radInactive.ForeColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.radInactive.Location = new System.Drawing.Point(10, 236);
            this.radInactive.Name = "radInactive";
            this.radInactive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.radInactive.Size = new System.Drawing.Size(100, 24);
            this.radInactive.TabIndex = 16;
            this.radInactive.Text = "غير نشط";
            // 
            // lblSource
            // 
            this.lblSource.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSource.Location = new System.Drawing.Point(202, 268);
            this.lblSource.Name = "lblSource";
            this.lblSource.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSource.Size = new System.Drawing.Size(102, 24);
            this.lblSource.TabIndex = 17;
            this.lblSource.Text = "مصدر العميل:";
            this.lblSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSource
            // 
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSource.FormattingEnabled = true;
            this.cmbSource.Location = new System.Drawing.Point(10, 268);
            this.cmbSource.Name = "cmbSource";
            this.cmbSource.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbSource.Size = new System.Drawing.Size(188, 24);
            this.cmbSource.TabIndex = 18;
            // 
            // lblRegistered
            // 
            this.lblRegistered.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblRegistered.Location = new System.Drawing.Point(202, 300);
            this.lblRegistered.Name = "lblRegistered";
            this.lblRegistered.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRegistered.Size = new System.Drawing.Size(102, 24);
            this.lblRegistered.TabIndex = 19;
            this.lblRegistered.Text = "تاريخ التسجيل:";
            this.lblRegistered.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpRegistered
            // 
            this.dtpRegistered.CustomFormat = "yyyy-MM-dd";
            this.dtpRegistered.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegistered.Location = new System.Drawing.Point(10, 300);
            this.dtpRegistered.Name = "dtpRegistered";
            this.dtpRegistered.Size = new System.Drawing.Size(188, 24);
            this.dtpRegistered.TabIndex = 20;
            // 
            // lblNotes
            // 
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNotes.Location = new System.Drawing.Point(202, 332);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNotes.Size = new System.Drawing.Size(102, 24);
            this.lblNotes.TabIndex = 21;
            this.lblNotes.Text = "ملاحظات (Notes):";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Location = new System.Drawing.Point(10, 358);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(294, 56);
            this.txtNotes.TabIndex = 22;
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(10, 426);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAdd.Size = new System.Drawing.Size(294, 34);
            this.btnAdd.TabIndex = 23;
            this.btnAdd.Text = "إضافة عميل (Add)";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(10, 466);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnEdit.Size = new System.Drawing.Size(294, 34);
            this.btnEdit.TabIndex = 24;
            this.btnEdit.Text = "تعديل البيانات (Edit)";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(10, 506);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnDelete.Size = new System.Drawing.Size(294, 34);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "حذف السجل (Delete)";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnClear.Location = new System.Drawing.Point(160, 546);
            this.btnClear.Name = "btnClear";
            this.btnClear.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnClear.Size = new System.Drawing.Size(144, 32);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "مسح الحقول";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExport
            // 
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(209, 250, 229);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(6, 95, 70);
            this.btnExport.Location = new System.Drawing.Point(10, 546);
            this.btnExport.Name = "btnExport";
            this.btnExport.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnExport.Size = new System.Drawing.Size(144, 32);
            this.btnExport.TabIndex = 27;
            this.btnExport.Text = "تصدير CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblReady,
            this.lblUser,
            this.lblCount,
            this.lblFiles,
            this.lblDate});
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.statusStrip.Location = new System.Drawing.Point(0, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            // 
            // lblReady
            // 
            this.lblReady.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblReady.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);
            this.lblReady.Name = "lblReady";
            this.lblReady.Text = "● جاهز (Ready)";
            // 
            // lblUser
            // 
            this.lblUser.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "المستخدم الحالي:";
            // 
            // lblCount
            // 
            this.lblCount.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "عدد السجلات:";
            // 
            // lblFiles
            // 
            this.lblFiles.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);
            this.lblFiles.Name = "lblFiles";
            this.lblFiles.Text = "التخزين: Local Files / TXT";
            // 
            // lblDate
            // 
            this.lblDate.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);
            this.lblDate.Name = "lblDate";
            this.lblDate.Spring = true;
            this.lblDate.Text = "";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuCustomers,
            this.menuInteractions,
            this.menuPipeline,
            this.menuTasks,
            this.menuLog,
            this.menuReports,
            this.menuSettings});
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip.Size = new System.Drawing.Size(1280, 24);
            this.menuStrip.TabIndex = 3;
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuExport,
            this.menuSwitchEmployee,
            this.menuExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Text = "ملف (File)";
            // 
            // menuExport
            // 
            this.menuExport.Name = "menuExport";
            this.menuExport.Text = "تصدير CSV";
            this.menuExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // menuSwitchEmployee
            // 
            this.menuSwitchEmployee.Name = "menuSwitchEmployee";
            this.menuSwitchEmployee.Text = "تبديل الموظف / خروج";
            this.menuSwitchEmployee.Click += new System.EventHandler(this.menuSwitchEmployee_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Text = "إغلاق البرنامج";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuCustomers
            // 
            this.menuCustomers.Name = "menuCustomers";
            this.menuCustomers.Text = "العملاء (Customers)";
            this.menuCustomers.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuInteractions
            // 
            this.menuInteractions.Name = "menuInteractions";
            this.menuInteractions.Text = "التواصل والمتابعات (Interactions)";
            this.menuInteractions.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuPipeline
            // 
            this.menuPipeline.Name = "menuPipeline";
            this.menuPipeline.Text = "المبيعات والفرص (Pipeline)";
            this.menuPipeline.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuTasks
            // 
            this.menuTasks.Name = "menuTasks";
            this.menuTasks.Text = "المهام والتذكيرات (Tasks)";
            this.menuTasks.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuLog
            // 
            this.menuLog.Name = "menuLog";
            this.menuLog.Text = "سجل النشاطات (Log)";
            this.menuLog.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuReports
            // 
            this.menuReports.Name = "menuReports";
            this.menuReports.Text = "التقارير (Reports)";
            this.menuReports.Click += new System.EventHandler(this.menuPage_Click);
            // 
            // menuSettings
            // 
            this.menuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpenFolder});
            this.menuSettings.Name = "menuSettings";
            this.menuSettings.Text = "الإعدادات (Settings)";
            // 
            // menuOpenFolder
            // 
            this.menuOpenFolder.Name = "menuOpenFolder";
            this.menuOpenFolder.Text = "فتح مجلد ملفات البيانات";
            this.menuOpenFolder.Click += new System.EventHandler(this.menuOpenFolder_Click);
            // 
            // lblToast
            // 
            this.lblToast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblToast.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToast.ForeColor = System.Drawing.Color.White;
            this.lblToast.Location = new System.Drawing.Point(20, 640);
            this.lblToast.Name = "lblToast";
            this.lblToast.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblToast.Size = new System.Drawing.Size(380, 42);
            this.lblToast.TabIndex = 4;
            this.lblToast.Text = "";
            this.lblToast.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblToast.Visible = false;
            // 
            // toastTimer
            // 
            this.toastTimer.Interval = 2800;
            this.toastTimer.Tick += new System.EventHandler(this.toastTimer_Tick);
            // 
            // Form1
            // 
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlDetailsHost);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.lblToast);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(237, 240, 245);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1200, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "منظومة إدارة علاقات العملاء - CRM System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.picClosed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTasks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLeads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlDetailsHost.ResumeLayout(false);
            this.pnlDetailsHost.PerformLayout();
            this.tblCharts.ResumeLayout(false);
            this.tblCharts.PerformLayout();
            this.pageReports.ResumeLayout(false);
            this.pageReports.PerformLayout();
            this.gridLog.ResumeLayout(false);
            this.gridLog.PerformLayout();
            this.pageLog.ResumeLayout(false);
            this.pageLog.PerformLayout();
            this.tblNewTask.ResumeLayout(false);
            this.tblNewTask.PerformLayout();
            this.pageTasks.ResumeLayout(false);
            this.pageTasks.PerformLayout();
            this.tblNewInteraction.ResumeLayout(false);
            this.tblNewInteraction.PerformLayout();
            this.pageInteractions.ResumeLayout(false);
            this.pageInteractions.PerformLayout();
            this.cardStage4.ResumeLayout(false);
            this.cardStage4.PerformLayout();
            this.cardStage3.ResumeLayout(false);
            this.cardStage3.PerformLayout();
            this.cardStage2.ResumeLayout(false);
            this.cardStage2.PerformLayout();
            this.cardStage1.ResumeLayout(false);
            this.cardStage1.PerformLayout();
            this.tblStages.ResumeLayout(false);
            this.tblStages.PerformLayout();
            this.pagePipeline.ResumeLayout(false);
            this.pagePipeline.PerformLayout();
            this.gridCustomers.ResumeLayout(false);
            this.gridCustomers.PerformLayout();
            this.pageCustomers.ResumeLayout(false);
            this.pageCustomers.PerformLayout();
            this.tblSearch.ResumeLayout(false);
            this.tblSearch.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();
            this.cardLeads.ResumeLayout(false);
            this.cardLeads.PerformLayout();
            this.cardTasks.ResumeLayout(false);
            this.cardTasks.PerformLayout();
            this.cardClosed.ResumeLayout(false);
            this.cardClosed.PerformLayout();
            this.tblCards.ResumeLayout(false);
            this.tblCards.PerformLayout();
            this.pnlSearchHost.ResumeLayout(false);
            this.pnlSearchHost.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlTabs.PerformLayout();
            this.pnlPages.ResumeLayout(false);
            this.pnlPages.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private C__final_project.CardPanel pnlPages;
        private System.Windows.Forms.FlowLayoutPanel pnlTabs;
        private System.Windows.Forms.Panel pnlSearchHost;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private C__final_project.CardPanel cardClosed;
        private System.Windows.Forms.Label lblClosed;
        private System.Windows.Forms.Label lblClosedHint;
        private System.Windows.Forms.Label lblClosedTitle;
        private System.Windows.Forms.PictureBox picClosed;
        private C__final_project.CardPanel cardTasks;
        private System.Windows.Forms.Label lblTasks;
        private System.Windows.Forms.Label lblTasksHint;
        private System.Windows.Forms.Label lblTasksTitle;
        private System.Windows.Forms.PictureBox picTasks;
        private C__final_project.CardPanel cardLeads;
        private System.Windows.Forms.Label lblLeads;
        private System.Windows.Forms.Label lblLeadsHint;
        private System.Windows.Forms.Label lblLeadsTitle;
        private System.Windows.Forms.PictureBox picLeads;
        private C__final_project.CardPanel cardTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalHint;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.PictureBox picTotal;
        private C__final_project.CardPanel pnlSearch;
        private System.Windows.Forms.TableLayoutPanel tblSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.Label lblFilterType;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnTabCustomers;
        private System.Windows.Forms.Button btnTabPipeline;
        private System.Windows.Forms.Button btnTabInteractions;
        private System.Windows.Forms.Button btnTabTasks;
        private System.Windows.Forms.Button btnTabLog;
        private System.Windows.Forms.Button btnTabReports;
        private System.Windows.Forms.Panel pageCustomers;
        private System.Windows.Forms.DataGridView gridCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLast;
        private System.Windows.Forms.Label lblGridHint;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Panel pagePipeline;
        private System.Windows.Forms.TableLayoutPanel tblStages;
        private C__final_project.CardPanel cardStage1;
        private System.Windows.Forms.Panel listStage1;
        private System.Windows.Forms.Label lblStage1;
        private C__final_project.CardPanel cardStage2;
        private System.Windows.Forms.Panel listStage2;
        private System.Windows.Forms.Label lblStage2;
        private C__final_project.CardPanel cardStage3;
        private System.Windows.Forms.Panel listStage3;
        private System.Windows.Forms.Label lblStage3;
        private C__final_project.CardPanel cardStage4;
        private System.Windows.Forms.Panel listStage4;
        private System.Windows.Forms.Label lblStage4;
        private System.Windows.Forms.Label lblPipeline;
        private System.Windows.Forms.Panel pageInteractions;
        private System.Windows.Forms.Panel listInteractions;
        private System.Windows.Forms.TableLayoutPanel tblNewInteraction;
        private System.Windows.Forms.Button btnSaveInteraction;
        private System.Windows.Forms.TextBox txtInteractionNotes;
        private System.Windows.Forms.Label lblInteractionNotes;
        private System.Windows.Forms.ComboBox cmbInteractionType;
        private System.Windows.Forms.Label lblInteractionType;
        private System.Windows.Forms.Label lblInteractions;
        private System.Windows.Forms.Panel pageTasks;
        private System.Windows.Forms.Panel listTasks;
        private System.Windows.Forms.TableLayoutPanel tblNewTask;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.TextBox txtNewTask;
        private System.Windows.Forms.Label lblNewTask;
        private System.Windows.Forms.Label lblTasksPage;
        private System.Windows.Forms.Panel pageLog;
        private System.Windows.Forms.DataGridView gridLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogEmployee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogDetails;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.Panel pageReports;
        private System.Windows.Forms.TableLayoutPanel tblCharts;
        private C__final_project.BarChart chartStages;
        private C__final_project.DoughnutChart chartSources;
        private System.Windows.Forms.Panel pnlDetailsHost;
        private C__final_project.CardPanel pnlDetails;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblFormMode;
        private System.Windows.Forms.Label lblCustomerId;
        private System.Windows.Forms.TextBox txtCustomerId;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.ComboBox cmbStage;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.RadioButton radActive;
        private System.Windows.Forms.RadioButton radInactive;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cmbSource;
        private System.Windows.Forms.Label lblRegistered;
        private System.Windows.Forms.DateTimePicker dtpRegistered;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblReady;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblFiles;
        private System.Windows.Forms.ToolStripStatusLabel lblDate;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuExport;
        private System.Windows.Forms.ToolStripMenuItem menuSwitchEmployee;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuCustomers;
        private System.Windows.Forms.ToolStripMenuItem menuInteractions;
        private System.Windows.Forms.ToolStripMenuItem menuPipeline;
        private System.Windows.Forms.ToolStripMenuItem menuTasks;
        private System.Windows.Forms.ToolStripMenuItem menuLog;
        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.ToolStripMenuItem menuSettings;
        private System.Windows.Forms.ToolStripMenuItem menuOpenFolder;
        private System.Windows.Forms.Label lblToast;
        private System.Windows.Forms.Timer toastTimer;
    }
}
