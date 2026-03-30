using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetUserProjectsAsync(string userId);
        Task<Project?> GetProjectDetailsAsync(int projectId);
        Task CreateProjectAsync(Project project, string creatorId);
        Task UpdateProjectAsync(Project project);
        Task DeleteProjectAsync(int projectId);
        Task AddMemberAsync(int projectId, string userId, MemberRole role);
        Task RemoveMemberAsync(int projectId, string userId);

        Task<bool> IsUserMemberAsync(int projectId, string userId);
        Task<Project?> GetProjectByIdAsync(int projectId);
        Task<IEnumerable<ProjectMember>> GetProjectMembersAsync(int projectId);
        Task<MemberRole?> GetUserRoleInProjectAsync(int projectId, string userId);
        Task<bool> IsUserAdminInProjectAsync(int projectId, string userId);
        Task<bool> IsUserProjectManagerInProjectAsync(int projectId, string userId);
        Task<Project?> GetProjectDetailsWithTasksAsync(int projectId);
    }
}
