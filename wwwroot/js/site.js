// Front-end polish only: reveals sections as they scroll into view.
// No data handling or business logic lives here on purpose.
document.addEventListener("DOMContentLoaded", function () {
    var targets = document.querySelectorAll(".reveal");

    if (!("IntersectionObserver" in window) || targets.length === 0) {
        targets.forEach(function (el) { el.classList.add("is-visible"); });
        return;
    }

    var observer = new IntersectionObserver(
        function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 0.15 }
    );

    targets.forEach(function (el) { observer.observe(el); });
});
