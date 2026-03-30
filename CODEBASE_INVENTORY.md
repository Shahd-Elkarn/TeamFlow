# TeamFlow MVC - Comprehensive Codebase Inventory

**Date**: March 30, 2026  
**Project**: Team collaboration and project management system  
**Framework**: ASP.NET Core MVC with .NET 10.0  
**Architecture**: Layered (MVC + Service + Repository)

---

## 1. CONTROLLERS AND ACTION METHODS

### Implementation Status: **PARTIAL** ✓

#### 1.1 **AccountController** - Authentication/Authorization
**File**: [TeamFlow.MVC/Controllers/AccountController.cs](TeamFlow.MVC/Controllers/AccountController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Register` | GET | `/Account/Register` | [AllowAnonymous] | User registration form |
| `Register` | POST | `/Account/Register` | [AllowAnonymous] | Process new user registration with validation |
| `Login` | GET | `/Account/Login` | [AllowAnonymous] | Login form with return URL support |
| `Login` | POST | `/Account/Login` | [AllowAnonymous] | Authenticate user with email/password |
| `Logout` | POST | `/Account/Logout` | [Authorize] | Sign out user and clear session |
| `AccessDenied` | GET | `/Account/AccessDenied` | [AllowAnonymous] | Error page for forbidden access |
| `SignInWithClaimsAsync` | Private | N/A | N/A | Helper method to create claims-based identity |

**Key Features**:
- Email + password authentication with role-based claims
- Automatic default "Member" role assignment on registration
- Avatar URL support
- ModelState validation with detailed error messages
- Unique email/username checks
- Persistent login with configurable expiration (7 days)

**Validation Rules**:
- Password: minimum 6 characters, requires digit, no special chars required
- Email: EmailAddress validation
- Username: 3-50 characters

---

#### 1.2 **HomeController** - Dashboard
**File**: [TeamFlow.MVC/Controllers/HomeController.cs](TeamFlow.MVC/Controllers/HomeController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Home/Index` | [Authorize] | Main dashboard with workspace overview |

**Dashboard Data**:
- User projects count + weekly new projects
- User tasks count by status (ToDo, InProgress, Done)
- Task completion percentage
- Focus percentage (InProgress / Active Tasks)
- Bar chart data (task status distribution)
- Team members across projects
- Recent projects with tasks
- Activity timeline

**Status Calculation Logic**:
- `todoCount`, `inProgressCount`, `doneCount` aggregated from user's assigned tasks
- Chart axes: Max bar = 90% (responsive sizing)
- Completion rate: (done / total) × 100

---

#### 1.3 **ProjectsController** - Project Management
**File**: [TeamFlow.MVC/Controllers/ProjectsController.cs](TeamFlow.MVC/Controllers/ProjectsController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Projects/Index` | [Authorize] | List all user projects |
| `Create` | GET | `/Projects/Create` | [Authorize(Roles="Admin,ProjectManager")] | Project creation form |
| `Create` | POST | `/Projects/Create` | [Authorize(Roles="Admin,ProjectManager")] | Save new project |
| `Details` | GET | `/Projects/Details/{id}` | [Authorize] | Project detail page with members |
| `Edit` | GET | `/Projects/Edit/{id}` | [Authorize] | Project edit form (Admin only) |
| `Edit` | POST | `/Projects/Edit/{id}` | [Authorize] | Update project properties |
| `Delete` | POST | `/Projects/Delete/{id}` | [Authorize(Roles="Admin")] | Remove project (Admin/Creator only) |
| `AddMember` | POST | `/Projects/AddMember` | [Authorize] | Invite user to project |
| `RemoveMember` | POST | `/Projects/RemoveMember` | [Authorize] | Remove project member |
| `Kanban` | GET | `/Projects/Kanban/{id}` | [Authorize] | **REDIRECTS** to TaskController.Kanban |

**Project Properties**:
- Name, Description, StartDate, EndDate
- Status: Active, OnHold, Completed, Cancelled
- Members with project roles (Admin, ProjectManager, Member)

**Access Control**:
- Creator = Project Admin automatically
- Only members can view project details
- Only Admin/Creator can edit
- Role-based member permissions

---

#### 1.4 **TaskController** - Task Management
**File**: [TeamFlow.MVC/Controllers/TaskController.cs](TeamFlow.MVC/Controllers/TaskController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Task/Index` | [Authorize] | List user's assigned tasks |
| `Kanban` | GET | `/Task/Kanban?projectId={id}` | [Authorize] | Kanban board view (4 columns) |
| `Create` | GET | `/Task/Create?projectId={id}` | [Authorize] | Task creation form |
| `Create` | POST | `/Task/Create` | [Authorize] | Create task with SignalR notifications |
| `Edit` | GET | `/Task/Edit/{id}` | [Authorize] | Edit task form |
| `Edit` | POST | `/Task/Edit` | [Authorize] | Update task details |
| `Delete` | POST | `/Task/Delete/{id}` | [Authorize] | Delete task (with permission check) |
| `UpdateStatus` | PATCH | `/Task/UpdateStatus/{id}` | [Authorize] | Drag-drop status update via AJAX |
| `Assign` | POST | `/Task/Assign` | [Authorize] | Assign task to team member |

**Kanban Status Columns**:
1. **ToDo** - New/unstarted tasks
2. **InProgress** - Work in progress
3. **InReview** - Awaiting review/approval
4. **Done** - Completed tasks

**Task Properties**:
- Title, Description, Priority (Low/Medium/High/Critical)
- Status, DueDate, AssignedTo
- ProjectId, CreatedById, CreatedAt

**Permission Rules**:
- **Admin role**: Can edit/delete any task
- **ProjectManager**: Can edit/delete any task in project
- **Member**: Can only edit assigned tasks (cannot delete)

**SignalR Notifications**:
- Task assignment triggers `ReceiveNotification` to assigned user
- Task creation broadcasts `TaskAdded` to project group

---

#### 1.5 **AdminController** - System Administration
**File**: [TeamFlow.MVC/Controllers/AdminController.cs](TeamFlow.MVC/Controllers/AdminController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Users` | GET | `/Admin/Users?searchEmail={term}` | [Authorize(Roles="Admin")] | List all users with role management |
| `EditUserRole` | GET | `/Admin/EditUserRole/{userId}` | [Authorize(Roles="Admin")] | User role edit form |
| `UpdateUserRole` | POST | `/Admin/UpdateUserRole` | [Authorize(Roles="Admin")] | Update user roles |

**Features**:
- Search users by email or full name
- Display current roles per user
- Bulk role assignment/removal
- Prevent self-role modification during signup

---

#### 1.6 **TeamController** - Team Collaboration
**File**: [TeamFlow.MVC/Controllers/TeamController.cs](TeamFlow.MVC/Controllers/TeamController.cs)  
**Status**: **PARTIAL** (Email invitation not implemented)

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Team/Index?page={n}` | [Authorize] | List all team members with pagination |
| `InviteMember` | POST | `/Team/InviteMember` | [Authorize] | Invite member by email (**INCOMPLETE**) |

**Team Member Display**:
- FullName, Email, AvatarUrl
- System Role (from Identity)
- Project Count
- Last Active timestamp
- Pagination: 10 members per page

**Gap**: Email invitation service is commented out - needs implementation

---

#### 1.7 **AnalyticsController** - Insights and Reporting
**File**: [TeamFlow.MVC/Controllers/AnalyticsController.cs](TeamFlow.MVC/Controllers/AnalyticsController.cs)  
**Status**: **COMPLETE**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Analytics/Index` | [Authorize(Roles="Admin,ProjectManager")] | Analytics dashboard with metrics |

**Metrics Calculated**:
- Task status summary (ToDo, InProgress, InReview, Done)
- On-time completion rate: (completedOnTime / done) × 100
- Completed this month count
- Project performance table with:
  - Progress percentage
  - Risk indicator (< 80% progress with < 7 days remaining)
  - Days remaining / overdue
  - Project initials badge
  - Status indicator

---

#### 1.8 **SettingsController** - Application Settings
**File**: [TeamFlow.MVC/Controllers/SettingsController.cs](TeamFlow.MVC/Controllers/SettingsController.cs)  
**Status**: **MINIMAL**

| Action | HTTP Method | Route | Authorization | Purpose |
|--------|------------|-------|---------------|---------|
| `Index` | GET | `/Settings` | Public | Settings page placeholder |

**Status**: Stub implementation. No actual settings functionality yet.

---

### Summary: Controllers

| Functionality | Status | Completeness |
|--------------|--------|--------------|
| Authentication/Authorization | Complete | 100% |
| Project Management | Complete | 100% |
| Task Management (CRUD) | Complete | 100% |
| Task Kanban View | Complete | 100% |
| Team Management | Partial | 85% (email invite missing) |
| Admin Panel | Complete | 100% |
| Analytics/Reporting | Complete | 100% |
| Settings | Stub | 5% |

**Total API Endpoints**: 28+ action methods identified

---

## 2. MODELS AND RELATIONSHIPS

### Implementation Status: **COMPLETE** ✓

#### 2.1 **Core Models** (Layer: `TeamFlow.Core`)
**Location**: [TeamFlow.Core/Models/](TeamFlow.Core/Models/)

---

##### **ApplicationUser** (extends IdentityUser)
**File**: [ApplicationUser.cs](TeamFlow.Core/Models/ApplicationUser.cs)
```
ApplicationUser
├── Id (string) - Primary Key [IdentityUser]
├── Email (string) - [IdentityUser]
├── UserName (string) - [IdentityUser]
├── FullName (string) - Custom
├── AvatarUrl (string, nullable)
├── IsOnline (bool) - Real-time status
├── LastSeen (DateTime, nullable) - Activity tracking
├── CreatedAt (DateTime) - Account creation
│
├─► ProjectMembers (Collection) - Projects user belongs to
├─► AssignedTasks (Collection) - Tasks assigned to user
├─► Notifications (Collection) - User's notifications
└─► ActivityLogs (Collection) - User's action history
```

**Properties**: 15+ (with inherited Identity fields)

---

##### **Project**
**File**: [Project.cs](TeamFlow.Core/Models/Project.cs)
```
Project
├── Id (int) - Primary Key
├── Name (string, required)
├── Description (string, nullable)
├── StartDate (DateTime)
├── EndDate (DateTime)
├── Status (ProjectStatus enum) - Active|OnHold|Completed|Cancelled
├── CreatedAt (DateTime) - defaults to UtcNow
├── CreatedById (string) - Foreign Key to ApplicationUser
│
├─► CreatedBy (ApplicationUser) - Navigation: 1:Many
├─► Members (Collection<ProjectMember>) - Team members in project
├─► Tasks (Collection<ProjectTask>) - Project tasks
└─► ActivityLogs (Collection<ActivityLog>) - Project history
```

**Validation**: Name required, dates must be valid range

---

##### **ProjectMember**
**File**: [ProjectMember.cs](TeamFlow.Core/Models/ProjectMember.cs)
```
ProjectMember (Join Table)
├── Id (int)
├── JoinedAt (DateTime) - defaults to UtcNow
├── Role (MemberRole enum) - Admin|ProjectManager|Member
├── ProjectId (int) - Foreign Key
├── UserId (string) - Foreign Key to ApplicationUser
│
├─► Project (Project) - Navigation: Many:1
└─► User (ApplicationUser) - Navigation: Many:1
```

**Purpose**: Many-to-Many relationship between Users and Projects with role assignment

---

##### **ProjectTask**
**File**: [ProjectTask.cs](TeamFlow.Core/Models/ProjectTask.cs)
```
ProjectTask
├── Id (int)
├── Title (string, required)
├── Description (string, nullable)
├── Status (ProjectTaskStatus enum) - ToDo|InProgress|InReview|Done
├── Priority (TaskPriority enum) - Low|Medium|High|Critical
├── DueDate (DateTime, nullable)
├── CreatedAt (DateTime) - defaults to UtcNow
├── ProjectId (int) - Foreign Key to Project
├── CreatedById (string) - Foreign Key: who created task
├── AssignedToId (string, nullable) - Foreign Key: who owns task
│
├─► Project (Project) - Navigation: Many:1
├─► CreatedBy (ApplicationUser) - Navigation: Many:1
└─► AssignedTo (ApplicationUser, nullable) - Navigation: Many:0or1
```

**Status Flow**: ToDo → InProgress → InReview → Done

---

##### **Notification**
**File**: [Notification.cs](TeamFlow.Core/Models/Notification.cs)
```
Notification
├── Id (int)
├── Message (string, required)
├── Link (string, nullable) - Navigation link to relevant item
├── IsRead (bool) - defaults to false
├── CreatedAt (DateTime) - defaults to UtcNow
├── UserId (string) - Foreign Key to ApplicationUser
├── TaskId (int, nullable) - Reference to related task
│
├─► User (ApplicationUser) - Navigation: Many:1
└─► Task (ProjectTask, nullable) - Navigation: Many:0or1
```

**Purpose**: Real-time task and project notifications

---

##### **ActivityLog**
**File**: [ActivityLog.cs](TeamFlow.Core/Models/ActivityLog.cs)
```
ActivityLog
├── Id (int)
├── Action (string) - e.g., "moved task", "added member"
├── EntityType (string) - "Task", "Project", "Member"
├── EntityId (int, nullable) - Reference to entity
├── CreatedAt (DateTime)
├── UserId (string) - Foreign Key: who performed action
├── ProjectId (int, nullable) - Foreign Key: which project
│
├─► User (ApplicationUser) - Navigation: Many:1
└─► Project (Project, nullable) - Navigation: Many:0or1
```

**Purpose**: Audit trail and activity feed

---

#### 2.2 **Entity Relationships Matrix**

```
ApplicationUser (1) ──────→ (Many) ProjectMember
    ↓ (1)                           ↓
    └─ Assigned Tasks ──→ ProjectTask
    └─ Created Logs ──→ ActivityLog
    └─ Notifications ──→ Notification
    └─ Created Projects ──→ Project

Project (1) ──────→ (Many) ProjectMember
    ↓                    ↓ (to ApplicationUser M:1)
    └─ Tasks ──→ ProjectTask
    └─ ActivityLog

ProjectTask (1) ──→ (1) Project
    ├─ CreatedBy (User) 1:M
    ├─ AssignedTo (User) 0or1:M
    └─ Notifications 1:M
```

#### 2.3 **Database Constraints**
- CreatedBy references have `OnDelete = Restrict` (prevent cascading deletes)
- AssignedTo has `OnDelete = SetNull` (reassign orphaned tasks to null)
- User deletion is restricted if they created content
- ProjectMember is cascade-deleted with Project/User

#### 2.4 **Key Enums**

| Enum | Values | Location |
|------|--------|----------|
| **ProjectStatus** | Active, OnHold, Completed, Cancelled | [ProjectStatus.cs](TeamFlow.Core/Enums/ProjectStatus.cs) |
| **ProjectTaskStatus** | ToDo, InProgress, InReview, Done | [ProjectTaskStatus.cs](TeamFlow.Core/Enums/ProjectTaskStatus.cs) |
| **TaskPriority** | Low, Medium, High, Critical | [TaskPriority.cs](TeamFlow.Core/Enums/TaskPriority.cs) |
| **MemberRole** | Admin, ProjectManager, Member | [MemberRole.cs](TeamFlow.Core/Enums/MemberRole.cs) |

---

## 3. SERVICES AND BUSINESS LOGIC

### Implementation Status: **COMPLETE** ✓

**Location**: [TeamFlow.Service/Services/](TeamFlow.Service/Services/)

#### 3.1 **IProjectService** / **ProjectService**
**File**: [ProjectService.cs](TeamFlow.Service/Services/ProjectService.cs)

| Method | Returns | Purpose |
|--------|---------|---------|
| `GetUserProjectsAsync(userId)` | IEnumerable<Project> | All projects user belongs to |
| `GetProjectDetailsAsync(projectId)` | Project? | Project with members |
| `GetProjectDetailsWithTasksAsync(projectId)` | Project? | Project with members + tasks |
| `GetProjectByIdAsync(projectId)` | Project? | Project with members |
| `CreateProjectAsync(project, creatorId)` | Task | Create project, auto-add creator as Admin |
| `UpdateProjectAsync(project)` | Task | Update project properties |
| `DeleteProjectAsync(projectId)` | Task | Soft/hard delete project |
| `AddMemberAsync(projectId, userId, role)` | Task | Add user to project with role |
| `RemoveMemberAsync(projectId, userId)` | Task | Remove user from project |
| `GetProjectMembersAsync(projectId)` | IEnumerable<ProjectMember> | List project members |
| `GetUserRoleInProjectAsync(projectId, userId)` | MemberRole? | User's role in specific project |
| `IsUserMemberAsync(projectId, userId)` | bool | Quick membership check |
| `IsUserAdminInProjectAsync(projectId, userId)` | bool | Quick admin check |
| `IsUserProjectManagerInProjectAsync(projectId, userId)` | bool | Quick manager check (Admin or ProjectManager) |

**Key Logic**:
- Creator automatically gets Admin role
- Status defaults to Active on creation
- Prevents duplicate members
- Retrieves related data with eager loading

---

#### 3.2 **ITaskService** / **TaskService**
**File**: [TaskService.cs](TeamFlow.Service/Services/TaskService.cs)

| Method | Returns | Purpose |
|--------|---------|---------|
| `GetProjectTasksAsync(projectId)` | IEnumerable<ProjectTask> | All tasks in project |
| `GetTaskDetailsAsync(taskId)` | ProjectTask? | Single task |
| `GetTasksByUserIdAsync(userId)` | IEnumerable<ProjectTask> | Assigned tasks |
| `GetUserTasksAsync(userId)` | IEnumerable<ProjectTask> | User's tasks (for dashboard) |
| `CreateTaskAsync(task)` | Task | Create task with validation |
| `UpdateTaskAsync(task)` | Task | Update task |
| `DeleteTaskAsync(taskId)` | Task | Delete task |
| `UpdateTaskStatusAsync(taskId, status)` | Task | Change task status (Kanban drag) |
| `AssignTaskAsync(taskId, userId)` | Task | Assign task + create notification |
| `CanUserEditTaskAsync(taskId, userId, userRole, memberRole)` | bool | Permission check for edit |
| `CanUserDeleteTaskAsync(taskId, userId, userRole, memberRole)` | bool | Permission check for delete |

**Permission Logic** (CanUserEditTaskAsync):
```
Admin role → Can edit any task
ProjectManager role in project → Can edit any project task
Member role → Can only edit assigned tasks
```

**Notification Trigger**: Assignment creates notification with task details

---

#### 3.3 **INotificationService** / **NotificationService**
**File**: [NotificationService.cs](TeamFlow.Service/Services/NotificationService.cs)

| Method | Returns | Purpose |
|--------|---------|---------|
| `GetUserNotificationsAsync(userId)` | IEnumerable<Notification> | Last 50 unread notifications |
| `GetUnreadCountAsync(userId)` | int | Count of unread notifications |
| `CreateNotificationAsync(notification)` | Task | Create notification |
| `MarkAsReadAsync(notificationId)` | Task | Mark single notification as read |
| `MarkAllAsReadAsync(userId)` | Task | Mark all user notifications as read |

**Features**:
- Timestamps notifications
- Supports task-related links
- Paginated retrieval (top 50)

---

#### 3.4 **Service Registration** (Dependency Injection)
**Location**: [Program.cs](TeamFlow.MVC/Program.cs#L38-L45)

```csharp
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
```

All services use repository pattern injection.

---

## 4. VIEWS AND USER INTERFACE

### Implementation Status: **COMPLETE** ✓

**Framework**: Tailwind CSS + Material Design 3 + Material Symbols Icons

---

#### 4.1 **Shared Layout Components**
**Location**: [TeamFlow.MVC/Views/Shared/](TeamFlow.MVC/Views/Shared/)

| File | Type | Purpose | Status |
|------|------|---------|--------|
| `_Layout.cshtml` | Master | Main application layout with Tailwind CSS | Complete |
| `_Sidebar.cshtml` | Partial | Left navigation menu (Projects, Tasks, Team, Analytics, Settings) | Complete |
| `_TopBar.cshtml` | Partial | Top app bar with search, notifications, user menu | Complete |
| `_Footer.cshtml` | Partial | Application footer | Complete |

**Color Scheme**: Material Design 3 (primary: #205ef5, secondary: #625b71)

---

#### 4.2 **Account Views**
**Location**: [Views/Account/](TeamFlow.MVC/Views/Account/)

| View | Purpose | Features |
|------|---------|----------|
| `Login.cshtml` | Authentication form | Email/password fields, "Remember me", return URL support |
| `Register.cshtml` | Registration form | Full name, email, username, password confirmation, avatar URL |
| `AccessDenied.cshtml` | Error page | 403 Forbidden error display |

---

#### 4.3 **Home/Dashboard Views**
**Location**: [Views/Home/](TeamFlow.MVC/Views/Home/)

| View | Purpose | Data Displayed |
|------|---------|-----------------|
| `Index.cshtml` | Main dashboard | 4 stat cards, task status chart, upcoming tasks, activity feed, team sync |
| `Privacy.cshtml` | Privacy policy | Static content with company info |

**Dashboard Widgets**:
- Key metrics: Projects, Tasks, Team, Completion%
- Task status bar chart (ToDo, InProgress, Done)
- Upcoming task cards with assignees
- Activity timeline
- Team sync CTA

---

#### 4.4 **Projects Views**
**Location**: [Views/Projects/](TeamFlow.MVC/Views/Projects/)

| View | Purpose | Key Elements |
|------|---------|--------------|
| `Index.cshtml` | Projects list | Search, filter buttons, project cards grid |
| `Create.cshtml` | New project form | Name, description, start/end dates, status dropdown |
| `Edit.cshtml` | Edit project | Editable fields with validation |
| `Details.cshtml` | Project page | Overview, members list, quick actions (add/remove members), tasks count |
| `Kanban.cshtml` | Kanban board | 4 columns: ToDo, InProgress, InReview, Done with drag-drop |

**Kanban Features**:
- Responsive columns (min-width: 350px)
- Task cards with priority badges
- Empty state messages
- Member role indicator
- Status badge styling by color

---

#### 4.5 **Task Views**
**Location**: [Views/Task/](TeamFlow.MVC/Views/Task/)

| View | Purpose | Key Elements |
|------|---------|--------------|
| `Index.cshtml` | User task list | All assigned tasks with status |
| `Create.cshtml` | Task creation form | Title, description, priority, due date, assignee |
| `Edit.cshtml` | Task edit form | Update task details and assignment |
| `Kanban.cshtml` | **Alias** | Redirects to Task Kanban with project context |
| `_TaskCard.cshtml` | Partial | Reusable task card for Kanban columns |

**Task Card Features**:
- Priority color indicator
- Due date display with overdue warning
- Assigned user avatar
- Drag-drop enabled
- Quick edit/delete actions

---

#### 4.6 **Team Views**
**Location**: [Views/Team/](TeamFlow.MVC/Views/Team/)

| View | Purpose | Key Elements |
|------|---------|--------------|
| `Index.cshtml` | Team members list | Member cards/rows, project count, last active, pagination |

---

#### 4.7 **Admin Views**
**Location**: [Views/Admin/](TeamFlow.MVC/Views/Admin/)

| View | Purpose | Key Elements |
|------|---------|--------------|
| `Users.cshtml` | User management | User search, roles table, edit links |
| `EditUserRole.cshtml` | Role assignment | Checkbox roles list, save/cancel |
| `Dashboard.cshtml` | Admin dashboard | System stats (pending, if exists) |

---

#### 4.8 **Analytics Views**
**Location**: [Views/Analytics/](TeamFlow.MVC/Views/Analytics/)

| View | Purpose | Key Elements |
|------|---------|--------------|
| `Index.cshtml` | Analytics dashboard | Task metrics, on-time rate, project performance table |

**Metrics Displayed**:
- Task status summary (counts + percentages)
- On-time completion rate
- Monthly completed tasks
- Project performance table (status, progress, risk)

---

### View Model Integration

| ViewModel | Controller/Action | Properties |
|-----------|-------------------|-----------|
| `DashboardViewModel` | Home/Index | Projects, Tasks, Stats, Chart Data |
| `CreateProjectViewModel` | Projects/Create | Name, Description, Dates |
| `EditProjectViewModel` | Projects/Edit | Project ID + editable fields |
| `ProjectDetailsViewModel` | Projects/Details | Project, Members, Available Users, Roles |
| `CreateTaskViewModel` | Task/Create | Title, Description, Priority, DueDate, AssignedTo |
| `EditTaskViewModel` | Task/Edit | Task ID + all editable fields |
| `KanbanViewModel` | Task/Kanban | Tasks grouped by status, Members, ProjectName |
| `AnalyticsViewModel` | Analytics/Index | Task counts, Metrics, Project data |
| `TeamViewModel` | Team/Index | Members list, Pagination info |

---

## 5. DATABASE CONTEXT AND REPOSITORIES

### Implementation Status: **COMPLETE** ✓

#### 5.1 **Database Context**
**File**: [TeamFlowDbContext.cs](TeamFlow.Repository/Data/TeamFlowDbContext.cs)

```csharp
public class TeamFlowDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectMember> ProjectMembers { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<ActivityLog> ActivityLogs { get; set; }
}
```

**Connection String**: `Server=.;Database=TeamFlowDBF;Trusted_Connection=True;TrustServerCertificate=True`
- Local SQL Server (Windows Authentication)
- Database: TeamFlowDBF
- TrustServerCertificate enabled (development only)

---

#### 5.2 **Data Relationships Configuration** (OnModelCreating)

| Relationship | Cascade Behavior | Purpose |
|--------------|------------------|---------|
| Project → CreatedBy | Restrict | Prevent accidental user deletion if they created projects |
| ProjectTask → CreatedBy | Restrict | Preserve task creation history |
| ProjectTask → AssignedTo | SetNull | Reassign orphaned tasks if assignee deleted |
| ActivityLog → User | Restrict | Preserve audit trail |
| ProjectMember Composite | Cascade | Delete members when project deleted |

**Table Naming**: Identity tables renamed to lowercase (Users, Roles) for consistency

---

#### 5.3 **Generic Repository Pattern**
**File**: [GenericRepository.cs](TeamFlow.Repository/Repositories/GenericRepository.cs)

```csharp
public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync();
}
```

**Base Operations**: CRUD + Find with predicate + SaveChanges

---

#### 5.4 **Specialized Repositories**

##### **ProjectRepository**
**File**: [ProjectRepository.cs](TeamFlow.Repository/Repositories/ProjectRepository.cs)

| Method | Returns | Implementation |
|--------|---------|-----------------|
| `GetProjectsByUserIdAsync(userId)` | IEnumerable<Project> | WHERE Members.Any(m.UserId == userId) |
| `GetProjectWithMembersAsync(projectId)` | Project? | Include(Members).ThenInclude(User) |
| `GetProjectWithTasksAsync(projectId)` | Project? | Include(Tasks).ThenInclude(AssignedTo) |
| `GetProjectWithMembersAndTasksAsync(projectId)` | Project? | Eager load all relations |

**Eager Loading**: Prevents N+1 query problems via ChainedIncludes

---

##### **TaskRepository**
**File**: [TaskRepository.cs](TeamFlow.Repository/Repositories/TaskRepository.cs)

| Method | Returns | Implementation |
|--------|---------|-----------------|
| `GetTasksByProjectIdAsync(projectId)` | IEnumerable<ProjectTask> | WHERE ProjectId + Include(AssignedTo) |
| `GetTasksByAssignedUserAsync(userId)` | IEnumerable<ProjectTask> | WHERE AssignedToId + OrderBy(DueDate) |
| `GetOverdueTasksAsync()` | IEnumerable<ProjectTask> | WHERE DueDate < Now & Status != Done |
| `GetTasksByUserIdAsync(userId)` | IEnumerable<ProjectTask> | WHERE AssignedToId (dashboard use) |

**Sorting**: Assigned tasks ordered by due date (nearest first)

---

##### **NotificationRepository**
**File**: [NotificationRepository.cs](TeamFlow.Repository/Repositories/NotificationRepository.cs)

| Method | Returns | Implementation |
|--------|---------|-----------------|
| `GetUserNotificationsAsync(userId)` | IEnumerable<Notification> | Top 50, OrderByDescending(CreatedAt) |
| `MarkAllAsReadAsync(userId)` | Task | Update IsRead = true for all user notifications |
| `GetUnreadCountAsync(userId)` | int | COUNT WHERE UserId & IsRead == false |

**Pagination**: Limited to 50 most recent notifications

---

#### 5.5 **Database Migrations**
**Location**: [Migrations/](TeamFlow.Repository/Migrations/)

| Migration | Changes |
|-----------|---------|
| `20260325234335_init` | Initial schema: Users, Projects, ProjectMembers, ProjectTasks, Notifications, ActivityLogs |
| `20260328013803_UpdateTaskStatusEnum` | Updated ProjectTaskStatus enum to include InReview status |

**Database Version**: .NET 10.0 (latest)

---

#### 5.6 **Entity Framework Configuration**
- **ORM**: Entity Framework Core with Lazy Loading disabled
- **Eager Loading**: Explicit Include() statements
- **Async**: All queries use Async methods (QueryAsync)
- **SaveChanges()**: Called explicitly after modifications

---

## 6. PARTIALLY IMPLEMENTED FEATURES & GAPS

### Implementation Status: **PARTIAL** ⚠️

#### 6.1 **Email Notifications/Invitations**
**Status**: Commented out - Not Implemented  
**File**: [TeamController.cs](TeamFlow.MVC/Controllers/TeamController.cs) Line ~75

```csharp
// Uncomment and wire up your email service here:
// await _emailService.SendInvitationAsync(model.Email, model.Role);
```

**What's Missing**:
- Email service implementation (IEmailService)
- SMTP configuration
- Email templates for:
  - Member invitations
  - Task assignments
  - Project updates
- Configuration in Program.cs

**Current Behavior**: InviteMember action accepts input but doesn't send email

---

#### 6.2 **Settings Controller**
**Status**: Stub implementation only  
**File**: [SettingsController.cs](TeamFlow.MVC/Controllers/SettingsController.cs)

```csharp
public class SettingsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

**What's Missing**:
- User preference storage (UI theme, notifications, language)
- Project settings (templates, automation rules)
- Team settings (permissions, workflows)
- Settings model and database table
- Update/save functionality

---

#### 6.3 **Team Member Invitation Workflow**
**Status**: UI Present but Backend Incomplete  
**File**: [Team/Index.cshtml](Views/Team/Index.cshtml)

**Current State**:
- Invitation form renders
- Validation checks email doesn't exist
- No email is actually sent

**What's Needed**:
- Email service integration
- Invitation token/link generation
- Accept/decline invitation flow
- Automatic user creation or manual acceptance

---

#### 6.4 **Real-time Task Updates (Partial)**
**Status**: SignalR infrastructure in place, but limited use  
**File**: [NotificationHub.cs](TeamFlow.MVC/Hubs/NotificationHub.cs)

**Implemented**:
- SignalR Hub connection
- User group management
- Project group management
- Task assignment notifications via `ReceiveNotification`
- Task creation broadcasts via `TaskAdded`

**Not Implemented**:
- Task status change broadcasts (drag-drop updates)
- Project member updates in real-time
- User presence indicator (IsOnline)
- Animated toast notifications

---

#### 6.5 **Activity Log Recording**
**Status**: Model exists but not populated  
**Files**: 
- Model: [ActivityLog.cs](TeamFlow.Core/Models/ActivityLog.cs)
- Repo: [ActivityLog navigation exists but no CreateActivityLogAsync method](TeamFlow.Repository/Repositories/)

**Current State**:
- Database table exists
- No controller/service populates it
- Dashboard references it but gets empty data

**What's Needed**:
- Service method: `CreateActivityLogAsync(action, entityType, entityId, userId, projectId)`
- LogActivity calls in:
  - ProjectService (create, update, delete, add/remove member)
  - TaskService (create, update, delete, status change, assign)
  - AdminController (role change)

---

#### 6.6 **Project Status Workflow**
**Status**: Enum exists but no automation  
**Statuses**: Active, OnHold, Completed, Cancelled

**Current Implementation**:
- Manual status changes via Edit form
- No transition rules

**Missing**:
- Automatic completion when all tasks are Done
- Deadline warnings
- Status-based access restrictions (can't add tasks to Completed)
- Status history tracking

---

#### 6.7 **Task Dependency Management**
**Status**: Not Implemented  
**No Model**: No way to mark tasks as dependencies

**Use Cases**:
- Task B depends on Task A completion
- Prevent starting dependent tasks
- Show blocking task in UI

---

#### 6.8 **Comments/Discussions on Tasks**
**Status**: Not Implemented  
**Missing Model**: No Comment/Discussion entity

**Features Desired**:
- Add comments to tasks
- @mention users
- Mark as resolved
- Activity log of discussion

---

#### 6.9 **Document/File Attachments**
**Status**: Not Implemented  
**Missing Model**: No File/Attachment entity

**Missing**:
- File upload to tasks/projects
- Version history
- File sharing permissions

---

#### 6.10 **Time Tracking/Estimates**
**Status**: Not Implemented  
**Missing Properties**: ProjectTask has no EstimatedHours, ActualHours, TimeEntries

**Missing**:
- Time estimate on task creation
- Time entry logging
- Burndown charts
- Velocity tracking

---

#### 6.11 **Project Templates**
**Status**: Not Implemented  
**Missing**: No ProjectTemplate model or service

**Features Missing**:
- Save project as template
- Create project from template
- Predefined task sets

---

#### 6.12 **Recurring Tasks**
**Status**: Not Implemented  
**Missing**: No recurrence properties on ProjectTask

**Missing**:
- RecurrencePattern (daily, weekly, monthly, custom)
- End date for recurrence
- Auto-generate instances

---

### Summary: Implementation Gaps

```
Core Features (100% Complete):
✅ User Authentication & Authorization
✅ Project Management (CRUD)
✅ Task Management (CRUD)
✅ Team Member Management
✅ Role-based Permissions
✅ Dashboard & Analytics
✅ Kanban Board View

Partially Complete (25-50%):
⚠️ Real-time Features (SignalR infrastructure, limited usage)
⚠️ Email Notifications (framework missing)
⚠️ Activity Logging (model only, not populated)
⚠️ Team Invitations (UI only, no email)

Not Started (0%):
❌ Task Dependencies
❌ Comments/Discussions
❌ File Attachments
❌ Time Tracking
❌ Project Templates
❌ Recurring Tasks
❌ Custom Workflows
❌ Team/Organization Settings
❌ User Preferences
```

---

## 7. REAL-TIME FEATURES (SignalR)

### Implementation Status: **PARTIAL** ⚠️

**Location**: [NotificationHub.cs](TeamFlow.MVC/Hubs/NotificationHub.cs)

#### 7.1 **SignalR Hub Configuration**
**File**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
builder.Services.AddSignalR();
// ... later in middleware configuration
app.MapHub<NotificationHub>("/notificationHub");
```

**Hub Endpoint**: `/notificationHub`

---

#### 7.2 **Hub Methods - Server Events**

##### **OnConnectedAsync()**
**Triggered**: When client connects to hub

**Actions**:
1. Extract userId from claims
2. Add connection to user-specific group: `{userId}`
3. Ready to receive targeted notifications

```csharp
public override async Task OnConnectedAsync()
{
    var userId = Context.User?.FindFirst(
        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    
    if (userId is not null)
        await Groups.AddToGroupAsync(Context.ConnectionId, userId);
    
    await base.OnConnectedAsync();
}
```

---

##### **JoinProject(projectId)**
**Triggered**: When user opens project/kanban view

**Purpose**: Add session to project-specific broadcast group

```csharp
public async Task JoinProject(int projectId)
{
    await Groups.AddToGroupAsync(Context.ConnectionId, $"project-{projectId}");
}
```

**Group Format**: `project-{projectId}` (for broadcasting to all project members viewing board)

---

#### 7.3 **Server-to-Client Broadcasts**

##### **Task Assignment Notification**
**Location**: [TaskController.cs](TeamFlow.MVC/Controllers/TaskController.cs) - Create action

```csharp
if (!string.IsNullOrEmpty(vm.AssignedToId))
{
    await _hubContext.Clients
        .Group(vm.AssignedToId)  // Send to assigned user
        .SendAsync("ReceiveNotification", new
        {
            message = $"{currentUser!.FullName} assigned task \"{task.Title}\" to you...",
            link = Url.Action("Kanban", "Task", new { projectId = vm.ProjectId }),
            projectName = project!.Name,
            taskTitle = task.Title,
            assignedBy = currentUser!.FullName
        });
}
```

**Message Type**: `ReceiveNotification`  
**Recipient**: User group matching assigned user ID

---

##### **Task Creation Broadcast**
**Location**: [TaskController.cs](TaskController.cs) - Create action

```csharp
await _hubContext.Clients
    .Group($"project-{vm.ProjectId}")
    .SendAsync("TaskAdded", new
    {
        taskId = task.Id,
        title = task.Title,
        priority = task.Priority.ToString(),
        assignedTo = vm.AssignedToId,
        status = "ToDo"
    });
```

**Message Type**: `TaskAdded`  
**Recipient**: All users in `project-{projectId}` group (viewing that board)

---

#### 7.4 **Client-Side Integration**

**Not Yet Implemented** in JavaScript:
- Connection to hub
- Event handlers for `ReceiveNotification`
- Event handlers for `TaskAdded`
- Toast notifications UI
- Automatic kanban card insertion

**Location Where Missing**: 
- wwwroot/js/signalr-client.js (would be needed)
- Views/Task/Kanban.cshtml (needs script tag)

---

#### 7.5 **SignalR Status Summary**

| Feature | Status | Details |
|---------|--------|---------|
| Hub setup | ✅ Complete | Endpoint configured in Program.cs |
| Connection events | ✅ Complete | OnConnectedAsync groups users |
| Group management | ✅ Complete | JoinProject for broadcast groups |
| Task assignment notification | ✅ Implemented | Server sends to assigned user |
| Task creation broadcast | ✅ Implemented | Server sends to project group |
| Client-side listeners | ❌ Missing | No JS event handlers |
| Toast UI component | ❌ Missing | No notification popup |
| Real-time kanban updates | ❌ Missing | Drag-drop doesn't broadcast |
| Presence indicator | ❌ Missing | IsOnline flag not used |
| Connection retry logic | ⚠️ Default | Using built-in SignalR defaults |

---

## 8. AUTHENTICATION & AUTHORIZATION

### Implementation Status: **COMPLETE** ✓

#### 8.1 **Identity Framework Setup**
**File**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<TeamFlowDbContext>()
.AddDefaultTokenProviders();
```

**Password Policy**:
- Minimum 6 characters
- Requires at least 1 digit
- No uppercase requirement
- No special character requirement
- Email confirmation: Not required

---

#### 8.2 **Cookie Configuration**
**Location**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});
```

**Settings**:
- Cookie expires in 7 days
- Sliding expiration enabled (refreshed on each request)
- Auto-redirect to /Account/Login if unauthorized
- /Account/AccessDenied for forbidden access

---

#### 8.3 **Role-Based Authorization**

##### **System Roles** (3 roles created on startup)
**Location**: [Program.cs](TeamFlow.MVC/Program.cs) - Seed Roles section

1. **Admin** - System-wide administrator
   - Can manage all users
   - Can assign/remove roles
   - Can view analytics (restricted to ProjectManager+)

2. **ProjectManager** - Project/Team leader
   - Can create projects
   - Can view analytics
   - Within project: can edit/delete any task
   - Within project: can manage members

3. **Member** - Regular user (default on signup)
   - Can join projects (if invited)
   - Can only edit assigned tasks
   - Cannot delete tasks
   - Can view assigned tasks

---

##### **Project-Level Roles** (MemberRole enum)
**File**: [MemberRole.cs](TeamFlow.Core/Enums/MemberRole.cs)

1. **Admin** - Project owner/full control
   - Create/edit/delete project
   - Add/remove members
   - Change member roles
   - Delete any task

2. **ProjectManager** - Project operations
   - Create tasks
   - Edit/delete tasks
   - Assign tasks
   - View all tasks

3. **Member** - Task contributor
   - Can only edit assigned tasks
   - Cannot create/delete tasks
   - Cannot manage members

---

#### 8.4 **Authorization Attributes Used**

| Attribute | Location | Purpose |
|-----------|----------|---------|
| `[Authorize]` | Most controllers | Require authentication |
| `[AllowAnonymous]` | Account controller | Allow unauthenticated access |
| `[Authorize(Roles="Admin")]` | AdminController | Require Admin role |
| `[Authorize(Roles="Admin,ProjectManager")]` | Projects/Create, Analytics | Allow multiple roles |

---

#### 8.5 **Claims-Based Identity**
**Location**: [AccountController.cs](TeamFlow.MVC/Controllers/AccountController.cs) - SignInWithClaimsAsync

```csharp
private async Task SignInWithClaimsAsync(ApplicationUser user, bool isPersistent = false)
{
    var roles = await _userManager.GetRolesAsync(user);
    
    var additionalClaims = new List<Claim>
    {
        new Claim("FullName", user.FullName ?? string.Empty),
        // ... role claims added
    };
    
    await _signInManager.SignInWithClaimsAsync(user, isPersistent, additionalClaims);
}
```

**Claims Included**:
- User's FullName
- All assigned roles

---

#### 8.6 **Permission Checks in Services**

##### **ProjectService Permission Methods**
- `IsUserMemberAsync(projectId, userId)` - Quick membership check
- `IsUserAdminInProjectAsync(projectId, userId)` - Admin check
- `IsUserProjectManagerInProjectAsync(projectId, userId)` - Manager+ check

##### **TaskService Permission Methods**
- `CanUserEditTaskAsync(taskId, userId, userRole, memberRole)` - Edit permission logic
- `CanUserDeleteTaskAsync(taskId, userId, userRole, memberRole)` - Delete permission logic

**Logic Flow**:
1. Check system role (Admin can do anything)
2. Check project-level role
3. Check specific ownership (for members)

---

#### 8.7 **Access Denied Handling**

| Scenario | Response | Location |
|----------|----------|----------|
| Unauthenticated access to `[Authorize]` | Redirect to `/Account/Login` | Identity middleware |
| Insufficient project role | Return 403 Forbid() | Controller actions |
| Insufficient permission for action | Return 403 Forbid() | Controller actions |
| Access to `/Account/AccessDenied` | Display error page | AccountController |

---

#### 8.8 **Current Security Gaps**

⚠️ **Issues Found**:
1. **No HTTPS enforcement** in production settings
2. **Password policy is weak** (no uppercase/special chars required)
3. **Email confirmation disabled** - allows unverified emails
4. **No account lockout** on failed login attempts
5. **Cookie security flags not explicitly set** (SameSite, Secure)
6. **No CSRF token validation** shown in many forms (though [ValidateAntiForgeryToken] present)

---

## 9. VALIDATION & ERROR HANDLING

### Implementation Status: **PARTIAL** ⚠️

#### 9.1 **Model Validation - Data Annotations**

##### **RegisterViewModel**
**File**: [RegisterViewModel.cs](TeamFlow.MVC/ViewModels/Account/RegisterViewModel.cs)

```csharp
[Required(ErrorMessage = "Full name is required")]
[StringLength(100, ErrorMessage = "Full name must not exceed 100 characters")]
public string FullName { get; set; }

[Required(ErrorMessage = "Email is required")]
[EmailAddress(ErrorMessage = "Invalid email format")]
public string Email { get; set; }

[Required(ErrorMessage = "Username is required")]
[StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
public string UserName { get; set; }

[Required(ErrorMessage = "Password is required")]
[StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
[DataType(DataType.Password)]
public string Password { get; set; }

[Compare("Password", ErrorMessage = "Passwords do not match")]
public string ConfirmPassword { get; set; }
```

**Validations**:
- Full Name: Required, max 100 chars
- Email: Required, valid email format
- Username: Required, 3-50 chars
- Password: Required, 6+ chars
- Confirm: Must match Password

---

##### **CreateTaskViewModel**
**File**: [CreateTaskViewModel.cs](TeamFlow.MVC/ViewModels/Task/CreateTaskViewModel.cs)

```csharp
[Required(ErrorMessage = "Task title is required")]
[StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
public string Title { get; set; }

[Required]
public TaskPriority Priority { get; set; }

[Required(ErrorMessage = "Due date is required")]
public DateTime DueDate { get; set; }

[Required]
public int ProjectId { get; set; }
```

**Validations**:
- Title: Required, max 100 chars
- Priority: Required enum value
- DueDate: Required, valid date
- ProjectId: Required, valid integer

---

##### **CreateProjectViewModel**
**File**: [CreateProjectViewModel.cs](TeamFlow.MVC/ViewModels/Project/CreateProjectViewModel.cs)

```csharp
[Required(ErrorMessage = "Project name is required")]
[StringLength(100, MinimumLength = 3)]
public string Name { get; set; }

[StringLength(500)]
public string? Description { get; set; }

[Required(ErrorMessage = "Start date is required")]
public DateTime StartDate { get; set; }

[Required(ErrorMessage = "End date is required")]
public DateTime EndDate { get; set; }
```

**Validations**:
- Name: Required, 3-100 chars
- Description: Optional, max 500 chars
- StartDate: Required
- EndDate: Required

---

#### 9.2 **Controller-Level Validation**

##### **Duplicate Checking (AccountController.Register)**

```csharp
var existingUser = await _userManager.FindByEmailAsync(model.Email);
if (existingUser != null)
{
    ModelState.AddModelError("Email", "This email is already registered");
    return View(model);
}

var existingUsername = await _userManager.FindByNameAsync(model.UserName);
if (existingUsername != null)
{
    ModelState.AddModelError("UserName", "This username is already taken");
    return View(model);
}
```

**Checks**: Email and username uniqueness in database

---

##### **Permission Validation (ProjectsController.Edit)**

```csharp
bool isAdmin = await _projectService.IsUserAdminInProjectAsync(id, currentUser.Id);
bool isSystemAdmin = User.IsInRole("Admin");

if (!isAdmin && !isSystemAdmin) return Forbid();
```

**Checks**: User is project admin or system admin

---

##### **Access Validation (TaskController.Create)**

```csharp
var isAuthorized = await _projectService.IsUserProjectManagerInProjectAsync(vm.ProjectId, userId);
if (!isAuthorized) return Forbid();
```

**Checks**: User is project manager or admin before allowing task creation

---

#### 9.3 **Error Handling - Return Codes**

| Status Code | Scenario | Controller Response |
|-------------|----------|-------------------|
| 200 OK | Successful request | Render view or redirect |
| 302 Found | Redirect | RedirectToAction/Login |
| 400 Bad Request | Invalid ModelState | Re-render form with errors |
| 403 Forbidden | Insufficient permissions | return Forbid() |
| 404 Not Found | Resource not found | return NotFound() |
| 500 Internal Error | Server crash | Error handler (global) |

---

#### 9.4 **Error Pages**

| Page | Location | Purpose |
|------|----------|---------|
| Error 404 | Views/Shared/NotFound | Resource not found |
| Error 403 | Views/Account/AccessDenied | Forbidden access |
| Error 500 | Global exception handler | Unhandled exceptions |

---

#### 9.5 **Global Exception Handling**
**Location**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
```

**Behavior**:
- Production: Redirect to /Home/Error (generic error page)
- Development: Display detailed exception info

---

#### 9.6 **TempData for User Feedback**

**Usage Pattern**:
```csharp
TempData["Success"] = "Project created successfully!";
TempData["Error"] = "Failed to update role";
TempData["SuccessMessage"] = "Welcome back, {user}!";
```

**Display**: Messages shown one-time after redirect

---

#### 9.7 **ModelState Validation**

**Standard Pattern** in all POST actions:
```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(ViewModel model)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Data = await GetFormData(); // Reload dropdowns
        return View(model);
    }
    
    // Process...
}
```

**CSRF Protection**: [ValidateAntiForgeryToken] on all POST actions

---

#### 9.8 **Validation Gaps**

⚠️ **Missing Validations**:
1. **Date range validation** - No check that EndDate > StartDate
2. **Task priority/status enum bounds** - Assumes valid enums
3. **Email format validation** - Uses basic EmailAddress attribute
4. **Password strength** - No regex pattern validation
5. **Task title length in UI** - No client-side maxlength on inputs
6. **Circular project dependency** - No multi-project validation
7. **Concurrent updates** - No optimistic locking (could overwrite changes)
8. **File upload validation** - No file types/sizes defined (N/A - no upload feature yet)
9. **SQL Injection prevention** - Relying on EF parameterization (safe)
10. **XSS prevention** - Razor tag helpers used (@Html.Encode implicit), but user-generated content needs review

---

## 10. CONFIGURATION & SETTINGS

### Implementation Status: **PARTIAL** ⚠️

#### 10.1 **Configuration Files**

##### **appsettings.json**
**File**: [TeamFlow.MVC/appsettings.json](TeamFlow.MVC/appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=TeamFlowDBF;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Settings**:
- **DB**: Local SQL Server, Windows Auth
- **Logging**: Information level, suppressed ASP.NET Core warnings
- **CORS**: All hosts allowed (*) - not restrictive

##### **appsettings.Development.json**
**File**: [TeamFlow.MVC/appsettings.Development.json](TeamFlow.MVC/appsettings.Development.json)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Trace"
    }
  }
}
```

**Settings**: Verbose logging in development

---

#### 10.2 **Program Configuration**
**File**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
// DbContext
builder.Services.AddDbContext<TeamFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedEmail = false;
});

// Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// SignalR
builder.Services.AddSignalR();

// MVC
builder.Services.AddControllersWithViews();
```

---

#### 10.3 **Middleware Pipeline**
**Location**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
// Routing
app.UseRouting();

// Authentication/Authorization
app.UseAuthentication();  // ⚠️ Must be before Authorization
app.UseAuthorization();

// Endpoints
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");
```

---

#### 10.4 **Database Seeding**
**Location**: [Program.cs](TeamFlow.MVC/Program.cs)

```csharp
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    
    string[] roles = ["Admin", "ProjectManager", "Member"];
    
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
    
    // Optional: Create initial admin user if needed
    var admin = await userManager.FindByEmailAsync("admin@teamflow.com");
    if (admin != null && !await userManager.IsInRoleAsync(admin, "Admin"))
    {
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
```

**On Startup**:
1. Creates 3 system roles if missing
2. Optional admin user assignment

---

#### 10.5 **Dependency Injection Registrations**

| Service | Lifetime | Purpose |
|---------|----------|---------|
| TeamFlowDbContext | Scoped | Database access |
| UserManager<ApplicationUser> | Scoped | User management |
| RoleManager<IdentityRole> | Scoped | Role management |
| IProjectService | Scoped | Project business logic |
| ITaskService | Scoped | Task business logic |
| INotificationService | Scoped | Notification logic |
| IProjectRepository | Scoped | Project data access |
| ITaskRepository | Scoped | Task data access |
| INotificationRepository | Scoped | Notification data access |
| IGenericRepository<T> | Scoped | Generic CRUD operations |

**Pattern**: All use Scoped lifetime (per-request, fresh for each HTTP request)

---

#### 10.6 **Missing Configuration**

⚠️ **Configuration Gaps**:

1. **Email Service Configuration**
   ```json
   "Email": {
     "Smtp": "smtp.gmail.com",
     "Port": 587,
     "Username": "...",
     "Password": "..."
   }
   ```
   Status: Not configured

2. **Application Settings**
   ```json
   "AppSettings": {
     "PageSize": 10,
     "MaxUploadSize": "10MB",
     "AllowedRoles": ["Admin", "ProjectManager"]
   }
   ```
   Status: Not configured

3. **Logging Configuration**
   - File logging not configured
   - No log file paths defined
   - No structured logging (no Serilog)

4. **CORS Configuration**
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowFrontend",
           builder => builder.WithOrigins("https://localhost:3000"));
   });
   ```
   Status: Not configured (currently "*" allows all)

5. **Rate Limiting**
   - No rate limiting configured
   - No request throttling

6. **Caching**
   - No distributed cache configured
   - No response caching headers set

---

#### 10.7 **Environment-Specific Settings**

**Development**:
- Detailed error pages enabled
- Verbose logging (Debug/Trace)
- TrustServerCertificate = True (development only)

**Production**:
- Generic error handler
- HSTS enabled
- Information logging level

---

## COMPREHENSIVE SUMMARY TABLE

### Overall Project Implementation Status

| Area | Status | Completeness | Priority |
|------|--------|--------------|----------|
| **1. Controllers & Endpoints** | ✅ Complete | 95% | Core |
| **2. Models & Relationships** | ✅ Complete | 100% | Core |
| **3. Services & Business Logic** | ✅ Complete | 90% | Core |
| **4. Views & UI** | ✅ Complete | 100% | Core |
| **5. Database & Repositories** | ✅ Complete | 100% | Core |
| **6. Partial Features** | ⚠️ Incomplete | 40% | High |
| **7. Real-time (SignalR)** | ⚠️ Partial | 50% | Medium |
| **8. Authentication** | ✅ Complete | 95% | Core |
| **9. Validation** | ⚠️ Partial | 70% | Medium |
| **10. Configuration** | ⚠️ Partial | 60% | Low |

---

### Critical Missing Features (Priority Order)

| # | Feature | Impact | Effort | Status |
|---|---------|--------|--------|--------|
| 1 | Email Notifications Service | High | Medium | Not Started |
| 2 | Client-side SignalR Integration | High | Medium | Not Started |
| 3 | Activity Log Population | Medium | Low | Not Started |
| 4 | Date Range Validation | Medium | Low | Not Started |
| 5 | Real-time Kanban Updates | Medium | Medium | Not Started |
| 6 | User Preferences/Settings | Low | Medium | Not Started |
| 7 | Task Comments/Discussions | Low | High | Not Started |
| 8 | File Attachments | Low | High | Not Started |
| 9 | Time Tracking | Low | High | Not Started |
| 10 | Project Templates | Low | Medium | Not Started |

---

## RECOMMENDATIONS

### Quick Wins (1-2 days)
1. ✅ Implement email service integration for member invitations
2. ✅ Add date range validation (EndDate > StartDate)
3. ✅ Populate ActivityLog on CRUD operations
4. ✅ Add client-side SignalR connection in base layout

### Medium Priority (1-2 weeks)
1. 📋 Complete real-time kanban updates via SignalR
2. 🔐 Security hardening (password policy, HTTPS enforcement)
3. 📊 Activity feed display on dashboard
4. ⚙️ Settings page implementation
5. 📝 Task comments functionality

### Long-term (1+ month)
1. 📦 File attachment system
2. ⏱️ Time tracking & estimates
3. 📋 Task dependencies
4. 🔄 Recurring tasks
5. 📂 Project templates
6. 🌐 Multi-organization support
7. 📱 Mobile app / Mobile responsive
8. 🔍 Advanced search/filtering
9. 📈 Advanced analytics/burndown charts
10. 🔌 API/webhook integrations

---

**Report Generated**: March 30, 2026  
**Total Files Analyzed**: 80+  
**Total Lines of Code**: ~15,000+  
**Architecture**: Clean Layered MVC  
**Overall Health**: Good (core features solid, polish & extras needed)
