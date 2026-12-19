(function () {
    const storageKey = "points-per-game-my-teams";

    function read() {
        const stored = localStorage.getItem(storageKey);
        if (stored === null) {
            return [];
        }

        try {
            const entries = JSON.parse(stored);
            if (!Array.isArray(entries)) {
                return [];
            }

            // Earlier versions stored team objects with the name included.
            const names = entries
                .map(entry => typeof entry === "string" ? entry : entry?.name)
                .filter(name => typeof name === "string" && name.trim().length > 0);
            return [...new Set(names)];
        } catch (error) {
            if (error instanceof SyntaxError) {
                return [];
            }

            throw error;
        }
    }

    function update(name, add) {
        const names = new Set(read());
        if (add) {
            names.add(name);
        } else {
            names.delete(name);
        }

        const saved = [...names];
        localStorage.setItem(storageKey, JSON.stringify(saved));
        return saved;
    }

    window.myTeams = { read, update };
})();
