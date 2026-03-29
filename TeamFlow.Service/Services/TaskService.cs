using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;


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
            task.Status = Core.Enums.ProjectTaskStatus.ToDo;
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

        public async Task UpdateTaskStatusAsync(int taskId, Core.Enums.ProjectTaskStatus status)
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
    }
}
