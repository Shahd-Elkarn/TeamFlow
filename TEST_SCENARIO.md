# TeamFlow - Comprehensive Test Scenario
**Version:** 1.0  
**Date:** March 30, 2026  
**Test Environment:** Local Development

---

## 🎯 Test Objectives
1. Validate Material Design 3 UI implementation
2. Verify role-based authorization system
3. Test user profile management & avatar upload
4. Confirm responsive design across devices
5. Validate form validation and error handling
6. Test authorization flow and access control

---

## 👥 Test User Setup

### Create 4 Test Users
Before running tests, register these users:

| Username | Email | Password | Assigned Role | Purpose |
|----------|-------|----------|----------------|---------|
| admin_user | admin@test.com | Admin@123 | Admin | System administrator |
| pm_user | pm@test.com | PM@123 | ProjectManager | Project manager |
| member1 | member1@test.com | Member@123 | Member | Regular member |
| member2 | member2@test.com | Member@123 | Member | Regular member |

**Setup Instructions:**
1. Launch application
2. Register all 4 users via `/Account/Register`
3. Manually assign roles to admin_user & pm_user (SQL or seeding)
4. All users will have Member role by default

---

## 📋 Test Cases

### Section 1: Authentication & Login

#### Test 1.1 - User Registration
**Precondition:** Application running at `https://localhost:5001`  
**Steps:**
1. Navigate to `/Account/Register`
2. Fill form with: Full Name, Username, Email, Password, Confirm Password
3. Click "Register"

**Expected Result:**
- ✅ User created successfully
- ✅ Automatically logged in
- ✅ Redirected to Home/Dashboard
- ✅ User has default "Member" role

**Verification:**
```
Check: Profile shows new user details
Check: Navigation shows user avatar/name
```

---

#### Test 1.2 - Login with Valid Credentials
**Precondition:** User account exists  
**Steps:**
1. Navigate to `/Account/Login`
2. Enter email: `member1@test.com`
3. Enter password: `Member@123`
4. Check "Remember me"
5. Click "Login"

**Expected Result:**
- ✅ Login successful
- ✅ Redirected to Home page
- ✅ Success message: "Welcome back, [User Name]!"
- ✅ User stays logged in after browser close

---

#### Test 1.3 - Login with Invalid Credentials
**Steps:**
1. Navigate to `/Account/Login`
2. Enter email: `member1@test.com`
3. Enter password: `WrongPassword123`
4. Click "Login"

**Expected Result:**
- ✅ Error message: "Invalid email or password"
- ✅ User not logged in
- ✅ Stays on Login page

---

### Section 2: User Profile Management

#### Test 2.1 - View Own Profile
**Precondition:** Logged in as `member1`  
**Steps:**
1. Navigate to `/Account/Profile` or click profile avatar in nav
2. View all profile information

**Expected Result:**
- ✅ Profile displays: Avatar, Full Name, Email, Bio, Roles
- ✅ Shows "Member Since" date (creation date)
- ✅ Shows "Last Updated" date
- ✅ "Edit Profile" button visible
- ✅ Back button works correctly

**Verification:**
```
UI Elements Present:
- Avatar image or initials badge
- Full name in large text
- Email address displayed
- Bio section (if filled)
- Role badges with colors
- Account creation timestamp
- Edit button
```

---

#### Test 2.2 - View Another User's Profile (as Member)
**Precondition:** Logged in as `member1`  
**Steps:**
1. Navigate to `/Account/Profile?userId=[admin_user_id]`
2. View admin user's profile

**Expected Result:**
- ✅ Can view public profile info
- ✅ "Edit Profile" button NOT visible
- ✅ See their roles (Admin badge)
- ✅ Cannot modify their info

---

#### Test 2.3 - View Another User's Profile (as Admin)
**Precondition:** Logged in as `admin_user`  
**Steps:**
1. Navigate to another user's profile
2. View their complete information

**Expected Result:**
- ✅ Can see all profile information
- ✅ "Role Information" section visible (Admin only)
- ✅ Shows role descriptions
- ✅ See their current role assignments

---

### Section 3: Edit Profile

#### Test 3.1 - Update Full Name & Email
**Precondition:** Logged in as `member1`  
**Steps:**
1. Click "Edit Profile" button
2. Change Full Name to "John Updated"
3. Keep Email as is
4. Click "Save Changes"

**Expected Result:**
- ✅ Form validates successfully
- ✅ Changes saved
- ✅ Success message displays
- ✅ Redirected to Profile view
- ✅ New name reflected in UI

---

