// Mobile editing uses the same enabled selects as desktop. Without JS, Edit submits to the room page.
(function () {
    const section = document.querySelector("[data-booking-time]");
    if (!section) return;
    const edit = section.querySelector("[data-edit-time]");
    const cancel = section.querySelector("[data-cancel-time]");
    const fields = Array.from(section.querySelectorAll("select"));
    let original;

    // Desktop edits must also update the mobile summary if the window crosses the breakpoint.
    function updateSummary() {
        section.querySelector("[data-date-summary]").textContent = fields[0].selectedOptions[0]?.textContent || "";
        section.querySelector("[data-time-summary]").textContent = fields[1].value && fields[2].value
            ? fields[1].value + "–" + fields[2].value : "";
    }
    fields.forEach(field => field.addEventListener("change", updateSummary));

    // Take the snapshot at Edit, so Cancel only restores this edit's date and times, never title or description.
    edit.addEventListener("click", function (event) {
        event.preventDefault();
        original = fields.map(field => field.value);
        section.classList.add("is-editing");
        cancel.hidden = false;
        edit.setAttribute("aria-expanded", "true");
        fields[0].focus();
    });
    /* The server opened the card because the organiser is busy at the chosen time. The times are valid, so the
       page acts as if Edit had been pressed: Cancel closes the card again with the times as they came back. */
    if (section.dataset.timeRefused === "true") {
        original = fields.map(field => field.value);
        cancel.hidden = false;
        edit.setAttribute("aria-expanded", "true");
    }
    cancel.addEventListener("click", function () {
        fields.forEach((field, index) => { field.value = original[index]; });
        updateSummary();
        section.classList.remove("is-editing");
        cancel.hidden = true;
        edit.setAttribute("aria-expanded", "false");
        edit.focus();
    });
})();

// Course follows Programme (Who can join and the labels, on Add booking details and Edit booking).
// The server lists every course grouped under its programme; this keeps only the chosen programme's group,
// clears a course from another programme, and disables Course until a programme is chosen.
(function () {
    const activity = document.querySelector("[data-activity]");
    if (!activity) return;
    const [programme, course] = activity.querySelectorAll("select");
    const groups = Array.from(course.querySelectorAll("optgroup"));

    function showCourses() {
        const current = groups.find(group => group.label === programme.value);
        groups.forEach(group => { if (group !== current) group.remove(); });
        if (current && !current.isConnected) course.append(current);
        if (!current) course.value = "";
        course.disabled = !current;
    }
    programme.addEventListener("change", showCourses);
    showCourses();
})();

// Invite students: Enter in the email field adds the student, like the Add button next to it.
// Without this script Enter reviews the booking, and Review booking adds the typed email itself.
(function () {
    const email = document.querySelector("[data-invite-email]");
    const add = document.querySelector("[data-invite-add]");
    if (!email || !add) return;
    email.addEventListener("keydown", function (event) {
        if (event.key !== "Enter" || event.isComposing) return;
        event.preventDefault();
        add.click();
    });
})();
