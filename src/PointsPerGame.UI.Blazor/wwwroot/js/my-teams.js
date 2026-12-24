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

    function teamLink(href, label) {
        const link = document.createElement("a");
        link.href = href;
        link.textContent = label;
        return link;
    }

    // The empty host belongs to Blazor. Its contents are rendered synchronously
    // in the browser, including when Blazor inserts it during navigation.
    customElements.define("my-teams-summary", class extends HTMLElement {
        connectedCallback() {
            let names;
            try {
                names = read();
            } catch {
                // Keep the generic link available if browser storage is blocked.
            }

            const heading = document.createElement("h2");
            heading.id = "team-heading";

            if (names?.length === 0) {
                heading.textContent = "Follow your team";

                const description = document.createElement("p");
                description.className = "body-text";
                description.textContent = "Pick your team to highlight it in the league tables and get quick links to its fixtures and recent results.";

                const chooseTeam = document.createElement("p");
                chooseTeam.className = "body-text";
                chooseTeam.append(teamLink("/my-team", "Choose your team"));

                this.replaceChildren(heading, description, chooseTeam);
            } else {
                const link = names?.length > 1
                    ? teamLink("/my-teams", "My teams")
                    : teamLink("/my-team", names?.[0] ?? "My team");
                heading.append(link);
                this.replaceChildren(heading);
            }
        }
    });

    window.myTeams = { read, update };
})();
