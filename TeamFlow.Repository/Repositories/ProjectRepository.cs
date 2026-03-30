using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Models;
using TeamFlow.Repository.Data;
using TeamFlow.Core.Interfaces;

namespace TeamFlow.Repository.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(TeamFlowDbContext context) : base(context) { }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId)
            => await _context.Projects
                .Where(p => p.Members.Any(m => m.UserId == userId))
                .Include(p => p.Members).ToListAsync();

        public async Task<Project?> GetProjectWithMembersAsync(int projectId)
            => await _context.Projects
                .Include(p => p.Members)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(p => p.Id == projectId);

        public async Task<Project?> GetProjectWithTasksAsync(int projectId)
            => await _context.Projects
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.AssignedTo)
                .FirstOrDefaultAsync(p => p.Id == projectId);

        public async Task<Project?> GetProjectWithMembersAndTasksAsync(int projectId)
            => await _context.Projects
                .Include(p => p.Members)
                    .ThenInclude(m => m.User)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.AssignedTo)
                .FirstOrDefaultAsync(p => p.Id == projectId);

    }
}
