using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface IActivityLogService
    {
        Task LogActivityAsync(string userId, string action, string entityType, int? entityId, int? projectId);
        Task<IEnumerable<ActivityLog>> GetUserActivityAsync(string userId);
        Task<IEnumerable<ActivityLog>> GetProjectActivityAsync(int projectId);
        Task<ActivityLog?> GetActivityByIdAsync(int id);
    }
}
