// ===== TOAST SYSTEM =====
function showToast(message, type = 'info') {
    const container = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;

    const icons = { success: '\u2713', error: '\u2717', warning: '!', info: 'i' };

    toast.innerHTML = `
        <div class="toast-icon">${icons[type] || icons.info}</div>
        <div class="toast-message">${message}</div>
        <button class="toast-close" onclick="this.parentElement.remove()">&times;</button>
    `;

    container.appendChild(toast);
    setTimeout(() => toast.remove(), 4000);
}

// ===== CONFIRM MODAL =====
let _confirmCallback = null;

function showConfirmModal(title, message, callback, options = {}) {
    const modal = document.getElementById('confirmModal');
    const icon = document.getElementById('confirmModalIcon');
    const btn = document.getElementById('confirmModalBtn');

    document.getElementById('confirmModalTitle').textContent = title;
    document.getElementById('confirmModalMessage').textContent = message;

    if (options.danger === false) {
        icon.className = 'confirm-modal-icon warning';
        icon.textContent = '?';
        btn.className = 'btn btn-success';
    } else {
        icon.className = 'confirm-modal-icon danger';
        icon.textContent = '!';
        btn.className = 'btn btn-danger';
    }

    btn.textContent = options.confirmText || 'Eliminar';
    _confirmCallback = callback;
    modal.classList.add('show');
}

function confirmModalAction() {
    if (_confirmCallback) _confirmCallback();
    closeConfirmModal();
}

function closeConfirmModal() {
    document.getElementById('confirmModal').classList.remove('show');
    _confirmCallback = null;
}

// ===== TOAST FROM TEMPDATA (server-side) =====
document.addEventListener('DOMContentLoaded', () => {
    const toastEl = document.getElementById('serverToast');
    if (toastEl) {
        showToast(toastEl.dataset.message, toastEl.dataset.type);
        toastEl.remove();
    }
});
