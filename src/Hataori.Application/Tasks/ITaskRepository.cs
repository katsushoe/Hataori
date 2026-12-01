using Hataori.Core.Tasks;

namespace Hataori.Application.Tasks;

/// <summary>
/// Task集約の永続化境界です。
/// </summary>
public interface ITaskRepository
{
    Task InitializeAsync(CancellationToken cancellationToken);
    Task AddAsync(HataoriTask task, CancellationToken cancellationToken);
    Task<HataoriTask?> GetAsync(string taskId, CancellationToken cancellationToken);
    Task<IReadOnlyList<HataoriTask>> ListAsync(HataoriTaskStatus? status, string? agentId, CancellationToken cancellationToken);

    /// <summary>
    /// 実行中のTaskをすべてと、それ以外のTaskを最終活動の新しい順に最大<paramref name="recentLimit"/>件返します。
    /// Monitorが一定間隔で呼ぶため、全件を読まずにデータベース側で絞り込みます。
    /// </summary>
    Task<IReadOnlyList<HataoriTask>> ListActiveAndRecentAsync(int recentLimit, CancellationToken cancellationToken);
    Task UpdateAsync(HataoriTask task, string eventType, CancellationToken cancellationToken);
    Task UpdateAsync(HataoriTask task, string eventType, string? message, CancellationToken cancellationToken);
    Task<IReadOnlyList<TaskHistoryEntry>> GetHistoryAsync(string taskId, CancellationToken cancellationToken);
    Task AddRelationAsync(TaskRelation relation, CancellationToken cancellationToken);
    Task<IReadOnlyList<TaskRelation>> GetRelationsAsync(string taskId, CancellationToken cancellationToken);
}
