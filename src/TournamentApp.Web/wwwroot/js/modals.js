import { attachLightDismissFallback } from './dialog-utils.js';
import { hideDropdownById } from './dropdowns.js';

export const initModals = (onModalLoaded = () => {}) => {
    const appModal = document.getElementById('appModal');
    const confirmModal = document.getElementById('confirmModal');
    const confirmMessageEl = document.getElementById('confirmModalMessage');
    const confirmAcceptBtn = document.getElementById('confirmModalAccept');

    let pendingConfirmForm = null;

    attachLightDismissFallback(appModal);
    attachLightDismissFallback(confirmModal);

    const openModalFromUrl = async (url) => {
        if (!appModal) {
            window.location.assign(url);
            return;
        }

        try {
            const response = await fetch(url, {
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'X-Modal-Request': '1'
                }
            });

            if (!response.ok) {
                window.location.assign(url);
                return;
            }

            appModal.innerHTML = await response.text();
            appModal.classList.remove('ui-modal--lg');

            if (!appModal.open) {
                appModal.showModal();
            }

            onModalLoaded(appModal);
        } catch {
            window.location.assign(url);
        }
    };

    document.addEventListener('click', (event) => {
        const closeBtn = event.target.closest('[data-modal-close]');
        if (closeBtn) {
            const dialog = closeBtn.closest('dialog');
            if (dialog) {
                event.preventDefault();
                dialog.close();
                return;
            }
        }

        const alertCloseBtn = event.target.closest('[data-alert-close]');
        if (alertCloseBtn) {
            alertCloseBtn.closest('[data-alert]')?.remove();
            return;
        }

        const dropdownCloseTarget = event.target.closest('[data-dropdown-close]');
        if (dropdownCloseTarget) {
            hideDropdownById(dropdownCloseTarget.dataset.dropdownClose);
        }

        const modalTrigger = event.target.closest('[data-modal-url]');
        if (modalTrigger) {
            event.preventDefault();
            const url = modalTrigger.dataset.modalUrl;
            if (url) openModalFromUrl(url);
        }
    });

    if (appModal) {
        appModal.addEventListener('close', () => {
            appModal.innerHTML = '';
            appModal.classList.remove('ui-modal--lg');
        });

        appModal.addEventListener('submit', async (event) => {
            const form = event.target;
            if (!(form instanceof HTMLFormElement)) return;
            if (event.defaultPrevented) return;

            event.preventDefault();
            const submitBtn = form.querySelector('button[type="submit"]');
            if (submitBtn) submitBtn.disabled = true;

            try {
                const response = await fetch(form.action, {
                    method: form.method || 'POST',
                    body: new FormData(form),
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest',
                        'X-Modal-Request': '1'
                    }
                });

                if (response.status === 422) {
                    appModal.innerHTML = await response.text();
                    onModalLoaded(appModal);
                    return;
                }

                if (response.ok) {
                    const contentType = response.headers.get('content-type') ?? '';
                    if (contentType.includes('application/json')) {
                        const data = await response.json();
                        appModal.close();
                        const target = data.redirectUrl || window.location.href;
                        if (new URL(target, window.location.origin).href === window.location.href) {
                            window.location.reload();
                        } else {
                            window.location.assign(target);
                        }
                        return;
                    }

                    appModal.innerHTML = await response.text();
                    onModalLoaded(appModal);
                    return;
                }

                form.submit();
            } catch {
                if (submitBtn) submitBtn.disabled = false;
            }
        });
    }

    document.addEventListener('submit', (event) => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;
        if (form.closest('#appModal')) return;

        const message = form.dataset.confirm;
        if (!message || form.dataset.confirmed === 'true') return;

        if (!confirmModal || !confirmMessageEl || !confirmAcceptBtn) {
            if (!window.confirm(message)) {
                event.preventDefault();
            }
            return;
        }

        event.preventDefault();
        pendingConfirmForm = form;
        confirmMessageEl.textContent = message;
        confirmModal.showModal();
    });

    if (confirmAcceptBtn && confirmModal) {
        confirmAcceptBtn.addEventListener('click', () => {
            const form = pendingConfirmForm;
            pendingConfirmForm = null;
            confirmModal.close();
            if (form) {
                form.dataset.confirmed = 'true';
                form.requestSubmit();
            }
        });

        confirmModal.addEventListener('close', () => {
            pendingConfirmForm = null;
        });
    }
};
