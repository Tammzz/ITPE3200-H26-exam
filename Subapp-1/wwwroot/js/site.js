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

// Success toast: the announcement on page load, then Dismiss.
// _Toast renders Dismiss as a link that reloads the page (the toast is gone by then). The script removes
// the toast in place instead and moves focus to the page content, so keyboard and screen reader users
// are not left on an element that no longer exists.
(function () {
    // The toast is already on the page when it loads, and screen readers only announce a live region
    // (role="status") when it changes afterwards. So shortly after load the message is added to the toast
    // once more as hidden text, which is announced, and taken out again so it is not read twice later.
    // The visible text is never touched. Without JavaScript the toast is still the first thing in the content.
    document.querySelectorAll("[data-toast]").forEach(function (toast) {
        const message = toast.querySelector(".toast-message");
        if (!message) return;

        window.setTimeout(function () {
            if (!toast.isConnected) return;
            const announcement = document.createElement("span");
            announcement.className = "sr-only";
            announcement.textContent = message.textContent;
            toast.append(announcement);
            window.setTimeout(function () { announcement.remove(); }, 5000);
        }, 500);
    });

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

// Modal dialog (the delete confirmation on Booking details). The server renders it open, with the page
// behind it inert and the dialog's title marked autofocus, so it works without this script.
// The script adds two things:
// - Escape closes the dialog by going where Keep booking goes (the address is on the overlay).
// - Focus: the title is focused again in case the browser skipped autofocus, and after the dialog is closed
//   the page opens at the button that opened it (#delete-booking), which then gets focus.
(function () {
    const modal = document.querySelector("[data-modal]");
    if (modal) {
        const title = modal.querySelector("[autofocus]");
        if (title && document.activeElement !== title) title.focus();

        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape") location.assign(modal.dataset.modalCloseHref);
        });
    }

    const returnTarget = location.hash.length > 1 ? document.getElementById(location.hash.slice(1)) : null;
    if (returnTarget && returnTarget.hasAttribute("data-return-focus")) returnTarget.focus();
})();

// Room filters: Building depends on Campus, and Floor on Building. The server renders a child dropdown
// disabled until its parent is chosen. Here a changed parent empties its children and fetches the new
// options (a JSON array of names) for the next one. If the fetch fails the child stays disabled, and
// Apply filters reloads the page with it enabled, which is also how the filters work without JavaScript.
(function () {
    const filters = document.querySelector("[data-room-filters]");
    if (!filters) return;

    const campus = filters.querySelector("select[name='campus']");
    const building = filters.querySelector("select[name='building']");
    const floor = filters.querySelector("select[name='floor']");
    if (!campus || !building || !floor) return;

    // Back to the "Choose …" option only, and disabled until options arrive.
    function reset(select) {
        select.length = 1;
        select.value = "";
        select.disabled = true;
    }

    function fill(select, values, label) {
        values.forEach(function (value) {
            select.add(new Option(label(value), value));
        });
        select.disabled = values.length === 0;
    }

    async function load(url, query) {
        const response = await fetch(url + "?" + new URLSearchParams(query), { headers: { Accept: "application/json" } });
        if (!response.ok) throw new Error("Options request failed: " + response.status);
        return response.json();
    }

    campus.addEventListener("change", async function () {
        reset(building);
        reset(floor);
        const chosen = campus.value;
        if (!chosen) return;

        try {
            const names = await load(filters.dataset.buildingsUrl, { campus: chosen });
            // Ignore an answer that arrives after the campus was changed again.
            if (campus.value === chosen) fill(building, names, function (name) { return name; });
        } catch {
            // Building stays disabled; Apply filters brings it back from the server.
        }
    });

    building.addEventListener("change", async function () {
        reset(floor);
        const chosenCampus = campus.value;
        const chosen = building.value;
        if (!chosen) return;

        try {
            const numbers = await load(filters.dataset.floorsUrl, { campus: chosenCampus, building: chosen });
            if (campus.value === chosenCampus && building.value === chosen) {
                fill(floor, numbers, function (number) { return "Floor " + number; });
            }
        } catch {
            // Floor stays disabled; Apply filters brings it back from the server.
        }
    });
})();

// Book a room on desktop: Start, End and Vacant only have no button of their own in the toolbar, so a change
// submits the search straight away. On mobile and tablet the form waits for Find available rooms.
// Without JavaScript, Apply filters in the sidebar submits them, because they are part of the same form.
(function () {
    const form = document.querySelector("[data-room-search]");
    if (!form) return;

    // The breakpoint is read from the theme token, as for the menu.
    const breakpoint = getComputedStyle(document.documentElement).getPropertyValue("--breakpoint-desktop").trim();
    const desktop = window.matchMedia(`(min-width: ${breakpoint})`);

    form.addEventListener("change", function (event) {
        if (desktop.matches && event.target.matches("#start, #end, [name='vacantOnly']")) {
            form.requestSubmit();
        }
    });
})();

// Room page: Date, Start and End have no button of their own, so a change reloads the page and the timeline
// shows the chosen day and time. The form is sent without a submit button, which leaves out Continue to
// booking's own value: the reload only refreshes the page and checks nothing.
// Without JavaScript the timeline stays as it is until Continue to booking, which checks the new values.
(function () {
    const form = document.querySelector("[data-room-time]");
    if (!form) return;

    form.addEventListener("change", function (event) {
        if (event.target.matches("select")) form.requestSubmit();
    });
})();
