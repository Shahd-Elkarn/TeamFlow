# 🧪 TeamFlow Authorization - Testing Guide

## ✅ الـ Complete Flow Test

### **المرحلة 0: الإعداد الأولي**

```
Database يحتاج:
✓ Roles مُزراعة: Admin, ProjectManager, Member
✓ Users جدول موجود
✓ ProjectMembers جدول موجود
```

---

## 🧑‍💼 **Scenario 1: Admin User**

### **1. Register User #1 كـ Admin**

```
1. Go to /Account/Register
2. Create user:
   - FullName: "Ahmed Admin"
   - Email: "admin@teamflow.com"
   - Password: "Password123"
   - Click Register

✅ Result: 
   - User created
   - Global Role = "Member" (default at registration)
   - Redirected to /Home/Index
```

### **2. Convert User #1 to Admin (Manual - First Time)**

في الـ Database أو via Program.cs seed data:
```csharp
// عند أول run - في Program.cs بعد role creation
var admin = await userManager.FindByEmailAsync("admin@teamflow.com");
if (admin != null)
{
    await userManager.AddToRoleAsync(admin, "Admin");
}
```

أو يدويل عن طريق:
```sql
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES (admin_user_id, admin_role_id)
```

### **3. Admin يدخل لـ Admin Panel**

```
1. Click الـ Sidebar → "Admin Panel" (يظهر فقط للـ Admin)
2. Go to /Admin/Dashboard

✅ Result:
   - يشوف إحصائيات: 
     • Total Users: X
     • Admins: 1
     • Project Managers: 0
     • Members: X
   - زر "Manage Users & Roles"
```

### **4. Admin ينشئ Project Manager من UI**

```
1. Click "Manage Users & Roles"
2. Go to /Admin/Users
3. Search for another user (اللي تم register قبل كده)
4. Click "Edit Roles"
5. Check الـ checkbox بتاع "ProjectManager"
6. Click "Save Changes"

✅ Result:
   - TempData["Success"] يظهر
   - User الآن بـ Global Role = "ProjectManager"
   - في الـ /Admin/Users بيشوف الـ role الجديد
```

### **5. Admin ينشئ مشروع**

```
1. Go to /Projects/Index
2. Click "New Project"
3. Fill:
   - Name: "Website Redesign"
   - Description: "Redesign our company website"
   - Start Date: Today
   - End Date: +30 days
4. Click Create

✅ Result:
   - Redirected to /Projects/Index
   - المشروع يظهر في الـ List
   - Admin صار "Admin" في هذا المشروع (ProjectMember.Role = Admin)
```

### **6. Admin يضيف Project Manager كـ عضو**

```
1. Click على المشروع → /Project/Details/1
2. Scroll لـ "Team Members"
3. يشوف زرار "Add Member" (يظهر للـ Admin)
4. اختر َUser من الـ dropdown
5. اختر Role: "ProjectManager"
6. Click "Add"

✅ Result:
   - User اتضاف للمشروع بـ ProjectMember.Role = "ProjectManager"
   - إشعار يتبعت له
   - هو الآن يقدر ينشئ مهام
```

---

## 👨‍💼 **Scenario 2: Project Manager**

### **1. PM يدخل النظام**

```
Go to /Account/Login
Email: projectmanager@teamflow.com
Password: Password123

✅ Result:
   - Global Role = "ProjectManager"
   - في الـ Sidebar يشوف:
     ✓ Projects
     ✓ Tasks
     ✓ Team
     ✓ Analytics
     ✓ "New Project" button
   - لا يشوف "Admin Panel"
```

### **2. PM يفتح Dashboard**

```
1. Go to /Home/Index

✅ Result:
   - يشوف Dashboard
   - Stats: Projects, Tasks, Team Members
   - Upcoming Tasks
```

### **3. PM يعدّل مشروع**

