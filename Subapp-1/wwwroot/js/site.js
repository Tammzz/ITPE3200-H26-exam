// Site scripts for Subapp 1: small enhancements on top of the server-rendered pages.

// Tells the CSS that scripts run, so it drops the no-JavaScript menu fallback (:target).
document.documentElement.classList.add("js");

// Button-shaped links also accept Space. Text links and native buttons keep their own keyboard behaviour.
document.addEventListener("keydown", function (event) {
    const link = event.target.closest("a.btn[href]:not(.btn-text)");
    if (event.defaultPrevented || event.key !== " " || !link || event.ctrlKey || event.metaKey || event.altKey) return;
    event.preventDefault();
    if (!event.repeat) link.click();
});

// Same-page navigation keeps focus on its source control. Explicit IDs cover the search controls;
// other links and buttons get an ID from their name or label, stable across query-string changes.
const pageReloadFocus = (function () {
    const key = "page-reload-focus";
    document.querySelectorAll("a[href], button, input:not([type=hidden]), select, textarea").forEach(function (control) {
        if (control.id) return;
        const label = control.name || control.getAttribute("aria-label") || control.textContent.trim() || control.type;
        const stem = "focus-" + control.tagName.toLowerCase() + "-" + label.toLowerCase().replace(/[^a-z0-9]+/g, "-");
        let id = stem;
        let number = 2;
        while (document.getElementById(id)) id = stem + "-" + number++;
        control.id = id;
    });

    let saved;
    try {
        const value = sessionStorage.getItem(key);
        sessionStorage.removeItem(key);
        saved = JSON.parse(value);
    } catch {
        // Restricted storage or an invalid old record must not break navigation.
    }

    // Let the browser finish its own load/fragment focus before returning to a control.
    window.addEventListener("pageshow", function () {
        window.setTimeout(function () {
            if (!saved || saved.path !== location.pathname) return;
            const visible = element => element && element.getClientRects().length && !element.closest("[inert]");
            let target = document.getElementById(saved.id);
            if (!visible(target)) target = saved.fallback ? document.getElementById(saved.fallback) : null;
            if (!visible(target)) target = document.querySelector('.calendar-day[aria-current="date"]');
            if (!visible(target)) target = document.querySelector("main h1");
            if (!visible(target)) return;

            // At a paging boundary the same arrow is now disabled. Keep its disabled appearance and
            // no-action behaviour, but allow this one focus return outside the normal Tab order.
            if (target.disabled) {
                target.disabled = false;
                target.setAttribute("aria-disabled", "true");
                target.setAttribute("tabindex", "-1");
                target.addEventListener("blur", function () { target.disabled = true; }, { once: true });
            }
            // Selected room labels and the heading are programmatic fallbacks, not extra Tab stops.
            if (target.tabIndex < 0) target.setAttribute("tabindex", "-1");
            target.classList.add("reload-focus");
            target.addEventListener("blur", function () { target.classList.remove("reload-focus"); }, { once: true });
            target.focus();
        }, 0);
    }, { once: true });

    function remember(control, destination) {
        try {
            sessionStorage.removeItem(key);
            const url = new URL(destination, location.href);
            if (!control || url.origin !== location.origin || url.pathname !== location.pathname) return;
            sessionStorage.setItem(key, JSON.stringify({ path: url.pathname, id: control.id, fallback: control.dataset.focusFallback }));
        } catch {
            // Links and forms still work when storage is blocked.
        }
    }

    // Enter in a field can have an implicit submit button. Keep the field as the focus source;
    // a button activated by pointer or keyboard instead keeps that button as the source.
    let submitSource;
    document.addEventListener("keydown", function (event) {
        if (event.key === "Enter") submitSource = event.target.closest("input, select, textarea, button");
    });
    document.addEventListener("click", function (event) {
        if (event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        const link = event.target.closest("a[href]");
        if (link && !link.target && !link.hasAttribute("download")) {
            const url = new URL(link.href);
            // In-page anchors (menu and dialog focus) retain their existing behaviour.
            if (url.pathname !== location.pathname || url.search !== location.search || !url.hash) remember(link, url.href);
        }
        const button = event.target.closest("button, input[type=submit]");
        if (button) submitSource = button;
    });
    document.addEventListener("submit", function (event) {
        if (event.defaultPrevented || event.target.target) return;
        const form = event.target;
        const source = submitSource && submitSource.form === form ? submitSource : event.submitter || document.activeElement;
        submitSource = null;
        const destination = event.submitter?.getAttribute("formaction") || form.action;
        if (source && source.form === form) remember(source, destination);
    });
    return remember;
})();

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

    // Close menu inside the panel works like the close button: the menu shuts and focus goes back to the button.
    menu.querySelectorAll("[data-menu-close]").forEach(function (close) {
        close.addEventListener("click", function (event) {
            event.preventDefault();
            closeMenu(true);
        });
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

// Modal dialog (Cancel booking and Delete message on the booking page, Delete account on My profile). The server
// renders it open, with the page behind it inert and the dialog's title marked autofocus, so it works without
// this script. The script adds two things:
// - Escape closes the dialog by going where Keep booking (or Keep message) goes (the address is on the overlay).
// - Focus: the title is focused again in case the browser skipped autofocus, and after the dialog is closed
//   the page opens at the control that opened it (#cancel-booking, or the message), which then gets focus.
//   A sent chat message opens the page at the composer (#chat-message) the same way.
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
            pageReloadFocus(event.target, form.action);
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
        if (event.target.matches("select")) {
            pageReloadFocus(event.target, form.action);
            form.action = form.action.split("#")[0];
            form.requestSubmit();
        }
    });
})();