#### Test 3.2 - Update Bio
**Precondition:** On EditProfile page as `member1`  
**Steps:**
1. Click in Bio field
2. Enter text: "I'm a software developer passionate about teamwork"
3. Click "Save Changes"

**Expected Result:**
- ✅ Bio saved (max 500 chars enforced)
- ✅ Displayed on Profile page
- ✅ Success notification shown

---

#### Test 3.3 - Admin-Only Role Information
**Precondition:** Logged in as `admin_user`  
**Steps:**
1. Go to another user's Profile page
2. Look for "Role Information" section

**Expected Result:**
- ✅ Role Information section visible
- ✅ Shows each role with icon
- ✅ Displays role descriptions
- ✅ Only visible to admins

**Check Member can't see:**
- Log in as `member1`
- View admin's profile
- Role Information section NOT visible

---

### Section 4: Avatar Upload & Management

#### Test 4.1 - Upload Valid Avatar (JPG)
**Precondition:** On EditProfile page as `member1`  
**Steps:**
1. Click "Choose File" button in Avatar section
2. Select a JPG image (< 2MB)
3. Click "Save Changes"

**Expected Result:**
- ✅ File uploaded successfully
- ✅ Avatar preview shows new image
- ✅ Path: `/uploads/avatars/[userId]_[guid].jpg`
- ✅ Profile page shows new avatar
- ✅ Navigation bar shows new avatar

**Verification:**
```
Check: File saved in wwwroot/uploads/avatars/
Check: Filename format: userId_GUID.jpg
Check: Avatar displays across application
```

---

#### Test 4.2 - Upload Valid Avatar (PNG)
**Steps:**
1. Upload PNG image file
2. Submit form

**Expected Result:**
- ✅ PNG accepted and processed
- ✅ Filename: `.png` extension

---

#### Test 4.3 - Reject Avatar File Too Large (> 2MB)
**Steps:**
1. Try upload image > 2MB
2. Submit form

**Expected Result:**
- ❌ Error: "Avatar must be less than 2MB"
- ✅ Form not submitted

---

#### Test 4.4 - Reject Invalid File Type (PDF)
**Steps:**
1. Try upload PDF file
2. Submit form

**Expected Result:**
- ❌ Error: "Avatar must be a valid image (JPEG, PNG, GIF)"
- ✅ Form not submitted

---

#### Test 4.5 - Avatar Preview
**Steps:**
1. On EditProfile page
2. Current avatar displays on left side
3. Upload new avatar
4. Preview appears before saving

**Expected Result:**
- ✅ Current avatar shows as thumbnail
- ✅ Preview updates on file selection
- ✅ Fallback shows if no avatar
- ✅ Profile page reflects change after save

---

### Section 5: Password Change

#### Test 5.1 - Change Password Successfully
**Precondition:** On EditProfile page as `member1`  
**Steps:**
1. Leave Full Name & Email unchanged
2. Enter New Password: `NewPass@123`
3. Enter Confirm Password: `NewPass@123`
4. Click "Save Changes"

**Expected Result:**
- ✅ Password changed successfully
- ✅ Success message: "Profile updated successfully!"
- ✅ No error messages

**Verification:**
1. Log out (Logout button in nav)
2. Log in with new password
3. Login succeeds with `NewPass@123`

---

#### Test 5.2 - Password Mismatch Error
**Steps:**
1. Enter New Password: `NewPass@123`
2. Enter Confirm Password: `DifferentPass@123`
3. Click "Save Changes"

**Expected Result:**
- ❌ Error: "Passwords do not match"
- ✅ Form not submitted

---

#### Test 5.3 - Password Too Short
**Steps:**
1. Enter New Password: `short` (< 6 chars)
2. Enter Confirm Password: `short`
3. Click "Save Changes"

**Expected Result:**
- ❌ Error: "Password must be between 6 and 20 characters"
- ✅ Form validation prevents submission

---

### Section 6: Form Validation

#### Test 6.1 - Required Field Validation
**Precondition:** On EditProfile page  
**Steps:**
1. Clear Full Name field
2. Click "Save Changes"

**Expected Result:**
- ❌ Validation error: "Full name is required"
- ✅ Form marked as invalid
- ✅ Submit button disabled/prevented

---

#### Test 6.2 - Email Validation
**Steps:**
1. Enter invalid email: `notanemail`
2. Click "Save Changes"

**Expected Result:**
- ❌ Validation error: "Invalid email address"
- ✅ Form rejected

---

#### Test 6.3 - Email Already in Use
**Precondition:** `admin_user` has email `admin@test.com`  
**Steps:**
1. Log in as `member1`
2. On EditProfile, change email to `admin@test.com`
3. Click "Save Changes"