```
1. Go to /Projects/Details/1
2. Click "Edit"

✅ Result:
   - يقدر يعدّل الاسم والوصف والتواريخ
   - لكن ما يقدر يحذف (فقط Admin يقدر)
```

### **4. PM ينشئ مهمة جديدة**

```
1. From /Project/Details/1
2. Click "Go to Kanban"
3. Click "New Task"

✅ Result:
   - Form يظهر
   - يملي: Title, Description, Priority, Due Date
   - يعين لـ member من الـ dropdownlist
4. Click Create

✅ Result:
   - Task ينضاف في Kanban - To Do column
   - إشعار بتاع Assigned user
   - Task يظهر في Kanban
```

### **5. PM يسحب الـ Task (Drag & Drop)**

```
1. في الـ Kanban Board
2. Drag Card من "To Do" لـ "In Progress"

✅ Result:
   - AJAX Request يروح للـ Server
   - /Task/UpdateStatus
   - في الـ Database: Status = "InProgress"
   - كل العملاء الآخرين في نفس المشروع يشوفوا الحركة
   - Toast: "Task moved to In Progress"
```

### **6. PM يزيل عضو من المشروع**

```
1. Go to /Project/Details/1
2. Scroll لـ "Team Members"
3. يفتح ميني على الـ member → "Remove"
4. Click confirm

✅ Result:
   - Member اتشال من المشروع
   - لا يقدر يشوف الـ Kanban بتاع المشروع ده
```

---

## 👤 **Scenario 3: Regular Member**

### **1. Member يدخل النظام**

```
Go to /Account/Login
Email: member@teamflow.com
Password: Password123

✅ Result:
   - Global Role = "Member"
   - في الـ Sidebar يشوف بس:
     ✓ Projects
     ✓ Tasks
     ✓ Team
   - ما يشوف:
     ✗ "New Project" button
     ✗ "Analytics" link
     ✗ "Admin Panel"
```

### **2. Member يفتح Projects**

```
Go to /Projects/Index

✅ Result:
   - يشوف بس المشاريع الـLي هو عضو فيها
   - ما يشوف "New Project" button
```

### **3. Member يفتح مشروع**

```
Click on a project → /Project/Details/1

✅ Result:
   - يشوف معلومات المشروع
   - يشوف الأعضاء
   - لا يشوف:
     ✗ "Edit" button
     ✗ "Delete" button
     ✗ "Add Member" form
   - كل الأزرار الـLي تحتاج صلاحيات مخفية
```

### **4. Member يفتح Kanban**

```
From /Project/Details/1
Click "Go to Kanban"

✅ Result:
   - يشوف Kanban Board
   - يشوف بس المهام المعينة ليه
   - ما يشوف "New Task" button
   - يقدر يسحب مهامه بس من column لـ column (Drag & Drop)
```

### **5. Member يحاول ينشئ مهمة (يدويل)**

```
Try to access: /Task/Create?projectId=1

✅ Result:
   - Forbid() response
   - Redirect لـ /Account/AccessDenied
   - Message: "You don't have permission"
```

### **6. Member يسحب مهمة من To Do لـ Done**

```
في الـ Kanban:
Drag Card من "To Do" لـ "Done"

✅ Result:
   - AJAX يروح للـ Server
   - Authorization check:
     ✓ Task.AssignedToId == UserId? → Check
   - Task Status اتحدث
   - الكل في المشروع يشوفوا الحركة في الـ Real-time
```

---

## 🔐 **Authorization Tests - الـ Security Checks**

### **Test 1: Member يحاول يحذف Task**

```
URL Hacking: POST /Task/Delete/5?projectId=1

✅ Expected:
   - Server check: CanUserDeleteTaskAsync
   - Member role → return false
   - Forbid() response
   - Redirect لـ /Account/AccessDenied
   - ✗ Task NOT deleted
```

### **Test 2: Member يحاول يعدّل مهمة غير معينة له**

