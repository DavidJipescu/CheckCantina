document.addEventListener('DOMContentLoaded', () => {
    const deleteCantinaModal = document.getElementById('deleteCantinaModal');
    if (deleteCantinaModal) {
        deleteCantinaModal.addEventListener('show.bs.modal', (event) => {
            const trigger = event.relatedTarget;
            if (!trigger) return;

            const cantinaId = trigger.getAttribute('data-cantina-id');
            const cantinaName = trigger.getAttribute('data-cantina-name');

            const idInput = deleteCantinaModal.querySelector('#deleteCantinaId');
            const nameLabel = deleteCantinaModal.querySelector('#deleteCantinaName');
            const form = deleteCantinaModal.querySelector('#deleteCantinaForm');

            if (idInput && cantinaId) idInput.value = cantinaId;
            if (nameLabel && cantinaName) nameLabel.textContent = cantinaName;
            if (form && cantinaId) form.action = `/Cantina/Delete/${cantinaId}`;
        });
    }

    const editMenuModal = document.getElementById('editMenuItemModal');
    if (editMenuModal) {
        editMenuModal.addEventListener('show.bs.modal', (event) => {
            const trigger = event.relatedTarget;
            if (!trigger) return;

            document.getElementById('editMenuId').value = trigger.getAttribute('data-item-id') || '';
            document.getElementById('editMenuCantinaId').value = trigger.getAttribute('data-cantina-id') || '';
            document.getElementById('editMenuName').value = trigger.getAttribute('data-item-name') || '';
            document.getElementById('editMenuCategory').value = trigger.getAttribute('data-item-category') || '2';
            document.getElementById('editMenuPrice').value = trigger.getAttribute('data-item-price') || '';
            document.getElementById('editMenuPortions').value = trigger.getAttribute('data-item-portions') || '0';
            document.getElementById('editMenuAvailable').checked =
                trigger.getAttribute('data-item-available') === 'true';
        });
    }

    const deleteMenuModal = document.getElementById('deleteMenuItemModal');
    if (deleteMenuModal) {
        deleteMenuModal.addEventListener('show.bs.modal', (event) => {
            const trigger = event.relatedTarget;
            if (!trigger) return;

            const itemId = trigger.getAttribute('data-item-id');
            const itemName = trigger.getAttribute('data-item-name');

            const nameLabel = deleteMenuModal.querySelector('#deleteMenuItemName');
            const form = deleteMenuModal.querySelector('#deleteMenuItemForm');

            if (nameLabel && itemName) nameLabel.textContent = itemName;
            if (form && itemId) form.action = `/Menu/Delete/${itemId}`;
        });
    }

    // Live order total calculation on Cantina Details
    const qtySelects = document.querySelectorAll('.order-qty-select');
    const liveTotalEl = document.getElementById('liveOrderTotal');
    const liveCountEl = document.getElementById('liveOrderCount');
    if (qtySelects.length > 0 && liveTotalEl && liveCountEl) {
        const updateLiveTotal = () => {
            let total = 0;
            let count = 0;
            qtySelects.forEach((sel) => {
                const qty = parseInt(sel.value, 10) || 0;
                const price = parseFloat(sel.getAttribute('data-price')) || 0;
                if (qty > 0) {
                    count += qty;
                    total += qty * price;
                }
            });
            liveCountEl.textContent = count.toString();
            liveTotalEl.textContent = total.toFixed(2);
        };

        qtySelects.forEach((sel) => sel.addEventListener('change', updateLiveTotal));
        updateLiveTotal();
    }

    // Auto-open Order Confirmed modal if present
    const orderConfirmedModalEl = document.getElementById('orderConfirmedModal');
    if (orderConfirmedModalEl && typeof bootstrap !== 'undefined') {
        const modal = new bootstrap.Modal(orderConfirmedModalEl);
        modal.show();
    }
});
