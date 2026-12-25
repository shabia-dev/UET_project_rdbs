document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("form").forEach(form => {
        form.addEventListener("submit", () => {
            const button = form.querySelector('button[type="submit"],button:not([type])');
            if (button && !button.dataset.noBusy) {
                button.dataset.originalText = button.innerHTML;
                button.disabled = true;
                button.innerHTML = "Please wait…";
                setTimeout(() => {
                    button.disabled = false;
                    button.innerHTML = button.dataset.originalText || "Submit";
                }, 5000);
            }
        });
    });
});
