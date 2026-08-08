export class Modal {
    constructor(options = {}) {
        this.options = {
            title: 'Modal',
            content: '',
            onSave: null,
            onCancel: null,
            ...options
        };
        this.modal = null;
    }

    open() {
        this.createModal();
        document.body.appendChild(this.modal);
        
        // Trigger animation
        requestAnimationFrame(() => {
            this.modal.classList.add('active');
        });

        this.attachEventListeners();
    }

    close() {
        if (this.modal) {
            this.modal.classList.remove('active');
            setTimeout(() => {
                this.modal?.remove();
                this.modal = null;
            }, 300);
        }
    }

    createModal() {
        this.modal = document.createElement('div');
        this.modal.className = 'modal';
        this.modal.innerHTML = `
            <div class="modal-content">
                <div class="modal-header">
                    <h3>${this.options.title}</h3>
                    <button class="modal-close" id="modalClose">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <div class="modal-body">
                    ${this.options.content}
                </div>
                <div class="modal-footer">
                    <button class="btn btn-secondary" id="modalCancel">Cancel</button>
                    <button class="btn btn-primary" id="modalSave">Save</button>
                </div>
            </div>
        `;
    }

    attachEventListeners() {
        const closeBtn = this.modal.querySelector('#modalClose');
        const cancelBtn = this.modal.querySelector('#modalCancel');
        const saveBtn = this.modal.querySelector('#modalSave');

        closeBtn?.addEventListener('click', () => this.close());
        cancelBtn?.addEventListener('click', () => {
            if (this.options.onCancel) this.options.onCancel();
            this.close();
        });
        saveBtn?.addEventListener('click', () => {
            if (this.options.onSave) {
                const formData = this.getFormData();
                this.options.onSave(formData);
            }
            this.close();
        });

        // Close on backdrop click
        this.modal.addEventListener('click', (e) => {
            if (e.target === this.modal) {
                this.close();
            }
        });

        // Close on Escape key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && this.modal) {
                this.close();
            }
        });
    }

    getFormData() {
        const form = this.modal.querySelector('form');
        if (!form) return {};

        const formData = new FormData(form);
        const data = {};
        
        formData.forEach((value, key) => {
            data[key] = value;
        });

        return data;
    }

    static alert(message, title = 'Alert') {
        const modal = new Modal({
            title: title,
            content: `<p>${message}</p>`,
            onSave: null
        });
        modal.open();
        
        // Hide cancel button for alerts
        setTimeout(() => {
            const cancelBtn = modal.modal?.querySelector('#modalCancel');
            if (cancelBtn) cancelBtn.style.display = 'none';
        }, 0);
    }

    static confirm(message, onConfirm, title = 'Confirm') {
        const modal = new Modal({
            title: title,
            content: `<p>${message}</p>`,
            onSave: () => {
                if (onConfirm) onConfirm();
            }
        });
        modal.open();
        return modal;
    }
}
