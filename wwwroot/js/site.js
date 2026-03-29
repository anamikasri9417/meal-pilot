'use strict';

var MEALPILOT_PREVIEW_CHARS = 100;

window.MealPilotExpandable = {
    _onEditApply: null,

    setDialogMode: function (mode) {
        var read = document.getElementById('text-detail-dialog-read');
        var ed = document.getElementById('text-detail-dialog-editor');
        var apply = document.getElementById('text-detail-dialog-apply');
        var cancel = document.getElementById('text-detail-dialog-cancel');
        if (!read || !ed || !apply || !cancel) return;
        if (mode === 'edit') {
            read.hidden = true;
            ed.hidden = false;
            apply.hidden = false;
            cancel.textContent = 'Cancel';
        } else {
            read.hidden = false;
            ed.hidden = true;
            apply.hidden = true;
            cancel.textContent = 'Close';
        }
    },

    /** Read-only: employee description, manager note, etc. */
    openDialog: function (title, fullText) {
        this._onEditApply = null;
        this.setDialogMode('read');
        var dlg = document.getElementById('text-detail-dialog');
        var read = document.getElementById('text-detail-dialog-read');
        var head = document.getElementById('text-detail-dialog-title');
        var ed = document.getElementById('text-detail-dialog-editor');
        if (!dlg || !read || !head) return;
        head.textContent = title || 'Details';
        read.textContent = fullText || '';
        if (ed) ed.value = '';
        dlg.showModal();
    },

    /** Editable: manager approval/rejection comment (same shell as read-only). */
    openEditorDialog: function (title, initialValue, maxLen, onApply) {
        this._onEditApply = typeof onApply === 'function' ? onApply : null;
        this.setDialogMode('edit');
        var dlg = document.getElementById('text-detail-dialog');
        var read = document.getElementById('text-detail-dialog-read');
        var ed = document.getElementById('text-detail-dialog-editor');
        var head = document.getElementById('text-detail-dialog-title');
        if (!dlg || !ed || !head) return;
        head.textContent = title || 'Edit';
        if (read) read.textContent = '';
        ed.value = initialValue || '';
        ed.maxLength = maxLen > 0 ? maxLen : 500;
        dlg.showModal();
        setTimeout(function () { ed.focus(); }, 0);
    },

    closeDialog: function () {
        this._onEditApply = null;
        var dlg = document.getElementById('text-detail-dialog');
        if (dlg) dlg.close();
        this.setDialogMode('read');
    },

    applyEditor: function () {
        var ed = document.getElementById('text-detail-dialog-editor');
        var fn = this._onEditApply;
        this._onEditApply = null;
        if (fn && ed) fn(ed.value);
        var dlg = document.getElementById('text-detail-dialog');
        if (dlg) dlg.close();
        this.setDialogMode('read');
    },

    syncPreview: function (root) {
        if (!root) return;
        var fullEl = root.querySelector('.expandable-full');
        var prev = root.querySelector('.expandable-note-preview');
        var btn = root.querySelector('.expandable-note-open');
        if (!fullEl || !prev || !btn) return;
        var full = (fullEl.textContent || '').trim();
        if (!full) {
            prev.textContent = '';
            btn.hidden = true;
            return;
        }
        if (full.length <= MEALPILOT_PREVIEW_CHARS) {
            prev.textContent = full;
            btn.hidden = true;
        } else {
            prev.textContent = full.substring(0, MEALPILOT_PREVIEW_CHARS) + '…';
            btn.hidden = false;
        }
    },

    wire: function (root) {
        if (!root || root.dataset.expandableWired === '1') return;
        root.dataset.expandableWired = '1';
        var btn = root.querySelector('.expandable-note-open');
        var fullEl = root.querySelector('.expandable-full');
        if (!btn || !fullEl) return;
        var title = root.getAttribute('data-dialog-title') || 'Details';
        btn.addEventListener('click', function () {
            window.MealPilotExpandable.openDialog(title, (fullEl.textContent || '').trim());
        });
    },

    initAll: function () {
        document.querySelectorAll('[data-expandable]').forEach(function (root) {
            window.MealPilotExpandable.syncPreview(root);
            window.MealPilotExpandable.wire(root);
        });
    }
};

function mealPilotInitTextDetailDialog() {
    var dlg = document.getElementById('text-detail-dialog');
    if (!dlg) return;
    dlg.addEventListener('click', function (e) {
        if (e.target === dlg) window.MealPilotExpandable.closeDialog();
    });
    var cancel = document.getElementById('text-detail-dialog-cancel');
    var apply = document.getElementById('text-detail-dialog-apply');
    if (cancel) {
        cancel.addEventListener('click', function () {
            window.MealPilotExpandable.closeDialog();
        });
    }
    if (apply) {
        apply.addEventListener('click', function () {
            window.MealPilotExpandable.applyEditor();
        });
    }
    window.MealPilotExpandable.setDialogMode('read');
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', function () {
        mealPilotInitTextDetailDialog();
        window.MealPilotExpandable.initAll();
    });
} else {
    mealPilotInitTextDetailDialog();
    window.MealPilotExpandable.initAll();
}

// Sidebar toggle (mobile)
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebar-overlay');
    sidebar?.classList.toggle('open');
    if (overlay) {
        overlay.style.display = overlay.style.display === 'block' ? 'none' : 'block';
    }
}

// Auto-dismiss flash toasts after 5 seconds
const flashToast = document.getElementById('flash-toast');
if (flashToast) {
    setTimeout(() => {
        flashToast.style.transition = 'opacity .4s';
        flashToast.style.opacity = '0';
        setTimeout(() => flashToast.remove(), 400);
    }, 5000);
}
