(function () {
    const $ = (selector, context = document) => context.querySelector(selector);
    const $$ = (selector, context = document) => Array.from(context.querySelectorAll(selector));
    const appShell = $(".app-shell");
    const sidebar = $("#sidebar");
    const sidebarToggle = $("[data-toggle-sidebar]");
    const backdrop = $("#mobile-backdrop");
    const mobileNavigation = window.matchMedia("(max-width: 760px)");
    const collapsedPreferenceKey = "inventoryos.sidebar-collapsed";
    const demoSignedOutKey = "inventoryos-demo-signed-out";
    const profileToggle = $("[data-profile-toggle]");
    const profileMenu = $("#profile-menu");
    const profileMenuWrap = $(".profile-menu-wrap");
    let sidebarCollapsed = localStorage.getItem(collapsedPreferenceKey) === "true";

    function setSidebarOpen(isOpen) {
        sidebar?.classList.toggle("open", isOpen);
        backdrop?.classList.toggle("open", isOpen);
        sidebarToggle?.setAttribute("aria-expanded", String(isOpen));
        sidebarToggle?.setAttribute("aria-label", isOpen ? "Close navigation" : "Open navigation");
        sidebarToggle?.setAttribute("title", isOpen ? "Close navigation" : "Open navigation");
    }

    function updateSidebarMode() {
        if (mobileNavigation.matches) {
            appShell?.classList.remove("sidebar-collapsed");
            setSidebarOpen(sidebar?.classList.contains("open") ?? false);
            return;
        }

        sidebar?.classList.remove("open");
        backdrop?.classList.remove("open");
        appShell?.classList.toggle("sidebar-collapsed", sidebarCollapsed);
        sidebarToggle?.setAttribute("aria-expanded", String(!sidebarCollapsed));
        sidebarToggle?.setAttribute("aria-label", sidebarCollapsed ? "Expand navigation" : "Collapse navigation");
        sidebarToggle?.setAttribute("title", sidebarCollapsed ? "Expand navigation" : "Collapse navigation");
    }

    sidebarToggle?.addEventListener("click", () => {
        if (mobileNavigation.matches) {
            setSidebarOpen(!sidebar?.classList.contains("open"));
            return;
        }

        sidebarCollapsed = !sidebarCollapsed;
        localStorage.setItem(collapsedPreferenceKey, String(sidebarCollapsed));
        updateSidebarMode();
    });
    backdrop?.addEventListener("click", () => setSidebarOpen(false));
    $$(".side-nav a").forEach(link => link.addEventListener("click", () => {
        if (mobileNavigation.matches) setSidebarOpen(false);
    }));
    mobileNavigation.addEventListener("change", updateSidebarMode);
    updateSidebarMode();

    function setProfileMenuOpen(isOpen) {
        if (!profileMenu || !profileToggle) return;
        profileMenu.hidden = !isOpen;
        profileToggle.setAttribute("aria-expanded", String(isOpen));
        if (isOpen) $("a, button", profileMenu)?.focus();
    }

    profileToggle?.addEventListener("click", () => {
        setProfileMenuOpen(profileMenu?.hidden ?? true);
    });
    document.addEventListener("click", event => {
        if (!profileMenuWrap?.contains(event.target)) setProfileMenuOpen(false);
    });
    $$("[data-demo-signout]").forEach(button => {
        button.addEventListener("click", () => {
            sessionStorage.setItem(demoSignedOutKey, "true");
            window.location.assign("/Account/Login");
        });
    });
    $("[data-demo-signin]")?.addEventListener("click", () => {
        sessionStorage.removeItem(demoSignedOutKey);
        window.location.assign("/");
    });

    $$("[data-close-toast]").forEach(button => {
        button.addEventListener("click", () => button.closest("[data-toast]")?.remove());
    });
    window.setTimeout(() => $$("[data-toast]").forEach(toast => toast.remove()), 4500);

    let activeModalTrigger = null;
    function closeModal(modal) {
        if (!modal) return;
        modal.classList.remove("open");
        modal.setAttribute("aria-hidden", "true");
        activeModalTrigger?.focus();
        activeModalTrigger = null;
    }

    $$("[data-open-modal]").forEach(button => {
        button.addEventListener("click", event => {
            event.preventDefault();
            const modal = document.getElementById(button.getAttribute("data-open-modal"));
            if (!modal) return;
            activeModalTrigger = button;
            modal.classList.add("open");
            modal.setAttribute("aria-hidden", "false");
            $("[data-close-modal]", modal)?.focus();
        });
    });
    $$(".modal").forEach(modal => {
        modal.setAttribute("aria-hidden", "true");
        modal.addEventListener("click", event => {
            if (event.target === modal) closeModal(modal);
        });
    });
    $$("[data-close-modal]").forEach(button => {
        button.addEventListener("click", () => closeModal(button.closest(".modal")));
    });
    document.addEventListener("keydown", event => {
        if (event.key !== "Escape") return;
        if (profileMenu && !profileMenu.hidden) {
            setProfileMenuOpen(false);
            profileToggle?.focus();
        }
        const openModal = $(".modal.open");
        if (openModal) closeModal(openModal);
        if (mobileNavigation.matches) setSidebarOpen(false);
    });

    $$("[data-mock-save]").forEach(button => {
        button.addEventListener("click", () => showToast("Saved in Phase 1 mock UI. Real persistence starts in Phase 2."));
    });

    function showToast(message) {
        const toast = document.createElement("div");
        toast.className = "toast show";
        toast.setAttribute("role", "status");
        toast.setAttribute("aria-live", "polite");

        const icon = document.createElement("span");
        icon.setAttribute("aria-hidden", "true");
        icon.textContent = "✓";
        const text = document.createElement("strong");
        text.textContent = message;
        const close = document.createElement("button");
        close.type = "button";
        close.setAttribute("aria-label", "Dismiss notification");
        close.textContent = "×";
        close.addEventListener("click", () => toast.remove());

        toast.append(icon, text, close);
        document.body.appendChild(toast);
        window.setTimeout(() => toast.remove(), 4200);
    }

    function calcBooking() {
        const value = selector => Number($(selector)?.value || 0);
        const setOutput = (selector, result) => {
            const output = $(selector);
            if (output) output.value = result.toFixed(2);
        };
        setOutput('[data-calc-output="total"]', value('[data-calc="weight"]') * value('[data-calc="price"]'));
        setOutput('[data-calc-output="remaining"]', value('[data-calc="advance"]') - value('[data-calc="paid"]'));
        setOutput('[data-calc-output="doctotal"]', value('[data-calc="docweight"]') * value('[data-calc="docrate"]'));
    }

    $$("[data-calc]").forEach(input => input.addEventListener("input", calcBooking));
    $$("[data-qty-check]").forEach(input => {
        input.addEventListener("input", () => {
            const warning = $("[data-qty-warning]");
            if (warning) warning.hidden = Number(input.value) <= Number(input.dataset.available);
        });
    });

    let step = 1;
    function renderWizard() {
        $$("[data-step]").forEach(button => {
            const isActive = Number(button.dataset.step) === step;
            button.classList.toggle("active", isActive);
            button.setAttribute("aria-current", isActive ? "step" : "false");
        });
        $$("[data-panel]").forEach(panel => {
            panel.classList.toggle("active", Number(panel.dataset.panel) === step);
        });
    }

    $("[data-next-step]")?.addEventListener("click", () => {
        if (step < 3) {
            step++;
            renderWizard();
        } else {
            showToast("Invoice created in mock mode.");
        }
    });
    $("[data-prev-step]")?.addEventListener("click", () => {
        if (step > 1) {
            step--;
            renderWizard();
        }
    });
})();
