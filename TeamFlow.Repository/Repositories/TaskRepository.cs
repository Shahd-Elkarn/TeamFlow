using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.Repository.Data;

namespace TeamFlow.Repository.Repositories
{
    public class TaskRepository : GenericRepository<ProjectTask>, ITaskRepository
    {
        public TaskRepository(TeamFlowDbContext context) : base(context) { }

        public async Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId)
            => await _context.ProjectTasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.AssignedTo)
                .ToListAsync();

        public async Task<IEnumerable<ProjectTask>> GetTasksByAssignedUserAsync(string userId)
     => await _context.ProjectTasks
         .Where(t => t.AssignedToId == userId)
         .Include(t => t.Project)
         .OrderBy(t => t.DueDate)
         .ToListAsync();

        public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
            => await _context.ProjectTasks
                .Where(t => t.DueDate < DateTime.UtcNow
                         && t.Status != Core.Enums.ProjectTaskStatus.Done)
                .ToListAsync();
        

        public async Task<IEnumerable<ProjectTask>> GetTasksByUserIdAsync(string userId)
        {
            return await _context.ProjectTasks
                .Where(t => t.AssignedToId == userId)
                .ToListAsync();
        }
    }
}
