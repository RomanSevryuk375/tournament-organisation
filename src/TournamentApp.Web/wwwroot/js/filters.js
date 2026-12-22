export const initCollapsibleFilters = () => {
    document.querySelectorAll('[data-filters-block]').forEach((block) => {
        const toggle = block.querySelector('[data-filters-toggle]');
        if (!toggle) return;

        const storageKey = 'tournament-filters-collapsed';
        const applyState = (collapsed) => {
            block.classList.toggle('is-collapsed', collapsed);
            toggle.setAttribute('aria-expanded', String(!collapsed));
        };

        const isMobileDefault = window.matchMedia('(max-width: 1023px)').matches;
        const saved = sessionStorage.getItem(storageKey);
        if (saved === '1') {
            applyState(true);
        } else if (saved === '0') {
            applyState(false);
        } else if (isMobileDefault) {
            applyState(true);
        }

        toggle.addEventListener('click', () => {
            const nextCollapsed = !block.classList.contains('is-collapsed');
            applyState(nextCollapsed);
            sessionStorage.setItem(storageKey, nextCollapsed ? '1' : '0');
        });
    });
};

export const initCollapsibleGroups = () => {
    document.addEventListener('click', (event) => {
        const toggle = event.target.closest('[data-collapsible-toggle]');
        if (!toggle) return;

        const container = toggle.closest('[data-collapsible]');
        if (!container) return;

        const nextCollapsed = !container.classList.contains('is-collapsed');
        container.classList.toggle('is-collapsed', nextCollapsed);
        toggle.setAttribute('aria-expanded', String(!nextCollapsed));
    });
};
