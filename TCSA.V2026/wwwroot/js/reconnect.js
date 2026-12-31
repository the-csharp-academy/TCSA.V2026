(() => {
    const dialog = document.getElementById("components-reconnect-modal");
    const status = document.getElementById("connection-status");
    const retry = document.getElementById("connection-retry");
    const reload = document.getElementById("connection-reload");
    let state;

    function display(next) {
        state = next;

        if (state === "hide") {
            dialog.close();
            return;
        }

        retry.hidden = !["failed", "paused", "resume-failed"].includes(state);
        reload.hidden = state === "paused";
        status.textContent = {
            "paused": "Session paused. Resuming when you return…",
            "failed": "Couldn’t reconnect. Check your connection and try again.",
            "resume-failed": "Couldn’t resume your session. Try again or reload the page.",
            "rejected": "Your session expired. Reload to continue. Unsaved changes may be lost."
        }[state] ?? "Reconnecting…";

        if (!dialog.open) {
            dialog.showModal();
        }
    }

    async function recover() {
        if (retry.disabled || retry.hidden || !dialog.open) {
            return;
        }

        const resume = state !== "failed";
        retry.disabled = true;
        display("show");

        try {
            const connected = (!resume && await Blazor.reconnect()) || await Blazor.resumeCircuit();

            if (state === "show") {
                display(connected ? "hide" : "rejected");
            }
        } catch {
            if (state === "show") {
                display(resume ? "resume-failed" : "failed");
            }
        } finally {
            retry.disabled = false;
        }
    }

    dialog.addEventListener("components-reconnect-state-changed", event => display(event.detail.state));
    dialog.addEventListener("cancel", event => event.preventDefault());
    retry.addEventListener("click", recover);
    reload.addEventListener("click", () => location.reload());
    window.addEventListener("online", () => {
        if (state === "failed" || state === "resume-failed") {
            recover();
        }
    });
})();
