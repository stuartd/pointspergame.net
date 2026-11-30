(function () {
    const modal = document.getElementById("components-reconnect-modal");
    // Allow for SignalR's timeout and Blazor's three-minute circuit retention.
    const staleTabAgeMilliseconds = 4 * 60 * 1000;
    let hiddenAt = document.hidden ? Date.now() : null;
    let needsReload = false;
    let reloading = false;
    let leavingPage = false;

    function hideForNavigation() {
        leavingPage = true;
        modal.style.display = "none";
    }

    function reloadIfNeeded() {
        if (needsReload && !leavingPage && !reloading && !document.hidden && navigator.onLine) {
            reloading = true;
            window.location.reload();
        }
    }

    // Navigation can close the connection before the next page has loaded.
    window.addEventListener("beforeunload", hideForNavigation);
    window.addEventListener("pagehide", hideForNavigation);
    window.addEventListener("pageshow", function (event) {
        leavingPage = false;
        modal.style.removeProperty("display");

        // Blazor releases the circuit on pagehide, even when the browser caches the page.
        if (event.persisted) {
            needsReload = true;
        }
        reloadIfNeeded();
    });

    document.addEventListener("visibilitychange", function () {
        if (document.hidden) {
            hiddenAt = Date.now();
            return;
        }

        // A suspended tab can still think its expired connection is open.
        if (hiddenAt !== null && Date.now() - hiddenAt >= staleTabAgeMilliseconds) {
            needsReload = true;
        }
        hiddenAt = null;
        reloadIfNeeded();
    });

    window.addEventListener("online", reloadIfNeeded);

    modal.addEventListener("components-reconnect-state-changed", function (event) {
        // A restarted server or expired session requires a fresh page and circuit.
        if (event.detail.state === "rejected" || event.detail.state === "resume-failed") {
            needsReload = true;
            reloadIfNeeded();
        }
    });

    Blazor.start({
        reconnectionOptions: {
            // Keep Blazor's retry backoff, but allow recovery after long outages.
            maxRetries: undefined
        }
    });
})();
