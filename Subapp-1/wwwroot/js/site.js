// Site scripts for Subapp 1: small enhancements on top of the server-rendered pages.

// Tells the CSS that scripts run, so it drops the no-JavaScript menu fallback (:target).
document.documentElement.classList.add("js");

// Mobile and tablet menu. _Header renders the menu button as a link to #site-menu; this turns it into
// a toggle button for the panel: focus moves into the panel on open and back to the button on close,
// and Escape closes it.
(function () {
    const toggle = document.querySelector("[data-menu-toggle]");
    const menu = document.getElementById("site-menu");
    if (!toggle || !menu) return;

    const root = document.documentElement;

    // Desktop shows the top nav instead of the menu. The breakpoint is read from the theme token.
    const breakpoint = getComputedStyle(root).getPropertyValue("--breakpoint-desktop").trim();
    const desktop = window.matchMedia(`(min-width: ${breakpoint})`);

    toggle.setAttribute("role", "button");
    toggle.setAttribute("aria-controls", menu.id);
    toggle.setAttribute("aria-expanded", "false");

    const isOpen = () => root.classList.contains("menu-open");

    // The .menu-open class on <html> drives the CSS: it shows the panel and hides the page content.
    function setOpen(open) {
        root.classList.toggle("menu-open", open);
        toggle.setAttribute("aria-expanded", String(open));
    }

    function openMenu() {
        setOpen(true);
        menu.focus();
    }

    function closeMenu(returnFocus) {
        setOpen(false);
        if (returnFocus) toggle.focus();
    }

    toggle.addEventListener("click", function (event) {
        event.preventDefault();
        if (isOpen()) closeMenu(true);
        else openMenu();
    });

    // A link only reacts to Enter; as a button it must react to Space as well.
    toggle.addEventListener("keydown", function (event) {
        if (event.key === " ") {
            event.preventDefault();
            toggle.click();
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && isOpen()) closeMenu(true);
    });

    // Widening to desktop while the menu is open closes it, so the page content is not left hidden.
    desktop.addEventListener("change", function (event) {
        if (event.matches && isOpen()) closeMenu(false);
    });

    // A page opened at #site-menu (the no-JavaScript link) starts with the menu open.
    if (location.hash === "#" + menu.id && !desktop.matches) openMenu();
})();

// Success toast. _Toast renders Dismiss as a link that reloads the page (the toast is gone by then).
// This removes the toast in place instead and moves focus to the page content, so keyboard and
// screen reader users are not left on an element that no longer exists.
(function () {
    document.querySelectorAll("[data-toast-dismiss]").forEach(function (dismiss) {
        dismiss.setAttribute("role", "button");

        dismiss.addEventListener("click", function (event) {
            event.preventDefault();
            dismiss.closest("[data-toast]").remove();

            const main = document.querySelector("main");
            main.setAttribute("tabindex", "-1");
            main.focus();
        });

        // A link only reacts to Enter; as a button it must react to Space as well.
        dismiss.addEventListener("keydown", function (event) {
            if (event.key === " ") {
                event.preventDefault();
                dismiss.click();
            }
        });
    });
})();
