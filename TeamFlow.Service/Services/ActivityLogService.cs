using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace TeamFlow.Service.Services
{
    public interface IActivityLogService
    {
        Task LogActivityAsync(string userId, string action, string entityType, int? entityId, int? projectId);
    }

    public class ActivityLogService : IActivityLogService
    {
        private readonly IGenericRepository<ActivityLog> _logRepository;

        public ActivityLogService(IGenericRepository<ActivityLog> logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task LogActivityAsync(string userId, string action, string entityType, int? entityId, int? projectId)
        {
            try
            {
                var log = new ActivityLog
                {
                    UserId = userId,
                    Action = action,
                    EntityType = entityType,
                    EntityId = entityId,
                    ProjectId = projectId,
                    CreatedAt = DateTime.UtcNow
                };

                await _logRepository.AddAsync(log);
                await _logRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ACTIVITY LOG ERROR]: {ex.Message}");
                // Don't throw - logging failures shouldn't break the app
            }
        }
    }
}
