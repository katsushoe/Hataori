using Hataori.Application.Control;
using Microsoft.Extensions.Logging;
using Hataori.Application.Localization;

namespace Hataori.Monitor;

/// <summary>Hataoriの状態表示と安全なキャンセル操作を提供します。</summary>
public partial class MonitorForm : Form
{
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(5);
    private readonly string _pipeName;
    private readonly IMonitorControlClient _client;
    private readonly MonitorErrorHandler _errors;
    private readonly IMonitorDialogs _dialogs;
    private readonly Icon _windowIcon;
    private readonly Icon _notifyIcon;
    private readonly McpTrayIcons _trayIcons;
    private bool _refreshing;
    private int _consecutiveConnectionFailures;

    public MonitorForm(string pipeName, MonitorControlClient client, MonitorErrorHandler errors)
        : this(pipeName, client, errors, new WinFormsMonitorDialogs())
    {
    }

    internal MonitorForm(string pipeName, IMonitorControlClient client, MonitorErrorHandler errors, IMonitorDialogs dialogs)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pipeName);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(errors);
        ArgumentNullException.ThrowIfNull(dialogs);
        _pipeName = pipeName;
        _client = client;
        _errors = errors;
        _dialogs = dialogs;
        InitializeComponent();
        _windowIcon = MonitorIcon.Load(SystemInformation.IconSize);
        _notifyIcon = MonitorIcon.Load(SystemInformation.SmallIconSize);
        Icon = _windowIcon;
        _trayIcons = new McpTrayIcons(_notifyIcon);
        trayIcon.Icon = _notifyIcon;
        ApplyLocalizedText();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        trayIcon.Visible = true;
        if (_startInTray || _settings.StartMinimized) HideToTray();
        await RefreshSnapshotAsync().ConfigureAwait(true);
        if (IsDisposed) return;
        refreshTimer.Start();
        if (_settings.AutoUpdate && !_skipUpdate) await CheckForUpdateAsync(manual: false).ConfigureAwait(true);
    }

    private async void RefreshTimerTick(object? sender, EventArgs e)
    {
        await RefreshSnapshotAsync().ConfigureAwait(true);
        // トレイアイコンのランプを最新に保つため、表示の更新と同じ間隔でMCPサーバーの状態も確認する。
        await RefreshMcpStatusAsync().ConfigureAwait(true);
    }

    private async void RefreshButtonClick(object? sender, EventArgs e) => await RefreshSnapshotAsync().ConfigureAwait(true);

    internal async Task RefreshSnapshotAsync()
    {
        if (_refreshing)
        {
            return;
        }

        if (IsServerIntentionallyDown)
        {
            // MCPサーバーメニューで停止中・起動停止の実行中は、接続できないのが正常なので取得もエラー記録もしない。
            if (!_serverBusy)
            {
                connectionStatusLabel.Text = DisplayLanguage.Text(
                    "Serverは停止中です。トレイの「MCPサーバー」から起動できます。",
                    "Server is stopped. Start it from the tray's MCP server menu.");
            }

            return;
        }
        _refreshing = true;
        try
        {
            var snapshot = await _client.GetSnapshotAsync(_pipeName, RequestTimeout, _lifetime.Token).ConfigureAwait(true);
            if (IsDisposed) return;
            Rebind(taskGrid, "TaskId", snapshot.Tasks.Select(task => new { task.TaskId, task.WorkspaceId, task.TaskName, task.AgentId, task.ProgressPercent, task.CurrentWork, task.LastActivityAtUtc, task.ConversationId, task.Status }).ToArray());
            agentGrid.DataSource = snapshot.Agents.ToArray();
            sessionGrid.DataSource = snapshot.Sessions.Select(session => new { session.ConversationId, session.AgentId, session.NativeSessionId, session.Status, session.LastUsedAtUtc }).ToArray();
            Rebind(runGrid, "RunId", snapshot.Runs.Select(run => new { run.RunId, run.WorkspaceId, run.AgentId, run.ConversationId, run.Status, run.QueuedAtUtc, run.StartedAtUtc, run.EndedAtUtc, run.Error }).ToArray());
            queueValueLabel.Text = snapshot.QueueCount.ToString(System.Globalization.CultureInfo.CurrentCulture);
            serverValueLabel.Text = snapshot.System.Server;
            itogurumaValueLabel.Text = snapshot.System.Itoguruma;
            mcpValueLabel.Text = snapshot.System.Mcp;
            sqliteValueLabel.Text = snapshot.System.Sqlite;
            connectionStatusLabel.Text = DisplayLanguage.Text($"接続中: {_pipeName} / {DateTimeOffset.Now:T}", $"Connected: {_pipeName} / {DateTimeOffset.Now:T}");
            if (_consecutiveConnectionFailures > 0)
            {
                _errors.Info($"[Monitor] Server connection recovered after {_consecutiveConnectionFailures} consecutive failure(s)");
                _consecutiveConnectionFailures = 0;
            }
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { }
        catch (Exception exception)
        {
            var transient = exception is IOException or TimeoutException or UnauthorizedAccessException;
            connectionStatusLabel.Text = transient
                ? DisplayLanguage.Text($"接続エラー: {exception.Message}", $"Connection error: {exception.Message}")
                : DisplayLanguage.Text("表示データの取得に失敗しました。詳細はログを確認してください。", "Failed to retrieve display data. Check the log for details.");
            if (transient)
            {
                ReportConnectionFailure(exception);
            }
            else
            {
                _errors.Report(exception, this, DisplayLanguage.Text("表示データを読み込めませんでした。Monitorを再起動し、解消しない場合はログを管理者へ共有してください。", "Could not load display data. Restart Monitor and share the log with an administrator if the problem continues."), showDialog: true);
            }
        }
        finally
        {
            _refreshing = false;
            // 更新中はキャンセル操作を無効にしているため、更新が終わった後に選択行で可否を判定し直す。
            if (!IsDisposed) UpdateActionButtons();
        }
    }

    /// <summary>
    /// 接続の一時的な失敗を記録します。PCが高負荷のときの単発の遅れは警告にとどめ、
    /// <see cref="ConnectionFailureErrorThreshold"/>回続いた時点で1回だけエラーとして記録します。
    /// その後は回復するまで記録しないため、Serverが長く止まっていてもログが増え続けません。
    /// </summary>
    private void ReportConnectionFailure(Exception exception)
    {
        _consecutiveConnectionFailures++;
        if (_consecutiveConnectionFailures < ConnectionFailureErrorThreshold)
        {
            _errors.Warn($"[Monitor] Server connection failed ({_consecutiveConnectionFailures}/{ConnectionFailureErrorThreshold})", exception);
        }
        else if (_consecutiveConnectionFailures == ConnectionFailureErrorThreshold)
        {
            _errors.Report(exception, this, DisplayLanguage.Text("Serverへ接続できませんでした。Serverが起動しているか確認してください。", "Could not connect to Server. Verify that Server is running."), showDialog: false);
        }
    }

    /// <summary>接続の失敗が何回続いたらエラーとして記録するかを示します。</summary>
    internal const int ConnectionFailureErrorThreshold = 3;

    /// <summary>現在続いている接続の失敗回数です（テスト用）。</summary>
    internal int ConsecutiveConnectionFailures => _consecutiveConnectionFailures;

    /// <summary>
    /// 一覧を新しいデータで置き換え、選択していた行（キー列の値で特定）とスクロール位置を保ちます。
    /// 選択していた行がなくなった場合は既定の選択（先頭行）になります。
    /// </summary>
    private static void Rebind(DataGridView grid, string keyProperty, object[] rows)
    {
        var selectedKey = TryGetSelectedValue(grid, keyProperty, out var key) ? key : null;
        var column = grid.CurrentCell?.ColumnIndex ?? 0;
        var firstVisible = grid.Rows.Count > 0 ? grid.FirstDisplayedScrollingRowIndex : -1;
        grid.DataSource = rows;
        if (grid.Rows.Count == 0) return;
        if (selectedKey is not null)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                var value = row.DataBoundItem?.GetType().GetProperty(keyProperty)?.GetValue(row.DataBoundItem)?.ToString();
                if (!string.Equals(value, selectedKey, StringComparison.Ordinal)) continue;
                grid.CurrentCell = row.Cells[Math.Min(column, row.Cells.Count - 1)];
                break;
            }
        }

        // 選択していた行がなくなった場合は、表示状態に関係なく先頭行を選ぶ。
        if (grid.CurrentCell is null && grid.Rows[0].Cells.Count > 0) grid.CurrentCell = grid.Rows[0].Cells[0];

        // 選択の復元で表示位置が動かないよう、最後に元のスクロール位置へ戻す。
        if (firstVisible >= 0)
        {
            try { grid.FirstDisplayedScrollingRowIndex = Math.Min(firstVisible, grid.Rows.Count - 1); }
            catch (InvalidOperationException) { }
        }
    }

    private void GridSelectionChanged(object? sender, EventArgs e) => UpdateActionButtons();

    internal void UpdateActionButtons()
    {
        cancelTaskButton.Enabled = !_refreshing && TryGetSelectedValue(taskGrid, "Status", out var taskStatus)
            && string.Equals(taskStatus, "active", StringComparison.OrdinalIgnoreCase);
        cancelRunButton.Enabled = !_refreshing && TryGetSelectedValue(runGrid, "Status", out var runStatus)
            && IsCancellableRunStatus(runStatus);
    }

    private async void CancelTaskButtonClick(object? sender, EventArgs e) => await ConfirmAndCancelTaskAsync().ConfigureAwait(true);

    internal async Task ConfirmAndCancelTaskAsync()
    {
        if (!TryGetSelectedValue(taskGrid, "TaskId", out var taskId) || !ConfirmCancel("Task", taskId))
        {
            return;
        }

        await CancelTaskAsync(taskId).ConfigureAwait(true);
    }

    private async void CancelRunButtonClick(object? sender, EventArgs e) => await ConfirmAndCancelRunAsync().ConfigureAwait(true);

    internal async Task ConfirmAndCancelRunAsync()
    {
        if (!TryGetSelectedValue(runGrid, "RunId", out var runId) || !ConfirmCancel("Agent Run", runId))
        {
            return;
        }

        await CancelRunAsync(runId).ConfigureAwait(true);
    }

    internal Task CancelTaskAsync(string taskId) => ExecuteCancelAsync(() => _client.CancelTaskAsync(_pipeName, taskId, RequestTimeout, CancellationToken.None));

    internal Task CancelRunAsync(string runId) => ExecuteCancelAsync(() => _client.CancelRunAsync(_pipeName, runId, RequestTimeout, CancellationToken.None));

    private async Task ExecuteCancelAsync(Func<Task<ControlResponse>> operation)
    {
        cancelTaskButton.Enabled = false;
        cancelRunButton.Enabled = false;
        try
        {
            var response = await operation().ConfigureAwait(true);
            if (!response.Success)
            {
                _dialogs.ShowCancellationFailure(this, DisplayLanguage.Text($"キャンセルできませんでした: {response.Status}", $"Cancellation failed: {response.Status}"), Text);
            }

            await RefreshSnapshotAsync().ConfigureAwait(true);
        }
        catch (Exception exception)
        {
            _errors.Report(exception, this, DisplayLanguage.Text("キャンセル操作に失敗しました。詳細はログを確認してください。", "Cancellation failed. Check the log for details."), showDialog: true);
        }
        finally
        {
            UpdateActionButtons();
        }
    }

    private bool ConfirmCancel(string targetType, string targetId) => _dialogs.ConfirmCancel(
        this,
        DisplayLanguage.Text($"{targetType} '{targetId}' をキャンセルしますか？", $"Cancel {targetType} '{targetId}'?"),
        Text);

    internal ContextMenuStrip TrayMenu => trayMenu;
    internal DataGridView TaskGrid => taskGrid;
    internal DataGridView AgentGrid => agentGrid;
    internal DataGridView SessionGrid => sessionGrid;
    internal DataGridView RunGrid => runGrid;
    internal Button CancelTaskButton => cancelTaskButton;
    internal Button CancelRunButton => cancelRunButton;
    internal Button RefreshButton => refreshButton;
    internal string QueueValue => queueValueLabel.Text;
    internal string ServerValue => serverValueLabel.Text;
    internal string ConnectionStatus => connectionStatusLabel.Text;

    private static bool TryGetSelectedValue(DataGridView grid, string propertyName, out string value)
    {
        value = string.Empty;
        if (grid.CurrentRow?.DataBoundItem is null)
        {
            return false;
        }

        value = grid.CurrentRow.DataBoundItem.GetType().GetProperty(propertyName)?.GetValue(grid.CurrentRow.DataBoundItem)?.ToString() ?? string.Empty;
        return value.Length > 0;
    }

    private static bool IsCancellableRunStatus(string status) =>
        string.Equals(status, "queued", StringComparison.OrdinalIgnoreCase)
        || string.Equals(status, "starting", StringComparison.OrdinalIgnoreCase)
        || string.Equals(status, "running", StringComparison.OrdinalIgnoreCase);

    private void ApplyLocalizedText()
    {
        refreshButton.Text = DisplayLanguage.Text("更新", "Refresh");
        cancelTaskButton.Text = DisplayLanguage.Text("Taskをキャンセル", "Cancel Task");
        cancelRunButton.Text = DisplayLanguage.Text("Agent Runを停止", "Cancel Agent Run");
        connectionStatusLabel.Text = DisplayLanguage.Text("未接続", "Not connected");
        tasksPage.Text = DisplayLanguage.Text("タスク", "Tasks");
        agentsPage.Text = DisplayLanguage.Text("エージェント", "Agents");
        sessionsPage.Text = DisplayLanguage.Text("会話／セッション", "Conversations / Sessions");
        runsPage.Text = DisplayLanguage.Text("Agent実行", "Agent Runs");
        statusPage.Text = DisplayLanguage.Text("状態", "Status");
        queueNameLabel.Text = DisplayLanguage.Text("キュー件数", "Queue count");
        ApplyLifecycleText();
    }
}
