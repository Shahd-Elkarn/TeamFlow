// ═══════════════════════════════════════════════════════════════
// TeamFlow Site.js - Global Site Functions
// ═══════════════════════════════════════════════════════════════

// ─────────────────────────────────────────────────────────────
// UI TOGGLE FUNCTIONS
// ─────────────────────────────────────────────────────────────

function toggleNotifications() {
    const panel = document.getElementById('notificationPanel');
    if (panel) {
        panel.classList.toggle('hidden');
        // Load notifications when opening dropdown
        if (!panel.classList.contains('hidden')) {
            loadNotificationsInDropdown();
        }
    }
}

function toggleUserMenu() {
    const dropdown = document.getElementById('userDropdown');
    if (dropdown) {
        dropdown.classList.toggle('hidden');
    }
}

// Close dropdowns when clicking outside
document.addEventListener('click', function (e) {
    // Close notification panel
    const notifMenu = document.getElementById('notificationMenu');
    if (notifMenu && !notifMenu.contains(e.target)) {
        const notifPanel = document.getElementById('notificationPanel');
        if (notifPanel) {
            notifPanel.classList.add('hidden');
        }
    }

    // Close user menu
    const userMenu = document.getElementById('userMenu');
    if (userMenu && !userMenu.contains(e.target)) {
        const userDropdown = document.getElementById('userDropdown');
        if (userDropdown) {
            userDropdown.classList.add('hidden');
        }
    }
});

// ─────────────────────────────────────────────────────────────
// TOAST NOTIFICATION FUNCTION
// ─────────────────────────────────────────────────────────────

function showToast(message, link = null) {
    const container = document.getElementById('toast-container');
    if (!container) return;

    const toast = document.createElement('div');
    toast.style.display = 'flex';
    toast.style.alignItems = 'center';
    toast.style.gap = '12px';
    
    let html = `<span class="material-symbols-outlined" style="font-size: 20px;">notifications</span>`;
    html += `<span>${message}</span>`;
    
    if (link) {
        html += `<a href="${link}" style="margin-left: auto; padding: 4px 8px; background: rgba(255,255,255,0.2); border-radius: 4px; text-decoration: none; color: white; font-size: 12px; font-weight: 600;">View</a>`;
    }
    
    toast.innerHTML = html;
    container.appendChild(toast);

    // Auto-remove after 4 seconds
    setTimeout(() => {
        toast.style.animation = 'slideOut 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 4000);
}

// ─────────────────────────────────────────────────────────────
// NOTIFICATION FUNCTIONS
// ─────────────────────────────────────────────────────────────

function markAllAsRead() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (!token) {
        console.error('CSRF token not found');
        return;
    }

    fetch('/Notification/MarkAllAsRead', {
        method: 'POST',
        headers: {
            'RequestVerificationToken': token,
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({})
    })
    .then(response => {
        if (!response.ok) throw new Error('Network response was not ok');
        return response.json();
    })
    .then(data => {
        if (data.success) {
            showToast('All notifications marked as read');
            // Update badge count
            const badge = document.getElementById('notif-badge');
            if (badge) {
                badge.innerText = '0';
                badge.classList.add('hidden');
            }
            // Reload notification list
            loadNotifications();
        }
    })
    .catch(error => {
        console.error('Error marking all as read:', error);
        showToast('Error marking notifications as read', null);
    });
}

function loadNotifications() {
    fetch('/Notification/CountUnread')
        .then(response => response.json())
        .then(data => {
            const badge = document.getElementById('notif-badge');
            if (badge) {
                if (data.count > 0) {
                    badge.innerText = data.count;
                    badge.classList.remove('hidden');
                } else {
                    badge.classList.add('hidden');
                }
            }
        })
        .catch(error => console.error('Error loading notification count:', error));
}

function loadNotificationsInDropdown() {
    fetch('/Notification/GetRecent?limit=5')
        .then(response => {
            if (!response.ok) throw new Error('Failed to load notifications');
            return response.json();
        })
        .then(data => {
            const notifList = document.getElementById('notificationList');
            if (!notifList) return;

            if (!data.notifications || data.notifications.length === 0) {
                notifList.innerHTML = '<div class="px-4 py-6 text-center text-outline text-sm">No new notifications</div>';
                return;
            }

            // Clear existing items
            notifList.innerHTML = '';

            // Add each notification
            data.notifications.forEach(notif => {
                const notifItem = document.createElement('div');
                notifItem.className = `px-4 py-3 border-b border-slate-100 hover:bg-surface-container-low transition-colors cursor-pointer ${notif.isRead ? '' : 'bg-primary/5'}`;
                
                const dateObj = new Date(notif.createdAt);
                const timeStr = dateObj.toLocaleString();

                let html = `
                    <div class="flex items-start gap-3">
                        <span class="material-symbols-outlined text-primary text-base mt-0.5">notifications_active</span>
                        <div class="flex-1 min-w-0">
                            <p class="text-sm text-on-surface font-medium line-clamp-2">${notif.message}</p>
                            <p class="text-xs text-outline mt-1">${timeStr}</p>
                        </div>
                    </div>
                `;

                notifItem.innerHTML = html;

                if (notif.link) {
                    notifItem.onclick = () => window.location.href = notif.link;
                }

                notifList.appendChild(notifItem);
            });
        })
        .catch(error => {
            console.error('Error loading notifications:', error);
            const notifList = document.getElementById('notificationList');
            if (notifList) {
                notifList.innerHTML = '<div class="px-4 py-6 text-center text-outline text-sm">Error loading notifications</div>';
            }
        });
}

// ─────────────────────────────────────────────────────────────
// KANBAN DRAG & DROP - SortableJS Integration
// ─────────────────────────────────────────────────────────────

function initializeKanban() {
    // Get all kanban columns
    const columns = document.querySelectorAll('[data-status]');
    
    columns.forEach(column => {
        // Make columns sortable
        if (typeof Sortable !== 'undefined') {
            new Sortable(column, {
                group: 'tasks',
                animation: 150,
                ghostClass: 'sortable-ghost',
                onEnd: function (evt) {
                    const taskElement = evt.item;
                    const taskId = taskElement.getAttribute('data-task-id');
                    const newStatus = evt.to.getAttribute('data-status');
                    const projectId = document.querySelector('[id*="project"]')?.getAttribute('data-project-id') || 
                                     document.querySelector('input[id="kanban-project-id"]')?.value;

                    if (taskId && newStatus && projectId) {
                        updateTaskStatus(taskId, newStatus, projectId);
                    }
                }
            });
        }
    });
}

function updateTaskStatus(taskId, newStatus, projectId) {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (!token) {
        console.error('CSRF token not found');
        return;
    }

    // Convert status string to enum number if needed
    const statusValue = parseInt(newStatus);

    fetch('/Task/UpdateStatus', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token,
            'X-CSRF-TOKEN': token
        },
        body: JSON.stringify({
            taskId: parseInt(taskId),
            newStatus: statusValue
        })
    })
    .then(response => {
        if (!response.ok) throw new Error('Network response was not ok');
        return response.json();
    })
    .then(data => {
        if (data.success) {
            showToast(`Task status updated`);
            // Refresh notification count after task update
            setTimeout(() => loadNotifications(), 500);
        }
    })
    .catch(error => {
        console.error('Error updating task status:', error);
        showToast('Error updating task - refreshing page', null);
        setTimeout(() => location.reload(), 2000);
    });
}