// Chat: your own message opens a menu with Edit and Delete. _ChatTab renders the message as a link to its menu
// (#message-menu-{id}), which the CSS opens with :target when scripts don't run. Here the link becomes a menu
// button: a click, Enter or Space opens the menu with focus on Edit, and the arrow keys, Home and End move between
// the items. Escape or a click outside closes it and returns focus to the message; Tab out of it just closes it.
(function () {
    let open = null; // The open menu and its message: { toggle, menu }.

    function items(menu) {
        return Array.from(menu.querySelectorAll("[role=menuitem]"));
    }

    function close(returnFocus) {
        if (!open) return;
        open.menu.classList.remove("is-open");
        open.toggle.setAttribute("aria-expanded", "false");
        if (returnFocus) open.toggle.focus();
        open = null;
    }

    document.querySelectorAll("[data-message-menu-toggle]").forEach(function (toggle) {
        const menu = document.getElementById(toggle.getAttribute("aria-controls"));
        if (!menu) return;
        toggle.setAttribute("role", "button");
        toggle.setAttribute("aria-expanded", "false");

        toggle.addEventListener("click", function (event) {
            event.preventDefault();
            const wasOpen = open && open.toggle === toggle;
            close(false);
            if (wasOpen) return;
            open = { toggle: toggle, menu: menu };
            menu.classList.add("is-open");
            toggle.setAttribute("aria-expanded", "true");
            items(menu)[0].focus();
        });

        // A link only reacts to Enter; as a button it must react to Space as well.
        toggle.addEventListener("keydown", function (event) {
            if (event.key === " ") {
                event.preventDefault();
                toggle.click();
            }
        });

        menu.addEventListener("keydown", function (event) {
            const list = items(menu);
            const index = list.indexOf(document.activeElement);
            let next = null;
            if (event.key === "ArrowDown") next = list[(index + 1) % list.length];
            else if (event.key === "ArrowUp") next = list[(index - 1 + list.length) % list.length];
            else if (event.key === "Home") next = list[0];
            else if (event.key === "End") next = list[list.length - 1];
            else if (event.key === " ") {
                // The items are links, which only react to Enter; as menu items they react to Space too.
                event.preventDefault();
                document.activeElement.click();
            } else if (event.key === "Tab") close(false);
            if (next) {
                event.preventDefault();
                next.focus();
            }
        });
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && open) close(true);
    });
    document.addEventListener("click", function (event) {
        if (open && !open.menu.contains(event.target) && !open.toggle.contains(event.target)) close(true);
    });
})();

// Chat message boxes (the composer and the edit form) grow with their text. The CSS caps the height at about
// five lines, after which the box scrolls. Without JavaScript the box stays one line high and scrolls.
document.querySelectorAll("textarea[data-autogrow]").forEach(function (box) {
    function fit() {
        box.style.height = "auto";
        box.style.height = box.scrollHeight + box.offsetHeight - box.clientHeight + "px";
    }
    box.addEventListener("input", fit);
    fit();
});

// Join a room filters: Activity course follows Activity programme. The server lists every course grouped under its
// programme. With Any programme every course stays listed; a chosen programme keeps only its own group and clears a
// course from another programme. Without JavaScript the server drops a course that does not fit the programme.
(function () {
    document.querySelectorAll("[data-activity-filter]").forEach(function (filter) {
        const [programme, course] = filter.querySelectorAll("select");
        if (!programme || !course) return;
        const groups = Array.from(course.querySelectorAll("optgroup"));

        // The groups go back in their original order, so Any programme lists the courses as the server did.
        function showCourses() {
            const chosen = groups.find(group => group.label === programme.value);
            const selected = course.value;
            groups.forEach(group => group.remove());
            (chosen ? [chosen] : groups).forEach(group => course.append(group));
            course.value = Array.from(course.options).some(option => option.value === selected) ? selected : "";
        }
        programme.addEventListener("change", showCourses);
        showCourses();
    });
})();

