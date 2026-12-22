export const initMobileNavigation = () => {
    const mobileToggle = document.getElementById('mobileMenuToggle');
    const mobileMenu = document.getElementById('mobileMenu');
    const mobileBackdrop = document.getElementById('mobileMenuBackdrop');
    const openIcon = document.getElementById('mobileMenuOpenIcon');
    const closeIcon = document.getElementById('mobileMenuCloseIcon');

    if (!mobileToggle || !mobileMenu || !mobileBackdrop) return;

    const setMobileMenuOpen = (isOpen) => {
        mobileMenu.classList.toggle('is-open', isOpen);
        mobileBackdrop.classList.toggle('is-open', isOpen);
        mobileToggle.setAttribute('aria-expanded', String(isOpen));
        openIcon?.classList.toggle('d-none', isOpen);
        closeIcon?.classList.toggle('d-none', !isOpen);
    };

    mobileToggle.addEventListener('click', () => {
        const isOpen = mobileMenu.classList.contains('is-open');
        setMobileMenuOpen(!isOpen);
    });

    mobileBackdrop.addEventListener('click', () => setMobileMenuOpen(false));

    document.addEventListener('keydown', (event) => {
        if (event.key === 'Escape' && mobileMenu.classList.contains('is-open')) {
            setMobileMenuOpen(false);
        }
    });
};