```
POST /Task/Edit/10 (task assigned to someone else)

✅ Expected:
   - CanUserEditTaskAsync check
   - Member && task not assigned to him → return false
   - Forbid()
   - ✗ Task NOT updated
```

### **Test 3: PM يحاول يحذف مشروع (ما عنده صلاحية)**

```
POST /Project/Delete/1

✅ Expected:
   - [Authorize(Roles = "Admin")] check
   - PM role → fail authorization
   - Forbid()
   - ✗ Project NOT deleted
```

### **Test 4: Admin يحذف مشروع (يقدر)**

```
POST /Project/Delete/1

✅ Expected:
   - [Authorize(Roles = "Admin")] check → pass
   - Project اتحذف
   - TempData["Success"] = "Project deleted"
   - Redirect لـ /Projects/Index
```

---

## 📊 **Role-Based Access Matrix - Final Verification**

```
═══════════════════════════════════════════════════════════════════

                              ADMIN    PM      MEMBER
View Projects                  ✓       ✓       ✓ (own)
Create Project                 ✓       ✓       ✗
Edit Project                   ✓       ✓       ✗
Delete Project                 ✓       ✗       ✗
View Project Details           ✓       ✓       ✓ (member)
Add Member                      ✓       ✓       ✗
Remove Member                   ✓       ✓       ✗
View Kanban                     ✓       ✓       ✓
Create Task                     ✓       ✓       ✗
Edit Any Task                   ✓       ✓       ✗
Edit Own Task                   ✓       ✓       ✓
Delete Task                     ✓       ✓       ✗
Drag Task (any)                 ✓       ✓       ✗
Drag Task (own)                 ✓       ✓       ✓
View Analytics                  ✓       ✓       ✗
Admin Panel                     ✓       ✗       ✗
Change User Roles              ✓       ✗       ✗

═══════════════════════════════════════════════════════════════════
```

---

## 🚀 **Quick Testing Checklist**

### **Setup**
- [ ] Database migrations done
- [ ] Roles seeded
- [ ] 3 test users created

### **Admin Tests**
- [ ] Can access Admin Panel
- [ ] Can change user roles via UI
- [ ] Can delete projects
- [ ] Can see Analytics
- [ ] Can add/remove members

### **PM Tests**
- [ ] Cannot access Admin Panel
- [ ] Can create projects
- [ ] Can create tasks
- [ ] Can edit tasks
- [ ] Can add/remove members
- [ ] Cannot delete projects
- [ ] Can see Analytics

### **Member Tests**
- [ ] Cannot access Admin Panel
- [ ] Cannot see "New Project" button
- [ ] Cannot see "Create Task" button
- [ ] Can only see own projects
- [ ] Can only drag own tasks
- [ ] Cannot see Analytics
- [ ] Proper Forbid() on unauthorized actions

---

## 🐛 **Common Issues & Fixes**

### **Issue: Member can still see "New Project" button**
```
Fix: Check _Sidebar.cshtml line with @if (User.IsInRole("Admin"))
     Make sure it's properly checking the role
```

### **Issue: Task doesn't update in real-time**
```
Fix: Check NotificationHub is configured in Program.cs
     Check SignalR connection in JavaScript
```

### **Issue: Role change doesn't take effect**
```
Fix: User needs to Re-login for claims to refresh
     Or implement SignalR role change notification
```

### **Issue: Database constraint error when deleting project**
```
Fix: Check cascading deletes in migrations
     ProjectMembers should cascade delete with Project
```

---

## ✨ **Success Indicators**

When everything is working:

1. ✅ UI buttons disappear based on roles (no Forbid pages)
2. ✅ Server-side authorization enforces access
3. ✅ Real-time updates via SignalR
4. ✅ Proper error messages in TempData
5. ✅ Admin can manage all users
6. ✅ PM can create and manage projects
7. ✅ Member can only interact with assigned tasks
