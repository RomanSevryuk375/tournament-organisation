export const initTabs = () => {
    document.querySelectorAll('[data-tabs]').forEach((container) => {
        const buttons = [...container.querySelectorAll('[data-tab-target]')];
        const panels = [...container.querySelectorAll('.tab-panel')];

        const activate = (targetId) => {
            buttons.forEach((btn) => {
                const isActive = btn.dataset.tabTarget === targetId;
                btn.classList.toggle('is-active', isActive);
                btn.setAttribute('aria-selected', String(isActive));
            });
            panels.forEach((panel) => {
                panel.hidden = panel.id !== targetId;
            });
        };

        buttons.forEach((btn) => {
            btn.addEventListener('click', () => activate(btn.dataset.tabTarget));
        });
    });
};