// ─────────────────────────────────────────────────────────────
// UTILITY FUNCTIONS
// ─────────────────────────────────────────────────────────────

function showConfirmDialog(message, onConfirm) {
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: 'Confirm',
            text: message,
            icon: 'question',
            showCancelButton: true,
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(result => {
            if (result.isConfirmed && typeof onConfirm === 'function') {
                onConfirm();
            }
        });
    } else {
        if (confirm(message) && typeof onConfirm === 'function') {
            onConfirm();
        }
    }
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    }).format(date);
}

function updateProgressBar(percentage, completedCount, totalCount) {
    // Ensure percentage is within valid range
    const validPercentage = Math.min(100, Math.max(0, percentage));
    
    // Update progress bar fill (inner div) - look for the animated bar
    const progressBars = document.querySelectorAll(
        'div.bg-gradient-to-r.from-primary.to-primary-container, ' +
        'div[style*="width"][style*="transition"]'
    );
    
    progressBars.forEach(bar => {
        if (bar.style.width !== undefined) {
            bar.style.width = validPercentage + '%';
        }
    });

    // Update percentage text next to "Overall Progress"
    const allSpans = document.querySelectorAll('span');
    allSpans.forEach(span => {
        const text = span.textContent.trim();
        // Match spans that contain only a percentage (e.g., "45%")
        if (text.match(/^\d+%$/)) {
            span.textContent = Math.round(validPercentage) + '%';
        }
        // Update Completed task count if present
        else if (text.includes('Completed:')) {
            span.textContent = `Completed: ${completedCount}/${totalCount}`;
        }
    });

    console.log(`Progress bar updated to ${Math.round(validPercentage)}% (${completedCount}/${totalCount} tasks)`);
}

// ─────────────────────────────────────────────────────────────
// PAGE INITIALIZATION
// ─────────────────────────────────────────────────────────────

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function () {
    // Load notification count
    if (document.getElementById('notif-badge')) {
        loadNotifications();
        // Pre-load notifications in dropdown
        loadNotificationsInDropdown();
    }

    // Initialize Kanban if on task board page
    if (document.querySelector('[data-status]')) {
        initializeKanban();
    }

    // Refresh notification count every 30 seconds
    setInterval(() => {
        if (document.getElementById('notif-badge')) {
            loadNotifications();
        }
    }, 30000);
});
