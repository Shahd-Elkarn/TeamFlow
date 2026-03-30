using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.Core.Enums;

namespace TeamFlow.Service.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepo;
        private readonly INotificationService _notifService;

        public TaskService(ITaskRepository taskRepo, INotificationService notifService)
        {
            _taskRepo = taskRepo;
            _notifService = notifService;
        }

        public Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(int projectId)
            => _taskRepo.GetTasksByProjectIdAsync(projectId);

        public Task<ProjectTask?> GetTaskDetailsAsync(int taskId)
            => _taskRepo.GetByIdAsync(taskId);

        public async Task CreateTaskAsync(ProjectTask task)
        {
            task.CreatedAt = DateTime.UtcNow;
            task.Status = ProjectTaskStatus.ToDo;
            await _taskRepo.AddAsync(task);
            await _taskRepo.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(ProjectTask task)
        {
            _taskRepo.Update(task);
            await _taskRepo.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task is null) return;
            _taskRepo.Delete(task);
            await _taskRepo.SaveChangesAsync();
        }

        public async Task UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status)
        {
            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task is null) return;
            task.Status = status;
            _taskRepo.Update(task);
            await _taskRepo.SaveChangesAsync();
        }

        public async Task AssignTaskAsync(int taskId, string userId)
        {
            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task is null) return;
            task.AssignedToId = userId;
            _taskRepo.Update(task);
            await _taskRepo.SaveChangesAsync();
            await _notifService.CreateNotificationAsync(new Notification
            {
                UserId = userId,
                Message = $"You have been assigned the task: {task.Title}",
                TaskId = taskId
            });

        }
        
        public Task<IEnumerable<ProjectTask>> GetTasksByUserIdAsync(string userId)
            => _taskRepo.GetTasksByAssignedUserAsync(userId);

        public Task<IEnumerable<ProjectTask>> GetUserTasksAsync(string userId)
            => _taskRepo.GetTasksByUserIdAsync(userId);

        public async Task<bool> CanUserEditTaskAsync(int taskId, string userId, string userRole, MemberRole memberRole)
        {
            // Admin يقدر يعدّل أي مهمة
            if (userRole == "Admin")
                return true;

            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task is null)
                return false;

            // ProjectManager يقدر يعدّل أي مهمة في المشروع
            if (memberRole == MemberRole.Admin || memberRole == MemberRole.ProjectManager)
                return true;

            // Member يقدر يعدّل المهام المعينة له بس
            if (memberRole == MemberRole.Member && task.AssignedToId == userId)
                return true;

            return false;
        }

        public async Task<bool> CanUserDeleteTaskAsync(int taskId, string userId, string userRole, MemberRole memberRole)
        {
            // Admin يقدر يحذف أي مهمة
            if (userRole == "Admin")
                return true;

            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task is null)
                return false;

            // ProjectManager يقدر يحذف أي مهمة في المشروع
            if (memberRole == MemberRole.Admin || memberRole == MemberRole.ProjectManager)
                return true;

            // Member لا يقدر يحذف المهام
            return false;
        }
    }
}
