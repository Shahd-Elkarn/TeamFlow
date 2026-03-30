using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Core.Constants;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Notification;

namespace TeamFlow.MVC.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IActivityLogService _activityLogService;

        public NotificationController(
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager,
            IActivityLogService activityLogService)
        {
            _notificationService = notificationService;
            _userManager = userManager;
            _activityLogService = activityLogService;
        }

        // ─────────────────────────────────────────
        // GET: /Notification/Index
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return RedirectToAction("Login", "Account");

            var allNotifications = await _notificationService.GetUserNotificationsAsync(currentUser.Id);
            var notificationList = allNotifications
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            // Simple pagination
            int pageSize = ApplicationConstants.DEFAULT_PAGE_SIZE;
            int totalCount = notificationList.Count;
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // Validate page number
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var pagedNotifications = notificationList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new NotificationListViewModel
            {
                Notifications = pagedNotifications,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        // ─────────────────────────────────────────
        // POST: /Notification/MarkAsRead/{id}
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return RedirectToAction("Login", "Account");

            try
            {
                await _notificationService.MarkAsReadAsync(id);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // ─────────────────────────────────────────
        // POST: /Notification/MarkAllAsRead
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Unauthorized(new { success = false });

            try
            {
                await _notificationService.MarkAllAsReadAsync(currentUser.Id);
                
                // Log activity
                await _activityLogService.LogActivityAsync(
                    currentUser.Id,
                    "marked all notifications as read",
                    "Notification",
                    null,
                    null
                );

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ─────────────────────────────────────────
        // GET: /Notification/CountUnread
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> CountUnread()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Unauthorized(new { count = 0 });

            var unreadCount = await _notificationService.GetUnreadCountAsync(currentUser.Id);
            return Ok(new { count = unreadCount });
        }

        // ─────────────────────────────────────────
        // GET: /Notification/GetRecent
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetRecent(int limit = 5)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Unauthorized();

            var notifications = await _notificationService.GetUserNotificationsAsync(currentUser.Id);
            var recent = notifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(limit)
                .Select(n => new
                {
                    id = n.Id,
                    message = n.Message,
                    link = n.Link,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt.ToString("g")
                })
                .ToList();

            return Ok(new { notifications = recent });
        }
    }
}
