using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;

namespace TeamFlow.Service.Services
{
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

        public async Task<IEnumerable<ActivityLog>> GetUserActivityAsync(string userId)
        {
            try
            {
                var activities = await _logRepository.GetAllAsync();
                return activities.Where(a => a.UserId == userId).OrderByDescending(a => a.CreatedAt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ACTIVITY LOG ERROR]: {ex.Message}");
                return Enumerable.Empty<ActivityLog>();
            }
        }

        public async Task<IEnumerable<ActivityLog>> GetProjectActivityAsync(int projectId)
        {
            try
            {
                var activities = await _logRepository.GetAllAsync();
                return activities.Where(a => a.ProjectId == projectId).OrderByDescending(a => a.CreatedAt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ACTIVITY LOG ERROR]: {ex.Message}");
                return Enumerable.Empty<ActivityLog>();
            }
        }

        public async Task<ActivityLog?> GetActivityByIdAsync(int id)
        {
            try
            {
                return await _logRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ACTIVITY LOG ERROR]: {ex.Message}");
                return null;
            }
        }
    }
}