// Join activity and Accept invitation: while the form is sent the button is disabled and shows its pending label
// ("Joining…"), as in Figma Join a room / joining, so a second press does not send it again. The server also
// refuses a repeated join, so nothing breaks without this script.
document.querySelectorAll("form[data-pending-form]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
        const button = form.querySelector("button[data-pending-label]");
        if (event.defaultPrevented || !button) return;
        // Disabled in the next task, so the browser has already taken the form's values.
        window.setTimeout(function () {
            button.disabled = true;
            button.textContent = button.dataset.pendingLabel;
        }, 0);
    });
});

/* Student suggestions under Invite students: a combobox with a listbox, as in the MVC handoff. After about 300 ms
   without typing, and from 3 characters, the field asks the server for up to 5 students whose email starts with the
   text and shows them under it. The arrow keys move through the students, Enter chooses one and Escape closes the menu.
   Choosing a student only fills in the email; Add or Invite still checks it. Without this script, or when a search
   fails or hits the limit, no menu opens and the field takes a full email as before. */
document.querySelectorAll("[data-suggest-url]").forEach(function (input) {
    const list = document.getElementById(input.dataset.suggestList);
    if (!list) return;
    list.setAttribute("role", "listbox");
    input.setAttribute("role", "combobox");
    input.setAttribute("aria-autocomplete", "list");
    input.setAttribute("aria-controls", list.id);
    input.setAttribute("aria-expanded", "false");

    let timer = 0;
    let request = null;
    let active = -1;
    let foundNobody = null; // A text that found nobody: longer text starting with it is not searched again.

    const options = () => Array.from(list.querySelectorAll("[role=option]"));

    function close() {
        list.hidden = true;
        list.replaceChildren();
        input.setAttribute("aria-expanded", "false");
        input.removeAttribute("aria-activedescendant");
        active = -1;
    }

    function highlight(index) {
        const all = options();
        all.forEach((option, i) => option.setAttribute("aria-selected", i === index ? "true" : "false"));
        active = index;
        input.setAttribute("aria-activedescendant", all[index].id);
        all[index].scrollIntoView({ block: "nearest" });
    }

    function choose(option) {
        input.value = option.dataset.email;
        close();
        input.focus();
    }

    async function search() {
        const text = input.value.trim();
        if (text.length < 3 || (foundNobody && text.toLowerCase().startsWith(foundNobody))) {
            close();
            return;
        }
        request?.abort();
        request = new AbortController();
        const url = new URL(input.dataset.suggestUrl, window.location.href);
        url.searchParams.set("q", text);
        // Add booking details: the students already on the list are left out.
        input.form?.querySelectorAll("input[type=hidden][name^='Input.Invitees']")
            .forEach(added => url.searchParams.append("added", added.value));
        try {
            const response = await fetch(url, { signal: request.signal, credentials: "same-origin" });
            if (!response.ok) { close(); return; }
            const html = (await response.text()).trim();
            if (html === "") {
                foundNobody = text.toLowerCase();
                close();
                return;
            }
            foundNobody = null;
            list.innerHTML = html;
            list.hidden = false;
            input.setAttribute("aria-expanded", "true");
            input.removeAttribute("aria-activedescendant");
            active = -1;
        } catch (error) {
            if (error.name !== "AbortError") close();
        }
    }

    input.addEventListener("input", function () {
        window.clearTimeout(timer);
        timer = window.setTimeout(search, 300);
    });

    // Runs before booking-form.js, so Enter on a highlighted student chooses it instead of pressing Add.
    input.addEventListener("keydown", function (event) {
        if (list.hidden || event.isComposing) return;
        const count = options().length;
        if (event.key === "ArrowDown") {
            event.preventDefault();
            highlight((active + 1) % count);
        } else if (event.key === "ArrowUp") {
            event.preventDefault();
            highlight(active <= 0 ? count - 1 : active - 1);
        } else if (event.key === "Enter" && active >= 0) {
            event.preventDefault();
            event.stopImmediatePropagation();
            choose(options()[active]);
        } else if (event.key === "Escape") {
            event.preventDefault();
            close();
        }
    });

    // Pressing an option keeps focus in the field, so the field does not lose focus and close the menu first.
    list.addEventListener("mousedown", event => event.preventDefault());
    list.addEventListener("click", function (event) {
        const option = event.target.closest("[role=option]");
        if (option) choose(option);
    });
    input.addEventListener("blur", close);
});
