using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId);
        Task<Project?> GetProjectWithMembersAsync(int projectId);
        Task<Project?> GetProjectWithTasksAsync(int projectId);
        Task<Project?> GetProjectWithMembersAndTasksAsync(int projectId);
    }

}
