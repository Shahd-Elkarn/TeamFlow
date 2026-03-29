document.addEventListener("DOMContentLoaded", function () {

    function getToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";
    }

    // ── Update column counter badges ──────────────────────────────
    function updateCounters() {
        const todo = document.getElementById("todo-column");
        const todoBadge = document.getElementById("count-todo");
        if (todo && todoBadge)
            todoBadge.textContent = todo.querySelectorAll(".task-card").length;

        const inProgress = document.getElementById("col-inprogress");
        const inProgressBadge = document.getElementById("count-inprogress");
        if (inProgress && inProgressBadge)
            inProgressBadge.textContent = inProgress.querySelectorAll(".task-card").length;

        const inReview = document.getElementById("col-inreview");
        const inReviewBadge = document.getElementById("count-inreview");
        if (inReview && inReviewBadge)
            inReviewBadge.textContent = inReview.querySelectorAll(".task-card").length;

        const done = document.getElementById("col-done");
        const doneBadge = document.getElementById("count-done");
        if (done && doneBadge)
            doneBadge.textContent = done.querySelectorAll(".task-card").length;
    }

    // ── Call server to persist the new status ─────────────────────
    async function persistStatus(taskId, newStatus, taskEl, fromCol) {
        try {
            const res = await fetch("/Task/UpdateStatus", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    taskId: parseInt(taskId),
                    newStatus: parseInt(newStatus)
                })
            });

            if (!res.ok) {
                fromCol.appendChild(taskEl);
                updateCounters();
            }
        } catch {
            fromCol.appendChild(taskEl);
            updateCounters();
        }
    }

    // ── Initialise SortableJS on every column ─────────────────────
    document.querySelectorAll(".task-list").forEach(col => {
        new Sortable(col, {
            group: "kanban",
            animation: 150,
            ghostClass: "task-ghost",
            chosenClass: "task-chosen",

            onEnd(evt) {
                const taskId = evt.item.dataset.taskId;
                const newStatus = parseInt(evt.to.dataset.status);

                updateCounters();

                if (evt.from !== evt.to) {
                    persistStatus(taskId, newStatus, evt.item, evt.from);
                }
            }
        });
    });

    updateCounters();
});