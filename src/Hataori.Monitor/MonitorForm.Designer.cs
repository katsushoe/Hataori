#nullable enable

namespace Hataori.Monitor;

partial class MonitorForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel rootLayout = null!;
    private FlowLayoutPanel toolbar = null!;
    private Button refreshButton = null!;
    private Button settingsButton = null!;
    private Button updateButton = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private ToolStripMenuItem openMenuItem = null!;
    private ToolStripMenuItem settingsMenuItem = null!;
    private ToolStripSeparator mcpServerSeparatorTop = null!;
    private ToolStripMenuItem mcpServerMenuItem = null!;
    private McpStatusMenuItem mcpStatusLabel = null!;
    private ToolStripSeparator mcpStatusSeparator = null!;
    private ToolStripMenuItem mcpCheckMenuItem = null!;
    private ToolStripMenuItem mcpStartMenuItem = null!;
    private ToolStripMenuItem mcpStopMenuItem = null!;
    private ToolStripSeparator mcpServerSeparatorBottom = null!;
    private ToolStripMenuItem restartServerMenuItem = null!;
    private ToolStripMenuItem exitMenuItem = null!;
    private Button cancelTaskButton = null!;
    private Button cancelRunButton = null!;
    private Label connectionStatusLabel = null!;
    private TabControl tabs = null!;
    private TabPage tasksPage = null!;
    private TabPage agentsPage = null!;
    private TabPage sessionsPage = null!;
    private TabPage runsPage = null!;
    private TabPage statusPage = null!;
    private DataGridView taskGrid = null!;
    private DataGridView agentGrid = null!;
    private DataGridView sessionGrid = null!;
    private DataGridView runGrid = null!;
    private TableLayoutPanel statusLayout = null!;
    private Label serverValueLabel = null!;
    private Label itogurumaValueLabel = null!;
    private Label mcpValueLabel = null!;
    private Label sqliteValueLabel = null!;
    private Label queueValueLabel = null!;
    private Label queueNameLabel = null!;
    private System.Windows.Forms.Timer refreshTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (!_lifetime.IsCancellationRequested) _lifetime.Cancel();
            _lifetime.Dispose();
            components?.Dispose();
        }

        base.Dispose(disposing);
        if (disposing)
        {
            _trayIcons.Dispose();
            _notifyIcon.Dispose();
            _mcpLed.Dispose();
            _windowIcon.Dispose();
        }
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        toolbar = new FlowLayoutPanel();
        refreshButton = new Button();
        settingsButton = new Button();
        updateButton = new Button();
        trayIcon = new NotifyIcon(components);
        trayMenu = new ContextMenuStrip(components);
        openMenuItem = new ToolStripMenuItem();
        settingsMenuItem = new ToolStripMenuItem();
        mcpServerSeparatorTop = new ToolStripSeparator();
        mcpServerMenuItem = new ToolStripMenuItem();
        mcpStatusLabel = new McpStatusMenuItem();
        mcpStatusSeparator = new ToolStripSeparator();
        mcpCheckMenuItem = new ToolStripMenuItem();
        mcpStartMenuItem = new ToolStripMenuItem();
        mcpStopMenuItem = new ToolStripMenuItem();
        mcpServerSeparatorBottom = new ToolStripSeparator();
        restartServerMenuItem = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        cancelTaskButton = new Button();
        cancelRunButton = new Button();
        connectionStatusLabel = new Label();
        tabs = new TabControl();
        tasksPage = new TabPage();
        agentsPage = new TabPage();
        sessionsPage = new TabPage();
        runsPage = new TabPage();
        statusPage = new TabPage();
        taskGrid = CreateGrid();
        agentGrid = CreateGrid();
        sessionGrid = CreateGrid();
        runGrid = CreateGrid();
        statusLayout = new TableLayoutPanel();
        serverValueLabel = new Label();
        itogurumaValueLabel = new Label();
        mcpValueLabel = new Label();
        sqliteValueLabel = new Label();
        queueValueLabel = new Label();
        queueNameLabel = new Label();
        refreshTimer = new System.Windows.Forms.Timer(components);
        SuspendLayout();
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        toolbar.Dock = DockStyle.Fill;
        toolbar.FlowDirection = FlowDirection.LeftToRight;
        toolbar.Padding = new Padding(6);
        refreshButton.AutoSize = true;
        refreshButton.Text = "更新";
        refreshButton.Click += RefreshButtonClick;
        settingsButton.AutoSize = true;
        settingsButton.Click += SettingsButtonClick;
        updateButton.AutoSize = true;
        updateButton.Click += UpdateButtonClick;
        trayMenu.Items.AddRange([openMenuItem, settingsMenuItem, restartServerMenuItem, mcpServerSeparatorTop, mcpServerMenuItem, mcpServerSeparatorBottom, exitMenuItem]);
        // WinFormsのKeyboardToolTipStateMachineが未処理例外を出すため、自動ツールチップは使いません。
        trayMenu.ShowItemToolTips = false;
        trayMenu.Opening += TrayMenuOpening;
        mcpServerMenuItem.DropDownItems.AddRange([mcpStatusLabel, mcpStatusSeparator, mcpCheckMenuItem, mcpStartMenuItem, mcpStopMenuItem]);
        mcpServerMenuItem.DropDown.ShowItemToolTips = false;
        mcpServerMenuItem.DropDownOpening += McpServerMenuDropDownOpening;
        mcpCheckMenuItem.Click += McpCheckMenuItemClick;
        mcpStartMenuItem.Click += McpStartMenuItemClick;
        mcpStopMenuItem.Click += McpStopMenuItemClick;
        openMenuItem.Click += OpenMenuItemClick;
        settingsMenuItem.Click += SettingsButtonClick;
        restartServerMenuItem.Visible = false;
        restartServerMenuItem.Click += RestartServerMenuItemClick;
        exitMenuItem.Click += ExitMenuItemClick;
        trayIcon.Text = "Hataori Monitor";
        trayIcon.ContextMenuStrip = trayMenu;
        trayIcon.DoubleClick += OpenMenuItemClick;
        cancelTaskButton.AutoSize = true;
        cancelTaskButton.Enabled = false;
        cancelTaskButton.Click += CancelTaskButtonClick;
        cancelRunButton.AutoSize = true;
        cancelRunButton.Enabled = false;
        cancelRunButton.Click += CancelRunButtonClick;
        connectionStatusLabel.AutoSize = true;
        connectionStatusLabel.Margin = new Padding(12, 8, 3, 3);
        connectionStatusLabel.Text = "未接続";
        toolbar.Controls.Add(refreshButton);
        toolbar.Controls.Add(cancelTaskButton);
        toolbar.Controls.Add(cancelRunButton);
        toolbar.Controls.Add(settingsButton);
        toolbar.Controls.Add(updateButton);
        toolbar.Controls.Add(connectionStatusLabel);
        tabs.Dock = DockStyle.Fill;
        tasksPage.Text = "Task";
        agentsPage.Text = "Agent";
        sessionsPage.Text = "Conversation / Session";
        runsPage.Text = "Agent Run";
        statusPage.Text = "状態";
        tasksPage.Controls.Add(taskGrid);
        agentsPage.Controls.Add(agentGrid);
        sessionsPage.Controls.Add(sessionGrid);
        runsPage.Controls.Add(runGrid);
        tabs.TabPages.AddRange([tasksPage, agentsPage, sessionsPage, runsPage, statusPage]);
        taskGrid.SelectionChanged += GridSelectionChanged;
        runGrid.SelectionChanged += GridSelectionChanged;
        statusLayout.ColumnCount = 2;
        statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statusLayout.Dock = DockStyle.Fill;
        statusLayout.Padding = new Padding(16);
        AddStatusRow("Hataori Server", serverValueLabel, 0);
        AddStatusRow("Itoguruma", itogurumaValueLabel, 1);
        AddStatusRow("MCP", mcpValueLabel, 2);
        AddStatusRow("SQLite", sqliteValueLabel, 3);
        AddStatusRow(queueNameLabel, "Queue件数", queueValueLabel, 4);
        statusPage.Controls.Add(statusLayout);
        rootLayout.Controls.Add(toolbar, 0, 0);
        rootLayout.Controls.Add(tabs, 0, 1);
        Controls.Add(rootLayout);
        MinimumSize = new Size(800, 500);
        Size = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hataori Monitor";
        refreshTimer.Interval = 3000;
        refreshTimer.Tick += RefreshTimerTick;
        ResumeLayout(false);
    }

    private static DataGridView CreateGrid()
    {
        return new DataGridView { AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill, ReadOnly = true, RowHeadersVisible = false, ShowCellToolTips = false };
    }

    private void AddStatusRow(string name, Label value, int row) => AddStatusRow(new Label(), name, value, row);

    private void AddStatusRow(Label nameLabel, string name, Label value, int row)
    {
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        nameLabel.AutoSize = true;
        nameLabel.Text = name;
        statusLayout.Controls.Add(nameLabel, 0, row);
        value.AutoSize = true;
        value.Text = "-";
        statusLayout.Controls.Add(value, 1, row);
    }
}
