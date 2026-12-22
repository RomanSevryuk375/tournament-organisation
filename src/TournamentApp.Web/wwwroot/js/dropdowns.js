const hasNativePopover = Object.hasOwn(HTMLElement.prototype, 'popover');

const positionDropdown = (trigger, menu) => {
    const rect = trigger.getBoundingClientRect();
    const menuWidth = menu.offsetWidth || 180;
    const menuHeight = menu.offsetHeight || 100;

    let top = rect.bottom + 6;
    if (top + menuHeight > window.innerHeight - 8 && rect.top - menuHeight - 6 > 8) {
        top = rect.top - menuHeight - 6;
    }

    let left = rect.right - menuWidth;
    if (left < 8) left = 8;
    if (left + menuWidth > window.innerWidth - 8) {
        left = window.innerWidth - menuWidth - 8;
    }

    menu.style.position = 'fixed';
    menu.style.top = `${Math.max(8, top)}px`;
    menu.style.left = `${Math.max(8, left)}px`;
};

const closeAllFallbackDropdowns = () => {
    document.querySelectorAll('.dropdown-menu.\\:popover-open').forEach((menu) => {
        menu.classList.remove(':popover-open');
    });
};

export const hideDropdownById = (menuId) => {
    if (!menuId) return;
    const menu = document.getElementById(menuId);
    if (!menu) return;
    if (hasNativePopover && typeof menu.hidePopover === 'function') {
        try {
            menu.hidePopover();
        } catch {
        }
    } else {
        menu.classList.remove(':popover-open');
    }
};

export const initDropdowns = () => {
    document.addEventListener('beforetoggle', (event) => {
        const menu = event.target;
        if (!(menu instanceof HTMLElement) || !menu.classList.contains('dropdown-menu')) return;
        if (event.newState !== 'open') return;

        const trigger = document.querySelector(`[data-dropdown-trigger="${CSS.escape(menu.id)}"]`);
        if (trigger) {
            requestAnimationFrame(() => positionDropdown(trigger, menu));
        }
    }, true);

    if (!hasNativePopover) {
        document.addEventListener('click', (event) => {
            const trigger = event.target.closest('[data-dropdown-trigger]');
            if (trigger) {
                event.preventDefault();
                const menuId = trigger.dataset.dropdownTrigger;
                const menu = document.getElementById(menuId);
                if (!menu) return;
                const wasOpen = menu.classList.contains(':popover-open');
                closeAllFallbackDropdowns();
                if (!wasOpen) {
                    menu.classList.add(':popover-open');
                    positionDropdown(trigger, menu);
                }
                return;
            }
            if (!event.target.closest('.dropdown-menu')) {
                closeAllFallbackDropdowns();
            }
        });

        document.addEventListener('keydown', (event) => {
            if (event.key === 'Escape') closeAllFallbackDropdowns();
        });
    }
};
