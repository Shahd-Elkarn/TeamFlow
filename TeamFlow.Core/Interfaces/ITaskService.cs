using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(int projectId);
        Task<ProjectTask?> GetTaskDetailsAsync(int taskId);
        Task CreateTaskAsync(ProjectTask task);
        Task UpdateTaskAsync(ProjectTask task);
        Task DeleteTaskAsync(int taskId);
        Task UpdateTaskStatusAsync(int taskId, Enums.ProjectTaskStatus status);
        Task AssignTaskAsync(int taskId, string userId);
        Task<IEnumerable<ProjectTask>> GetTasksByUserIdAsync(string userId);
        Task<IEnumerable<ProjectTask>> GetUserTasksAsync(string userId);
        Task<bool> CanUserEditTaskAsync(int taskId, string userId, string userRole, Enums.MemberRole memberRole);
        Task<bool> CanUserDeleteTaskAsync(int taskId, string userId, string userRole, Enums.MemberRole memberRole);
    }
}