**Expected Result:**
- ❌ Error: "This email is already in use"
- ✅ Email not changed
- ✅ Form stays on Edit page

---

#### Test 6.4 - Bio Character Limit
**Steps:**
1. Enter bio > 500 characters
2. Click "Save Changes"

**Expected Result:**
- ❌ Validation error: "Bio cannot exceed 500 characters"
- ✅ Form validation enforced

---

### Section 7: Dashboard (Home Page)

#### Test 7.1 - Dashboard Loads for Authenticated User
**Precondition:** Logged in as any user  
**Steps:**
1. Click Home in navigation
2. Navigate to / or /Home

**Expected Result:**
- ✅ Dashboard displays
- ✅ Welcome banner: "Welcome back, [User Name]"
- ✅ Current date shows
- ✅ All sections load without errors

---

#### Test 7.2 - Dashboard Requires Authentication
**Precondition:** Logged out  
**Steps:**
1. Navigate to `/Home` or `/`

**Expected Result:**
- ✅ Redirected to Login page
- ✅ Not accessible without authentication

---

#### Test 7.3 - Stats Cards Display
**Precondition:** On Dashboard  
**Steps:**
1. Look for three stat cards: Projects, Tasks, Pending Tasks
2. Verify counts display

**Expected Result:**
- ✅ Three cards visible
- ✅ Numbers match actual data
- ✅ Icons display correctly

---

#### Test 7.4 - Recent Projects Section
**Precondition:** Projects exist in system  
**Steps:**
1. Scroll to "Recent Projects" section
2. Verify project cards show

**Expected Result:**
- ✅ Project cards display with: Name, Description, Member count
- ✅ Click opens project details
- ✅ Progress bar shows completion %

---

#### Test 7.5 - Team Members Grid
**Steps:**
1. Look for "Team Members" section
2. Verify member avatars/names display

**Expected Result:**
- ✅ Grid layout shows members
- ✅ Avatars or initials display
- ✅ Member names visible
- ✅ Click opens member profile

---

#### Test 7.6 - Activity Timeline
**Steps:**
1. Look for "Recent Activities" timeline
2. Verify activities display

**Expected Result:**
- ✅ Timeline shows recent actions
- ✅ Timestamps display
- ✅ Activity descriptions clear
- ✅ Icons match action types

---

### Section 8: Responsive Design

#### Test 8.1 - Mobile View (375px width)
**Setup:** Browser DevTools → Device Emulation → iPhone SE

**Steps:**
1. Open each page at mobile width
2. Check all elements display correctly
3. Test form field sizes
4. Verify navigation responsive

**Expected Result:**
- ✅ Single column layout
- ✅ Full-width inputs
- ✅ Buttons touch-friendly (48px min)
- ✅ No horizontal scrolling
- ✅ Images scale properly

**Pages to Test:**
- Dashboard
- Profile
- EditProfile
- Login
- Register

---

#### Test 8.2 - Tablet View (768px width)
**Setup:** DevTools → iPad

**Steps:**
1. Open pages at tablet width
2. Check 2-column grid layouts
3. Verify spacing

**Expected Result:**
- ✅ 2-column grid layouts
- ✅ Proper spacing maintained
- ✅ No overflow

---

#### Test 8.3 - Desktop View (1920px+ width)
**Steps:**
1. Open at full desktop width
2. Check maximum width constraints
3. Verify 3+ column layouts

**Expected Result:**
- ✅ 3+ column grids active
- ✅ Max-width enforced (usually 1400px)
- ✅ Centered layout

---

### Section 9: Authorization & Access Control

#### Test 9.1 - Unauthorized Access to AdminController
**Precondition:** Logged in as `member1`  
**Steps:**
1. Try navigating to `/Analytics` or admin-only route
2. Observe behavior

**Expected Result:**
- ✅ Redirected to `/Account/AccessDenied`
- ✅ Error message displayed
- ✅ Cannot access admin features

---

#### Test 9.2 - Admin Can Access Analytics
**Precondition:** Logged in as `admin_user`  
**Steps:**
1. Navigate to `/Analytics`

**Expected Result:**
- ✅ Analytics page loads
- ✅ Admin-only data visible
- ✅ Charts/reports display

---

#### Test 9.3 - Project Manager Can Access Analytics
**Precondition:** Logged in as `pm_user` with ProjectManager role  
**Steps:**
1. Navigate to `/Analytics`

**Expected Result:**
- ✅ Analytics page loads
- ✅ Can view project reports

---

