(function () {
    const keys = {
        theme: "points-per-game-theme",
        teamLink: "points-per-game-team-link",
        matchPage: "points-per-game-match-page",
    };
    const themeOverrides = ["light", "dark"];
    const devicePrefersDark = window.matchMedia("(prefers-color-scheme: dark)");
    const colorSchemeMeta = document.querySelector('meta[name="color-scheme"]');
    const destinations = ["fixtures", "results", "team"];
    const temporaryValues = new Map();

    function readValue(key) {
        if (temporaryValues.has(key)) {
            return temporaryValues.get(key);
        }

        try {
            return localStorage.getItem(key);
        } catch {
            return null;
        }
    }

    function writeValue(key, value) {
        try {
            if (value === null) {
                localStorage.removeItem(key);
            } else {
                localStorage.setItem(key, value);
            }
            temporaryValues.delete(key);
            return true;
        } catch {
            temporaryValues.set(key, value);
            return false;
        }
    }

    function readTheme() {
        const value = readValue(keys.theme);
        return themeOverrides.includes(value) ? value : "system";
    }

    function applyTheme() {
        const theme = readTheme();
        const deviceTheme = devicePrefersDark.matches ? "dark" : "light";
        document.documentElement.dataset.theme = theme === "system" ? deviceTheme : theme;
        colorSchemeMeta?.setAttribute("content", theme === "light" ? "light only" : "light dark");
    }

    function readTeamLink() {
        const value = readValue(keys.teamLink);
        return destinations.includes(value) ? value : "fixtures";
    }

    function resolveMatchPage(requested) {
        if (typeof requested === "boolean") {
            writeMatchPage(requested);
            return requested;
        }

        return readValue(keys.matchPage) === "true";
    }

    function writeMatchPage(enabled) {
        return writeValue(keys.matchPage, enabled ? "true" : null);
    }

    function read() {
        return {
            theme: readTheme(),
            teamLink: readTeamLink(),
            matchPage: resolveMatchPage(null),
        };
    }

    function set(name, value) {
        let saved;
        switch (name) {
            case "theme":
                if (value !== "system" && !themeOverrides.includes(value)) {
                    throw new Error("Invalid theme");
                }
                saved = writeValue(keys.theme, value === "system" ? null : value);
                applyTheme();
                break;
            case "teamLink":
                if (!destinations.includes(value)) {
                    throw new Error("Invalid team link destination");
                }
                saved = writeValue(keys.teamLink, value);
                break;
            case "matchPage":
                if (typeof value !== "boolean") {
                    throw new Error("Invalid match page preference");
                }
                saved = writeMatchPage(value);
                break;
            default:
                throw new Error("Unknown preference");
        }

        return { saved, preferences: read() };
    }

    function reset() {
        const saved = Object.values(keys).map(key => writeValue(key, null)).every(Boolean);
        applyTheme();
        return { saved, preferences: read() };
    }

    const url = new URL(window.location.href);
    const requestedTheme = url.searchParams.get("mode");
    if (themeOverrides.includes(requestedTheme)) {
        writeValue(keys.theme, requestedTheme);
    }
    applyTheme();
    if (devicePrefersDark.addEventListener) {
        devicePrefersDark.addEventListener("change", applyTheme);
    } else {
        devicePrefersDark.addListener?.(applyTheme);
    }

    const commands = [...url.searchParams].filter(([key]) => key.toLowerCase() === "team-link");
    if (commands.length > 0) {
        const destination = commands.length === 1 ? commands[0][1].trim().toLowerCase() : null;
        if (destinations.includes(destination)) {
            writeValue(keys.teamLink, destination);
        }

        for (const [key] of commands) {
            url.searchParams.delete(key);
        }
        window.history.replaceState(window.history.state, "", url);
    }

    window.pointsPerGamePreferences = { read, set, reset, readTeamLink, resolveMatchPage };
})();
