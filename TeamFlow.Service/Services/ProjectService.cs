using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;

namespace TeamFlow.Service.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepo;

        public ProjectService(IProjectRepository projectRepo)
            => _projectRepo = projectRepo;

        public Task<IEnumerable<Project>> GetUserProjectsAsync(string userId)
            => _projectRepo.GetProjectsByUserIdAsync(userId);

        public Task<Project?> GetProjectDetailsAsync(int projectId)
            => _projectRepo.GetProjectWithMembersAsync(projectId);

        public Task<Project?> GetProjectDetailsWithTasksAsync(int projectId)
            => _projectRepo.GetProjectWithMembersAndTasksAsync(projectId);

        public async Task CreateProjectAsync(Project project, string creatorId)
        {
            project.CreatedAt = DateTime.UtcNow;
            project.Status = ProjectStatus.Active;
            project.Members.Add(new ProjectMember
            {
                UserId = creatorId,
                Role = MemberRole.Admin
            });
            await _projectRepo.AddAsync(project);
            await _projectRepo.SaveChangesAsync();
        }

        public async Task UpdateProjectAsync(Project project)
        {
            _projectRepo.Update(project);
            await _projectRepo.SaveChangesAsync();
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            var project = await _projectRepo.GetByIdAsync(projectId);
            if (project is null) return;
            _projectRepo.Delete(project);
            await _projectRepo.SaveChangesAsync();
        }
        
        public async Task<bool> IsUserMemberAsync(int projectId, string userId)
        {
            var project = await _projectRepo.GetProjectWithMembersAsync(projectId);
            if (project is null) return false;
            return project.Members.Any(m => m.UserId == userId);
        }

        public Task<Project?> GetProjectByIdAsync(int projectId)
            => _projectRepo.GetProjectWithMembersAsync(projectId);

        public async Task AddMemberAsync(int projectId, string userId, MemberRole role)
        {
            var project = await _projectRepo.GetProjectWithMembersAsync(projectId);
            if (project is null) return;
            if (project.Members.Any(m => m.UserId == userId)) return;
            project.Members.Add(new ProjectMember { UserId = userId, Role = role, ProjectId = projectId });
            await _projectRepo.SaveChangesAsync();
        }

        public async Task RemoveMemberAsync(int projectId, string userId)
        {
            var project = await _projectRepo.GetProjectWithMembersAsync(projectId);
            if (project is null) return;
            var member = project.Members.FirstOrDefault(m => m.UserId == userId);
            if (member is not null) project.Members.Remove(member);
            await _projectRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProjectMember>> GetProjectMembersAsync(int projectId)
        {
            var project = await _projectRepo.GetProjectWithMembersAsync(projectId);
            if (project == null) return Enumerable.Empty<ProjectMember>();

            return project.Members;
        }

        public async Task<MemberRole?> GetUserRoleInProjectAsync(int projectId, string userId)
        {
            var project = await _projectRepo.GetProjectWithMembersAsync(projectId);
            if (project == null) return null;
            
            var member = project.Members.FirstOrDefault(m => m.UserId == userId);
            return member?.Role;
        }

        public async Task<bool> IsUserAdminInProjectAsync(int projectId, string userId)
        {
            var role = await GetUserRoleInProjectAsync(projectId, userId);
            return role == MemberRole.Admin;
        }

        public async Task<bool> IsUserProjectManagerInProjectAsync(int projectId, string userId)
        {
            var role = await GetUserRoleInProjectAsync(projectId, userId);
            return role == MemberRole.Admin || role == MemberRole.ProjectManager;
        }
    }
}
