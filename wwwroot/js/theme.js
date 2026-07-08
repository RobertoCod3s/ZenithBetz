// Get references to the page and the button
const html = document.documentElement;
const themeButton = document.getElementById("theme-toggle");
const themeIcon = themeButton?.querySelector("i");

/*
    Applies a theme to the website.
    This function ONLY changes the appearance.
*/
function applyTheme(theme) {

    // Tell Bootstrap which theme to use
    html.setAttribute("data-bs-theme", theme);

    // Update the button icon
    if (themeIcon) {

        if (theme === "dark") {

            themeIcon.classList.remove("bi-moon-stars-fill");
            themeIcon.classList.add("bi-sun-fill");

        } else {

            themeIcon.classList.remove("bi-sun-fill");
            themeIcon.classList.add("bi-moon-stars-fill");

        }

    }

}

/*
    Saves the user's choice so it survives
    page navigation and browser refreshes.
*/
function saveTheme(theme) {

    localStorage.setItem("theme", theme);

}

/*
    Gets the user's previously selected theme.
*/
function loadTheme() {

    return localStorage.getItem("theme");

}


const savedTheme = loadTheme();

// If nothing has ever been saved,
// start in light mode.
applyTheme(savedTheme ?? "light");


if (themeButton) {

    themeButton.addEventListener("click", () => {

        const currentTheme =
            html.getAttribute("data-bs-theme");

        const nextTheme =
            currentTheme === "dark"
                ? "light"
                : "dark";

        applyTheme(nextTheme);

        saveTheme(nextTheme);

    });

}