#### Test 9.4 - Logout Clears Session
**Steps:**
1. Logged in as any user
2. Click Logout in navigation
3. Try accessing protected page

**Expected Result:**
- ✅ Logged out successfully
- ✅ Session cleared
- ✅ Redirected to Home/Login
- ✅ Cannot access protected pages

---

### Section 10: Error Handling & Edge Cases

#### Test 10.1 - Network Error During Form Submit
**Steps:**
1. Open EditProfile
2. Disable network (DevTools → Offline)
3. Try "Save Changes"

**Expected Result:**
- ✅ User sees error message
- ✅ Form data preserved
- ✅ Can retry after network restored

---

#### Test 10.2 - Invalid User ID in URL
**Steps:**
1. Navigate to `/Account/Profile?userId=invalid-id-123`

**Expected Result:**
- ✅ 404 error or user not found message
- ✅ No exception thrown
- ✅ Graceful error handling

---

#### Test 10.3 - Session Timeout
**Setup:** Session timeout set to 1 minute  
**Steps:**
1. Log in
2. Wait > 1 minute without activity
3. Try action (click button, etc.)

**Expected Result:**
- ✅ Redirected to Login
- ✅ Session expired message
- ✅ Safe logout

---

#### Test 10.4 - Delete Avatar & Use Initials Fallback
**Steps:**
1. Edit profile
2. Set AvatarUrl to null
3. Save

**Expected Result:**
- ✅ Avatar removed
- ✅ Initials badge displays instead
- ✅ Gradient background shown
- ✅ No broken image

---

### Section 11: UI/UX Elements

#### Test 11.1 - Material Design 3 Colors
**Steps:**
1. View Profile and EditProfile pages
2. Check color usage

**Expected Result:**
- ✅ Primary color on action buttons
- ✅ Secondary on supporting elements
- ✅ Error color on validation messages
- ✅ Proper contrast ratios (WCAG AA)

---

#### Test 11.2 - Hover States
**Steps:**
1. Hover over buttons
2. Hover over links
3. Hover over cards

**Expected Result:**
- ✅ Buttons change opacity/color
- ✅ Links underline or highlight
- ✅ Cards show shadow elevation
- ✅ Smooth transitions (0.3s)

---

#### Test 11.3 - Icon Display
**Steps:**
1. Check all Material Symbols icons
2. Verify they render correctly

**Expected Result:**
- ✅ All icons display
- ✅ Correct size (24px standard)
- ✅ Proper fill/outline variants

---

#### Test 11.4 - Success/Error Alerts
**Steps:**
1. Trigger success alert (edit profile successfully)
2. Trigger error alert (validation error)
3. Verify alerts display

**Expected Result:**
- ✅ Green alert for success
- ✅ Red alert for errors
- ✅ Clear icons and messages
- ✅ Auto-dismiss after 5 seconds (optional)

---

### Section 12: Activity Logging

#### Test 12.1 - Profile Update Logged
**Steps:**
1. Edit profile and save
2. Check ActivityLog table

**Expected Result:**
- ✅ Activity logged: "updated profile"
- ✅ Timestamp recorded
- ✅ User ID associated
- ✅ Activity type: "User"

---

#### Test 12.2 - Login Activity Logged
**Steps:**
1. Log in
2. Check logs (if implemented)

**Expected Result:**
- ✅ Login activity tracked
- ✅ Timestamp recorded

---

---

## 📊 Test Execution Summary

### Test Environment Checklist
- [ ] Database seeded with test users
- [ ] Application running locally
- [ ] Roles assigned to test users
- [ ] SSL certificate trusted (if HTTPS)
- [ ] Browser console clear of errors

### Device/Browser Testing
- [ ] Chrome (Latest)
- [ ] Firefox (Latest)
- [ ] Safari (Latest)
- [ ] Edge (Latest)
- [ ] Mobile browsers

### Pass Criteria
- [ ] All 90+ test cases pass
- [ ] No critical errors in console
- [ ] All UI elements render
- [ ] Authorization working correctly
- [ ] Responsive design responsive
- [ ] Form validation functional

---

## 🐛 Bug Report Template

If issues found during testing:

```
Title: [Component] - Issue Description

Preconditions:
- User role: [Admin/PM/Member]
- Page: [URL or page name]

Steps to Reproduce:
1.
2.
3.

Expected Result:
- 

Actual Result:
- 

Screenshots:
[Attach if applicable]

Browser: [Chrome/Firefox/Safari]
OS: [Windows/Mac/Linux]
```

---

**Test Suite Created: March 30, 2026**  
**Total Test Cases: 95**  
**Estimated Execution Time: 4-5 hours**
