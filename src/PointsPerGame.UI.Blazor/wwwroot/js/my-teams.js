(function () {
    const storageKey = "points-per-game-my-teams";

    function read() {
        const stored = localStorage.getItem(storageKey);
        if (stored === null) {
            return [];
        }

        try {
            const teams = JSON.parse(stored);
            return Array.isArray(teams)
                ? teams.filter(team => typeof team?.key === "string" && typeof team.name === "string")
                : [];
        } catch (error) {
            if (error instanceof SyntaxError) {
                return [];
            }

            throw error;
        }
    }

    function update(team, add) {
        const teams = read().filter(saved => saved.key !== team.key);
        if (add) {
            teams.push(team);
        }

        localStorage.setItem(storageKey, JSON.stringify(teams));
        return teams;
    }

    window.myTeams = { read, update };
})();
