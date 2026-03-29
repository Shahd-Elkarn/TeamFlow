using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface ITaskRepository : IGenericRepository<ProjectTask>
    {

        Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId);
        Task<IEnumerable<ProjectTask>> GetTasksByAssignedUserAsync(string userId);
        Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync();
        Task<IEnumerable<ProjectTask>> GetTasksByUserIdAsync(string userId);
    }

}
