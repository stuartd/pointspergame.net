(function () {
    const storageKey = "points-per-game-team-link";
    const destinations = ["team", "fixtures", "results"];
    const url = new URL(window.location.href);
    const commands = [...url.searchParams].filter(([key]) => key.toLowerCase() === "team-link");
    let temporaryDestination = null;

    if (commands.length > 0) {
        const requested = commands.length === 1 ? commands[0][1].trim().toLowerCase() : null;
        if (destinations.includes(requested)) {
            try {
                localStorage.setItem(storageKey, requested);
            } catch {
                temporaryDestination = requested;
            }
        }

        for (const [key] of commands) {
            url.searchParams.delete(key);
        }
        window.history.replaceState(window.history.state, "", url);
    }

    window.pointsPerGameTeamLink = function () {
        if (temporaryDestination !== null) {
            return temporaryDestination;
        }

        try {
            return localStorage.getItem(storageKey);
        } catch {
            return null;
        }
    };
})();
