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
    cancel.addEventListener("click", function () {
        fields.forEach((field, index) => { field.value = original[index]; });
        updateSummary();
        section.classList.remove("is-editing");
        cancel.hidden = true;
        edit.setAttribute("aria-expanded", "false");
        edit.focus();
    });
})();
