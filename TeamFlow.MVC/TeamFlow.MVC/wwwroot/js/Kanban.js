document.addEventListener("DOMContentLoaded", function () {

    // ── Get anti-forgery token from the hidden input ──────────────
    function getToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";
    }

    // ── Toast helper (uses Bootstrap 5 toasts) ────────────────────
    window.showToast = function (message, type = "info") {
        const container = document.getElementById("toast-container");
        if (!container) return;

        const id = "toast-" + Date.now();
        const icons = {
            success: "bi-check-circle-fill",
            danger: "bi-exclamation-circle-fill",
            warning: "bi-exclamation-triangle-fill",
            info: "bi-info-circle-fill"
        };

        container.insertAdjacentHTML("beforeend", `
            <div id="${id}"
                 class="toast align-items-center text-bg-${type} border-0"
                 role="alert" aria-live="assertive">
                <div class="d-flex">
                    <div class="toast-body">
                        <i class="bi ${icons[type] ?? icons.info} me-2"></i>${message}
                    </div>
                    <button type="button"
                            class="btn-close btn-close-white me-2 m-auto"
                            data-bs-dismiss="toast"></button>
                </div>
            </div>`);

        const el = document.getElementById(id);
        const toast = new bootstrap.Toast(el, { delay: 3000 });
        toast.show();
        el.addEventListener("hidden.bs.toast", () => el.remove());
    };

    // ── Update column counter badges ──────────────────────────────
    function updateCounters() {
        document.querySelectorAll(".task-list").forEach(col => {
            const colEl = col.closest(".kanban-column");
            const badge = colEl?.querySelector(".badge");
            if (badge) badge.textContent = col.querySelectorAll(".task-card").length;
        });
    }

    // ── Call server to persist the new status ─────────────────────
    async function persistStatus(taskId, newStatus, taskEl, fromCol) {
        try {
            const res = await fetch("/Task/UpdateStatus", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": getToken()
                },
                body: JSON.stringify({ taskId: parseInt(taskId), newStatus })
            });

            if (res.ok) {
                showToast("Task status updated", "success");
            } else {
                // Roll back the card to its original column
                fromCol.appendChild(taskEl);
                updateCounters();
                showToast("Failed to update task status", "danger");
            }
        } catch {
            fromCol.appendChild(taskEl);
            updateCounters();
            showToast("Connection error — please try again", "danger");
        }
    }

    // ── Initialise SortableJS on every column ─────────────────────
    document.querySelectorAll(".task-list").forEach(col => {
        new Sortable(col, {
            group: "kanban",   // allow cross-column drag
            animation: 150,
            ghostClass: "task-ghost",
            chosenClass: "task-chosen",

            onEnd(evt) {
                const taskId = evt.item.dataset.taskId;
                const newStatus = evt.to.dataset.status;

                updateCounters();

                // Only hit the server if the column actually changed
                if (evt.from !== evt.to) {
                    persistStatus(taskId, newStatus, evt.item, evt.from);
                }
            }
        });
    });


    // ── Initial counter render ────────────────────────────────────
    updateCounters();
});