// FSPBook UI helpers: theme toggle and subtle header shadow on scroll.
(function () {
    var root = document.documentElement;
    var toggle = document.getElementById("themeToggle");

    function currentTheme() {
        var explicit = root.getAttribute("data-theme");
        if (explicit) { return explicit; }
        return window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }

    if (toggle) {
        toggle.addEventListener("click", function () {
            var next = currentTheme() === "dark" ? "light" : "dark";
            root.setAttribute("data-theme", next);
            try { localStorage.setItem("fsp-theme", next); } catch (e) { }
        });
    }

    var header = document.querySelector(".site-header");
    if (header) {
        var onScroll = function () {
            header.classList.toggle("is-scrolled", window.scrollY > 8);
        };
        window.addEventListener("scroll", onScroll, { passive: true });
        onScroll();
    }
})();
