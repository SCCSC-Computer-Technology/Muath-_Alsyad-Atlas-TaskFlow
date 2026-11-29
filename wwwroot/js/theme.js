
// Atlas TaskFlow
// Sprint 7 - Appearance Management

(function () {

    "use strict";

    const storageKey = "atlas-taskflow-theme";

    const root = document.documentElement;


    // 1. Validate the selected theme

    function normalizeTheme(theme) {

        return theme === "dark"
            ? "dark"
            : "light";
    }


    // 2. Retrieve the previously saved theme

    function getSavedTheme() {

        try {

            const savedTheme =
                localStorage.getItem(storageKey);

            return normalizeTheme(savedTheme);

        } catch (error) {

            return "light";
        }
    }


    // 3. Update the Appearance settings interface

    function updateAppearanceUI(theme, message) {

        const options =
            document.querySelectorAll(
                "[data-theme-option]"
            );

        options.forEach(function (option) {

            const isSelected =
                option.dataset.themeOption === theme;

            option.setAttribute(
                "aria-pressed",
                String(isSelected)
            );
        });

        const currentTheme =
            document.getElementById(
                "currentThemeName"
            );

        if (currentTheme) {

            currentTheme.textContent =
                theme === "dark"
                    ? "Dark Mode"
                    : "Light Mode";
        }

        const status =
            document.getElementById(
                "appearanceStatus"
            );

        if (status && message) {

            status.textContent = message;
        }
    }


    // 4. Apply the theme to the entire application

    function applyTheme(theme, savePreference) {

        theme = normalizeTheme(theme);

        root.setAttribute("data-theme", theme);

        let message = "";

        if (savePreference) {

            try {

                localStorage.setItem(
                    storageKey,
                    theme
                );

                message =
                    "Appearance preference saved successfully.";

            } catch (error) {

                message =
                    "Theme applied, but your browser could not save the preference.";
            }
        }

        updateAppearanceUI(theme, message);
    }


    // 5. Apply saved theme before page rendering

    applyTheme(getSavedTheme(), false);


    // 6. Connect the Light and Dark buttons

    document.addEventListener(
        "DOMContentLoaded",
        function () {

            const options =
                document.querySelectorAll(
                    "[data-theme-option]"
                );

            options.forEach(function (option) {

                option.addEventListener(
                    "click",
                    function () {

                        const selectedTheme =
                            option.dataset.themeOption;

                        applyTheme(
                            selectedTheme,
                            true
                        );
                    }
                );
            });

            updateAppearanceUI(
                root.getAttribute("data-theme"),
                ""
            );
        }
    );


    // 7. Synchronize appearance across browser tabs

    window.addEventListener(
        "storage",
        function (event) {

            if (
                event.key === storageKey ||
                event.key === null
            ) {

                applyTheme(
                    getSavedTheme(),
                    false
                );
            }
        }
    );

})();
