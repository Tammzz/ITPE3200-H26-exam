/* Client-side validation settings, loaded by _ValidationScriptsPartial after jQuery Validation and its unobtrusive
   adapter. The rules and messages come from the input models' annotations (data-val-* attributes); the server
   checks every form again and stays the authority. */
(function ($) {
    if (!$ || !$.validator) return;

    /* A field shows its error after the form has been sent once, then updates while the student fixes it.
       Leaving a field before that shows nothing, so nobody gets an error while still filling the form in. */
    /* aria-invalid follows the error for screen readers. The validator sets it when it checks one field, but not
       when it checks the whole form on submit, so the highlight hooks set it as well. */
    const highlight = $.validator.defaults.highlight;
    const unhighlight = $.validator.defaults.unhighlight;
    $.validator.setDefaults({
        onfocusout: function (element) {
            if (element.name in this.submitted) this.element(element);
        },
        highlight: function (element, errorClass, validClass) {
            highlight.call(this, element, errorClass, validClass);
            element.setAttribute("aria-invalid", "true");
        },
        unhighlight: function (element, errorClass, validClass) {
            unhighlight.call(this, element, errorClass, validClass);
            element.removeAttribute("aria-invalid");
        }
    });

    /* The unobtrusive adapter writes the message into the field's own error line (data-valmsg-for), which the
       field already names in aria-describedby. The validator's inner element would otherwise take the same
       "-error" id as that line, so it gives up its id: one id, and the message is read once. */
    $.validator.unobtrusive.options = {
        errorPlacement: function (error) {
            error.removeAttr("id");
        }
    };

    /* A submit button outside its form (form="…") with formnovalidate, such as the back controls on Add booking
       details, posts the form without checking it. The validator only sees buttons inside the form. */
    $(document).on("click", "button[form][formnovalidate], input[type=submit][form][formnovalidate]", function () {
        const validator = $(document.getElementById(this.getAttribute("form"))).data("validator");
        if (validator) validator.cancelSubmit = true;
    });
})(window.jQuery);
