export const attachLightDismissFallback = (dialog) => {
    if (!dialog || 'closedBy' in HTMLDialogElement.prototype) return;

    const isOutside = (event) => {
        const rect = dialog.getBoundingClientRect();
        return (
            event.clientX < rect.left ||
            event.clientX > rect.right ||
            event.clientY < rect.top ||
            event.clientY > rect.bottom
        );
    };

    let pressedOutside = false;
    dialog.addEventListener('pointerdown', (event) => {
        pressedOutside = isOutside(event);
    });
    dialog.addEventListener('pointerup', (event) => {
        if (pressedOutside && isOutside(event)) {
            dialog.close();
        }
        pressedOutside = false;
    });
};
