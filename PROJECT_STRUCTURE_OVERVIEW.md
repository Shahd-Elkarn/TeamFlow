# TeamFlow MVC Project - Comprehensive Structure Overview

**Project Type:** ASP.NET Core 10 MVC with Role-Based Authorization  
**Date Updated:** March 30, 2026  
**Architecture:** Layered Architecture (Core, Service, Repository, MVC)

---

## 📋 Table of Contents
1. [Controllers & Actions](#1-controllers--actions)
2. [Views Structure](#2-views-structure)
3. [SignalR Hubs](#3-signalr-hubs)
4. [Models](#4-models)
5. [Services](#5-services)
6. [Program.cs Configuration](#6-programcs-configuration)
7. [AppSettings Configuration](#7-appsettingsjson-configuration)
8. [Authentication Views](#8-authentication-views)

---

## 1. Controllers & Actions

### **AccountController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[AllowAnonymous]` for register/login; `[Authorize]` for profile

#### Key Actions:
- **Register (GET/POST)**
  - GET: Displays registration form (redirects to home if already authenticated)
  - POST: Creates new user account with validation for duplicate email/username
  - Default role: "Member"
  - Sets AvatarUrl to default if not provided
  - Signs in user immediately after successful registration

- **Login (GET/POST)**
  - GET: Displays login form with optional returnUrl support
  - POST: Authenticates user by email + password
  - Supports "Remember Me" functionality
  - Redirects to returnUrl or Home/Index on success

- **Logout (POST)**
  - Signs out current user
  - Requires authorization and anti-forgery token

- **AccessDenied (GET)**
  - Displays access denied error page

- **Profile (GET)**
  - Displays user profile with roles
  - Allows viewing own profile or (if Admin) viewing other user profiles
  - Shows user details: FullName, Email, Avatar, Bio, etc.

- **EditProfile (GET/POST)**
  - Allows user to update their profile information
  - Includes avatar URL, full name, and bio updates

#### Key Dependencies:
- `UserManager<ApplicationUser>` - User management
- `SignInManager<ApplicationUser>` - Sign-in operations
- `RoleManager<IdentityRole>` - Role management
- `IActivityLogService` - Activity logging
- `IWebHostEnvironment` - File operations

---

### **HomeController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize]` (all actions)

#### Key Actions:
- **Index (GET)** → Dashboard
  - Fetches user's projects, tasks, and notifications
  - Updates user's `LastSeen` timestamp
  - Groups tasks by status (ToDo, InProgress, InReview, Done)
  - Returns dashboard view model with:
    - Project list
    - Task summary counts
    - Recent activities
    - User notifications

#### Key Dependencies:
- `IProjectService` - Project data retrieval
- `ITaskService` - Task data retrieval
- `INotificationService` - Notification management
- `UserManager<ApplicationUser>` - User data

---

### **ProjectsController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize]` (all actions); Role-based for create/edit

#### Key Actions:
- **Index (GET)**
  - Lists all projects where current user is a member
  - Requires authentication

- **Create (GET/POST)**
  - Requires: `[Authorize(Roles = "Admin,ProjectManager")]`
  - GET: Displays project creation form
  - POST: Creates new project with:
    - Validation (EndDate > StartDate, StartDate not in past)
    - Creator automatically added as Admin member
    - Status set to "Active"
    - Activity log entry created
  - Redirects to Index on success

- **Details (GET)**
  - Shows single project details
  - Includes members list and tasks

- **Edit (GET/POST)**
  - Allows project managers to update project info
  - Updates project properties and metadata

#### Key Dependencies:
- `IProjectService` - Project operations
- `INotificationService` - Member notifications
- `IActivityLogService` - Activity tracking
- `IEmailService` - Member invitations
- `UserManager<ApplicationUser>` - User data

---

### **TaskController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize]` (all actions)

#### Key Actions:
- **Index (GET)** → Task List
  - Displays all tasks assigned to current user
  - Filters by assigned user ID

- **Kanban (GET)?projectId={id}**
  - Displays tasks in Kanban board layout (4 columns)
  - Columns: ToDo, InProgress, InReview, Done
  - Authorization: Must be project member
  - For Project Managers: Shows all project tasks
  - For Members: Shows only their assigned tasks
  - Returns KanbanViewModel with:
    - Tasks grouped by status
    - Team members list
    - User role in project
    - IsProjectManager flag

- **Create (GET/POST)?projectId={id}**
  - Requires: `[Authorize]` + must be ProjectManager in project
  - GET: Shows task creation form with team members dropdown
  - POST: Creates task with:
    - Default status: "ToDo"
    - Validation for due date (must not be in past)
    - Creator automatically set
    - Activity log entry
    - Sends SignalR notification via NotificationHub

- **Edit (GET/POST)**
  - Updates task properties
  - Sends notifications for status changes

- **Delete**
  - Removes task from project

#### Key Dependencies:
- `ITaskService` - Task operations
- `IProjectService` - Project/member verification
- `IActivityLogService` - Activity logging
- `UserManager<ApplicationUser>` - User data
- `IHubContext<NotificationHub>` - Real-time notifications

---

### **AdminController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize(Roles = "Admin")]` (all actions)

#### Key Actions:
- **Users (GET)**
  - Lists all system users with search by email/name
  - Shows each user's assigned roles
  - Optional search parameter: `searchEmail`
  - Returns tuples of (User, Roles)

- **EditUserRole (GET)**
  - Displays role management interface for specific user
  - Shows current roles and available roles
  - Restricts admin from removing their own Admin role

- **UpdateUserRole (POST)**
  - Updates user's system roles
  - Prevents admins from removing their own Admin role
  - Adds/removes roles atomically
  - Logs admin activity
  - Requires anti-forgery token

#### Key Dependencies:
- `UserManager<ApplicationUser>` - User management
- `RoleManager<IdentityRole>` - Role management
- `IActivityLogService` - Admin action logging

---

### **TeamController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize(Roles = "Admin,ProjectManager")]` (all actions)

#### Key Actions:
- **Index (GET)?page={page}**
  - Lists all team members with pagination (10 per page)
  - Displays:
    - User FullName, Email, Avatar
    - System role (from roles table)
    - Project count
    - Last active timestamp
  - Excludes current user from list

- **InviteMember (POST)**
  - Invites new members to system via email
  - Validates email format
  - Checks if user already exists
  - Sends invitation email with HTML template
  - Accepts role parameter for invitation level

#### Key Dependencies:
- `UserManager<ApplicationUser>` - User lookup/creation
- `RoleManager<IdentityRole>` - Role verification
- `IEmailService` - Invite email sending
- `IActivityLogService` - Invitation logging

---

### **AnalyticsController**
**Namespace:** `TeamFlow.MVC.Controllers`  
**Authorization:** `[Authorize]` (all actions)

#### Key Actions:
- **Index (GET)** → Analytics Dashboard
  - Comprehensive analytics view with:
    - **Task Metrics:**
      - Counts by status (ToDo, InProgress, InReview, Done)
      - Completion rate percentage
      - Tasks completed this month
      - On-time completion rate (~tasks done before/on due date)
    - **Project Performance Table:**
      - Progress percentage per project
      - Days until deadline
      - Risk indicators (red if deadline approaching & progress < 80%)
      - Project initials/avatars
      - Status badges (Active/Completed)
    - **Timeline View:**
      - Recent 4 projects with their tasks
      - Task details and due dates

#### Key Dependencies:
- `IProjectService` - Project/task aggregation
- `ITaskService` - Task data retrieval
- `UserManager<ApplicationUser>` - User data

---

## 2. Views Structure

### **Account Views** (`/Views/Account/`)
Handles user authentication and profile management

| View | Purpose | Features |
|------|---------|----------|
| `Login.cshtml` | User login form | Email/password fields, remember me checkbox, return URL support |
| `Register.cshtml` | User registration form | Full name, email, username, password, confirm password fields |
| `Profile.cshtml` | User profile display | Read-only profile info, links to edit & role display |
| `EditProfile.cshtml` | Profile edit form | Edit full name, bio, avatar URL |
| `AccessDenied.cshtml` | Authorization error page | Error message, navigation links |

### **Home Views** (`/Views/Home/`)
Dashboard and general pages

| View | Purpose | Features |
|------|---------|----------|
| `Index.cshtml` | Main dashboard | Project list, task summary, notifications, activity feeds |
| `Privacy.cshtml` | Privacy policy page | Static content page |

### **Projects Views** (`/Views/Projects/`)
Project management interface

| View | Purpose | Features |
|------|---------|----------|
| `Index.cshtml` | Projects list | User's projects, create button, links to details/kanban |
| `Create.cshtml` | Create project form | Name, description, start/end dates |
| `Edit.cshtml` | Edit project form | Update project properties, status |
| `Details.cshtml` | Project detail view | Members list, tasks, activity log, project info |
| `Kanban.cshtml` | Kanban board | Drag-drop tasks between status columns |

### **Task Views** (`/Views/Task/`)
Task management interface

| View | Purpose | Features |
|------|---------|----------|
| `Index.cshtml` | User's task list | All assigned tasks, filters by status/priority |
| `Create.cshtml` | Create task form | Title, description, assignee dropdown, due date, priority |
| `Edit.cshtml` | Edit task form | Update task properties, reassign, change status |
| `Kanban.cshtml` | Project kanban board | 4-column kanban (ToDo, InProgress, InReview, Done) |
| `_TaskCard.cshtml` | Task card partial | Reusable task display component (title, assignee, priority, due date) |

### **Team Views** (`/Views/Team/`)
Team management interface

| View | Purpose | Features |
|------|---------|----------|
| `Index.cshtml` | Team members list | Paginated members, invite button, search/filter |

### **Admin Views** (`/Views/Admin/`)
System administration interface

| View | Purpose | Features |
|------|---------|----------|
| `Users.cshtml` | User management | List all users, search by email, view roles |
| `EditUserRole.cshtml` | Role assignment | Checkboxes for role selection (Admin, ProjectManager, Member) |
| `Dashboard.cshtml` | Admin dashboard | System statistics, pending approvals |

### **Analytics Views** (`/Views/Analytics/`)
Reporting and analytics

| View | Purpose | Features |
|------|---------|----------|
| `Index.cshtml` | Analytics dashboard | Charts, task metrics, project performance table, timeline |

### **Shared Views** (`/Views/Shared/`)
Common layout components

| View | Purpose |
|------|---------|
| `_ViewStart.cshtml` | Specifies default layout (_Layout.cshtml) |
| `_ViewImports.cshtml` | Global imports (namespaces, tag helpers) |
| `_Layout.cshtml` | Master page layout (header, nav, footer) |

---

## 3. SignalR Hubs

### **NotificationHub**
**Namespace:** `TeamFlow.MVC.Hubs`  
**Route:** `/notificationHub`

#### Methods:

- **OnConnectedAsync()**
  - Called when user connects to SignalR
  - Adds user to a private group based on their UserId
  - Enables per-user notifications

- **JoinProject(int projectId)**
  - Called by client to join project-specific group
  - Adds connection to group: `project-{projectId}`
  - Enables project-wide push notifications (task updates, member changes)

#### Use Cases:
- Real-time task notifications
- Project activity feeds
- Member status updates (online/offline)
- Task assignment notifications

#### Messaging Pattern:
```
User groups: "userId" (private messages)
Project groups: "project-{projectId}" (team broadcasts)
```

---

## 4. Models

### **Core Models** (`TeamFlow.Core/Models/`)

#### **ApplicationUser** (extends `IdentityUser`)
```csharp
Properties:
- FullName: string
- AvatarUrl: string?
- Bio: string?
- IsOnline: bool
- LastSeen: DateTime?
- CreatedAt: DateTime

Navigation:
- ProjectMembers (1:many)
- AssignedTasks (1:many)
- Notifications (1:many)
- ActivityLogs (1:many)
```

#### **Project**
```csharp
Properties:
- Id: int
- Name: string [Required, 3-100 chars]
- Description: string? [max 500 chars]
- StartDate: DateTime [Required]
- EndDate: DateTime [Required]
- Status: ProjectStatus [Active, Completed, OnHold]
- CreatedAt: DateTime
- CreatedById: string [FK]

Navigation:
- CreatedBy: ApplicationUser
- Members: ICollection<ProjectMember> (1:many)
- Tasks: ICollection<ProjectTask> (1:many)
- ActivityLogs: ICollection<ActivityLog> (1:many)

Validation:
- EndDate > StartDate
- StartDate cannot be in past
```

#### **ProjectTask**
```csharp
Properties:
- Id: int
- Title: string [Required, 3-100 chars]
- Description: string? [max 1000 chars]
- Status: ProjectTaskStatus [ToDo, InProgress, InReview, Done]
- Priority: TaskPriority [Low, Medium, High]
- DueDate: DateTime?
- CreatedAt: DateTime
- ProjectId: int [FK]
- CreatedById: string [FK]
- AssignedToId: string? [FK]

Navigation:
- Project: Project
- CreatedBy: ApplicationUser
- AssignedTo: ApplicationUser?

Validation:
- DueDate cannot be in past
```

#### **ProjectMember**
```csharp
Properties:
- Id: int
- JoinedAt: DateTime
- Role: MemberRole [Member, ProjectManager, Admin]
- ProjectId: int [FK]
- UserId: string [FK]

Navigation:
- Project: Project
- User: ApplicationUser
```

#### **Notification**
```csharp
Properties:
- Id: int
- Message: string
- Link: string?
- IsRead: bool
- CreatedAt: DateTime
- UserId: string [FK]
- TaskId: int? [FK]

Navigation:
- User: ApplicationUser
- Task: ProjectTask?
```

#### **ActivityLog**
```csharp
Properties:
- Id: int
- Action: string [e.g., "moved task", "added member"]
- EntityType: string [e.g., "Task", "Project"]
- EntityId: int?
- CreatedAt: DateTime
- UserId: string [FK]
- ProjectId: int? [FK]

Navigation:
- User: ApplicationUser
- Project: Project?
```

### **MVC Models** (`TeamFlow.MVC/Models/`)

#### **ErrorViewModel**
```csharp
Properties:
- RequestId: string
- ShowRequestId: bool
```
Used for error page display with tracking information.

---

## 5. Services

### **ProjectService** (`TeamFlow.Service/Services/`)
**Interface:** `IProjectService`

#### Methods:
- `GetUserProjectsAsync(string userId)` → `IEnumerable<Project>`
  - Retrieves all projects where user is a member

- `GetProjectDetailsAsync(int projectId)` → `Project?`
  - Gets project with members loaded

- `GetProjectDetailsWithTasksAsync(int projectId)` → `Project?`
  - Gets project with members and tasks (eager loaded)

- `CreateProjectAsync(Project project, string creatorId)` → `Task`
  - Creates project with creator as Admin member
  - Sets status to Active and timestamps

- `UpdateProjectAsync(Project project)` → `Task`
  - Updates project properties

- `DeleteProjectAsync(int projectId)` → `Task`
  - Soft/hard delete of project

- `IsUserMemberAsync(int projectId, string userId)` → `bool`
  - Checks if user is project member

- `GetProjectByIdAsync(int projectId)` → `Project?`
  - Gets project with members

- `AddMemberAsync(int projectId, string userId, MemberRole role)` → `Task`
  - Adds member to project (prevents duplicates)

- `RemoveMemberAsync(int projectId, string userId)` → `Task`
  - Removes member from project

- `GetProjectMembersAsync(int projectId)` → `IEnumerable<ProjectMember>`
  - Gets members with user details

- `IsUserProjectManagerInProjectAsync(int projectId, string userId)` → `bool`
  - Checks elevated permissions

- `GetUserRoleInProjectAsync(int projectId, string userId)` → `MemberRole`
  - Returns user's role in specific project

---

### **TaskService** (`TeamFlow.Service/Services/`)
**Interface:** `ITaskService`

#### Methods:
- `GetProjectTasksAsync(int projectId)` → `IEnumerable<ProjectTask>`
  - Gets all tasks in a project

- `GetTaskDetailsAsync(int taskId)` → `ProjectTask?`
  - Gets single task details

- `CreateTaskAsync(ProjectTask task)` → `Task`
  - Creates task with ToDo status

- `UpdateTaskAsync(ProjectTask task)` → `Task`
  - Updates task properties

- `DeleteTaskAsync(int taskId)` → `Task`
  - Deletes task

- `UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status)` → `Task`
  - Updates task status (ToDo/InProgress/InReview/Done)

- `AssignTaskAsync(int taskId, string userId)` → `Task`
  - Assigns task to user and sends notification

- `GetTasksByUserIdAsync(string userId)` → `IEnumerable<ProjectTask>`
  - Gets tasks assigned to user

- `GetUserTasksAsync(string userId)` → `IEnumerable<ProjectTask>`
  - Gets user's project tasks (created + assigned)

- `CanUserEditTaskAsync(int taskId, string userId, string userRole, MemberRole memberRole)` → `bool`
  - Authorization check for task editing

---

### **NotificationService** (`TeamFlow.Service/Services/`)
**Interface:** `INotificationService`

#### Methods:
- `GetUserNotificationsAsync(string userId)` → `IEnumerable<Notification>`
  - Gets user's notifications

- `GetUnreadCountAsync(string userId)` → `int`
  - Gets count of unread notifications

- `CreateNotificationAsync(Notification notification)` → `Task`
  - Creates new notification with current timestamp and IsRead=false

- `MarkAsReadAsync(int notificationId)` → `Task`
  - Marks single notification as read

- `MarkAllAsReadAsync(string userId)` → `Task`
  - Marks all user notifications as read

---

### **EmailService** (`TeamFlow.Service/Services/`)
**Interface:** `IEmailService`

#### Configuration:
- SMTP Host: smtp.gmail.com (configurable)
- Port: 587 (TLS)
- Credentials: From appsettings.json
- Sender: "noreply@teamflow.com" (default)

#### Methods:
- `SendEmailAsync(string email, string subject, string htmlBody)` → `bool`
  - Sends HTML email via SMTP
  - Silently succeeds in development if credentials not configured
  - Logs errors to debug output
  - Handles exceptions gracefully

- `SendInvitationAsync(string email, string inviterName, string role)` → `bool`
  - Sends team member invitation email
  - Includes HTML template with branded styling
  - Blue gradient header (#004354-#005c72)
  - Call-to-action button

#### Error Handling:
- Network errors logged to Debug output
- Dev environment: Skips sending if credentials empty
- Prod environment: Attempts sending (may throw)

---

### **ActivityLogService** (`TeamFlow.Service/Services/`)
**Interface:** `IActivityLogService`

#### Methods:
- `LogActivityAsync(string userId, string action, string entityType, int? entityId, int? projectId)` → `Task`
  - Records user activity (create, update, delete, move operations)
  - Doesn't throw on errors (silent fail)
  - Used for audit trails and activity feeds

- `GetUserActivityAsync(string userId)` → `IEnumerable<ActivityLog>`
  - Gets all user's activities sorted by date descending
  - Error handling: Returns empty enumerable

- `GetProjectActivityAsync(int projectId)` → `IEnumerable<ActivityLog>`
  - Gets all project's activities
  - Sorted by date descending

- `GetActivityByIdAsync(int id)` → `ActivityLog?`
  - Gets single activity record

#### Design:
- Non-blocking: Logging failures don't break main application flow
- Try-catch all methods
- Used for audit trails, activity feeds, user action tracking

---

## 6. Program.cs Configuration

**File:** `TeamFlow.MVC/TeamFlow.MVC/Program.cs`

### 6.1 Services Registration

#### Database Context
```csharp
builder.Services.AddDbContext<TeamFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```
- Uses SQL Server
- Connection string: "DefaultConnection" from appsettings
- Database: TeamFlowDBF

#### Identity Configuration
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

**Password Policy:**
- Minimum length: 6 characters
- Must contain at least 1 digit
- Uppercase letters: Not required
- Special characters: Not required
- Email confirmation: Not required

#### Cookie Configuration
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

**Cookie Settings:**
- Session duration: 7 days
- Sliding expiration enabled (extends on each request)
- Auto-redirect to login on unauthorized access

#### Repository Registrations
```csharp
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
```

#### Service Registrations
```csharp
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
```

#### SignalR
```csharp
builder.Services.AddSignalR();
```
Enables real-time communications via WebSockets

#### MVC
```csharp
builder.Services.AddControllersWithViews();
```

### 6.2 Application Build & Middleware Pipeline

```csharp
var app = builder.Build();
```

#### Role Seeding
Runs on startup to ensure roles exist:
```
Roles: "Admin", "ProjectManager", "Member"
```

Optional: Creates admin user if email doesn't exist (admin@teamflow.com)

#### Exception Handling
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
```

#### Middleware Pipeline
```csharp
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();  // ⚠️ MUST be before Authorization
app.UseAuthorization();
```

#### Route Mapping
```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");
```

**Default Route:** `Home/Index`

---

## 7. appsettings.json Configuration

**File:** `TeamFlow.MVC/TeamFlow.MVC/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=TeamFlowDBF;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "SmtpUsername": "",
    "SmtpPassword": "",
    "SenderEmail": "noreply@teamflow.com",
    "SenderName": "TeamFlow"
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

### 7.1 Connection Strings
| Setting | Value |
|---------|-------|
| Server | `.` (Local machine) |
| Database | `TeamFlowDBF` |
| Auth | Windows Authentication (Trusted Connection) |
| SSL | TrustServerCertificate=True |

### 7.2 Email Settings
| Setting | Value | Notes |
|---------|-------|-------|
| SmtpHost | smtp.gmail.com | Configurable |
| SmtpPort | 587 | TLS Port |
| SmtpUsername | `""` | **Empty - must configure** |
| SmtpPassword | `""` | **Empty - must configure** |
| SenderEmail | noreply@teamflow.com | From address |
| SenderName | TeamFlow | From display name |

**Status:** Email not configured in development. Must add credentials to enable email sending.

### 7.3 Logging
- Default Level: Information
- ASP.NET Core Framework: Warning (reduces noise)

### 7.4 CORS
- AllowedHosts: `*` (Allow all hosts - should restrict in production)

---

## 8. Authentication Views

### **Login.cshtml**
**Location:** `Views/Account/Login.cshtml`

#### Features:
- Email input field (required)
- Password input field (required)
- Remember Me checkbox
- Form submission with anti-forgery token
- Error messages display
- Link to registration page
- Support for returnUrl parameter (redirect after login)

#### Flow:
1. Anonymous user navigates to `/Account/Login`
2. If already authenticated → redirects to Home/Index
3. Displays login form
4. POST with credentials
5. On success → redirects to returnUrl or Home/Index
6. On failure → displays error message

---

### **Register.cshtml**
**Location:** `Views/Account/Register.cshtml`

#### Fields:
- Full Name (text input)
- Email (email input)
- Username (text input)
- Password (password input)
- Confirm Password (password input)
- Avatar URL (optional)

#### Validation (Server-side):
- Email must not already be registered
- Username must be unique
- Password must match confirm password
- Password requirements: 6+ chars, 1 digit

#### Process:
1. Anonymous user navigates to `/Account/Register`
2. If already authenticated → redirects to Home/Index
3. Displays registration form
4. POST with user data
5. Creates new user with role: "Member"
6. Sets AvatarUrl to default if not provided
7. Auto-signs in user
8. Redirects to Home/Index
9. Shows success message: "Welcome {FullName}! Your account has been created successfully."

---

### **AccessDenied.cshtml**
**Location:** `Views/Account/AccessDenied.cshtml`

#### Purpose:
- Displays when user lacks required role/permissions
- Configured in cookie options: `/Account/AccessDenied`

#### Content:
- Error message
- Navigation back options
- Links to home or request access

---

### **Profile.cshtml**
**Location:** `Views/Account/Profile.cshtml`

#### Displays:
- User FullName
- Email address
- Avatar image
- Bio (if exists)
- System roles (Admin, ProjectManager, Member)
- Last seen timestamp
- Account created date

#### Conditional Features:
- **Own Profile:** Shows "Edit Profile" button
- **Admin Viewing Others:** Shows role edit link
- **Non-Owner Non-Admin:** Forbidden (403)

---

### **EditProfile.cshtml**
**Location:** `Views/Account/EditProfile.cshtml`

#### Editable Fields:
- Full Name (text input)
- Bio (textarea)
- Avatar URL (text input for image URL)

#### Features:
- Avatar preview
- Character count for bio
- Save/Cancel buttons
- Form validation
- Anti-forgery token

---

### **Summary: Authentication Flow**

```
┌─────────────────────────────────────────────────┐
│ Anonymous User Visits App                       │
└──────────────┬──────────────────────────────────┘
               │
        ┌──────▼────────┐
        │ Authenticated?│
        └──────┬─────┬──┘
               │ Y   │ N
         ┌─────▼─┐   └──────────────────┐
    ┌────┤Home   │                      │
    │    │Index  │                  ┌───▼──────────┐
    │    └───────┘                  │ /Account/Login
    │                               │ /Account/Register
    │                               └────────────────┘
    │                                 │        │
    │                         SUCCESS  │        │ LOGIN/REG
    └──────────────────────────────────┘        │
                                                 │
                                         ┌───────▼──────────┐
                                         │ User Dashboard   │
                                         │ Home/Index       │
                                         └──────────────────┘
```

---

## 9. Enums

### **MemberRole** (`TeamFlow.Core/Enums/MemberRole.cs`)
```csharp
enum MemberRole
{
    Member,           // Standard team member
    ProjectManager,   // Can manage project tasks & members
    Admin            // Full project control
}
```

### **ProjectStatus** (`TeamFlow.Core/Enums/ProjectStatus.cs`)
```csharp
enum ProjectStatus
{
    Active,
    Completed,
    OnHold
}
```

### **ProjectTaskStatus** (`TeamFlow.Core/Enums/ProjectTaskStatus.cs`)
```csharp
enum ProjectTaskStatus
{
    ToDo,
    InProgress,
    InReview,
    Done
}
```

### **TaskPriority** (`TeamFlow.Core/Enums/TaskPriority.cs`)
```csharp
enum TaskPriority
{
    Low,
    Medium,
    High
}
```

---

## 10. Key Architectural Patterns

### **Dependency Injection**
- Services injected via constructor
- All repositories and services registered in Program.cs
- Scoped lifetime for business operations (per-request)

### **Repository Pattern**
- Generic repository for common CRUD operations
- Specialized repositories for complex queries
- Data access layer isolated from business logic

### **Service Layer**
- Business logic encapsulated in services
- Repositories consumed by services
- Controllers depend on services, not repositories

### **Real-Time Communications**
- SignalR for live task/notification updates
- Two group types:
  1. Private user groups (userId)
  2. Project groups (project-{id})

### **Authorization**
- Role-based (RBAC): Admin, ProjectManager, Member
- Attribute-based: `[Authorize(Roles = "...")]`
- Custom checks in services (`IsUserProjectManagerInProjectAsync`)

### **Activity Tracking**
- All major operations logged via `IActivityLogService`
- Non-blocking (failures don't affect operation)
- Used for audit trail and activity feeds

---

## 11. Database Schema Reference

### **Key Relationships**

```
ApplicationUser (1) ──── (many) ProjectMember
       │
       ├──── (many) ProjectTask (AssignedTo)
       ├──── (many) ProjectTask (CreatedBy)
       ├──── (many) Notification
       └──── (many) ActivityLog

Project (1) ──── (many) ProjectMember
    │
    ├──── (many) ProjectTask
    └──── (many) ActivityLog

ProjectTask (1) ──── (many) Notification
```

### **Key Tables**
- AspNetUsers (Identity table)
- AspNetRoles
- AspNetUserRoles (join table)
- Projects
- ProjectMembers
- ProjectTasks
- Notifications
- ActivityLogs

---

## 12. Current Limitations & TODOs

Based on code comments in Program.cs:

1. **Second Hub** - ProjectHub commented out:
   ```csharp
   // app.MapHub<ProjectHub>("/projectHub");
   ```
   Implementation pending

2. **Email Configuration** - SMTP credentials empty in appsettings (development only)

3. **Entity Validation** - Server-side validation present but could add client-side validators

---

## 13. Deployment Considerations

- **Database:** SQL Server required
- **Authentication:** Windows Identity or Azure AD compatible
- **Email:** Requires SMTP credentials (Gmail or other provider)
- **Real-time:** SignalR requires WebSocket support
- **CORS:** Currently allows all hosts - restrict in production
- **HTTPS:** Enforced outside development environment
- **Trust Cert:** Currently trusts server certificate (unsafe in production)

---

**Generated:** March 30, 2026  
**Project Version:** 1.0  
**Framework:** .NET 10.0 (ASP.NET Core)
