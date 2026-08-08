export class DataTable {
    constructor(containerId, options = {}) {
        this.container = document.getElementById(containerId);
        this.options = {
            columns: [],
            data: [],
            onEdit: null,
            onDelete: null,
            onView: null,
            ...options
        };
        this.currentPage = 1;
        this.pageSize = 10;
        this.searchTerm = '';
        this.filteredData = [];
    }

    render() {
        this.filteredData = this.filterData();
        const totalPages = Math.ceil(this.filteredData.length / this.pageSize);
        const start = (this.currentPage - 1) * this.pageSize;
        const paginatedData = this.filteredData.slice(start, start + this.pageSize);

        this.container.innerHTML = `
            <div class="table-container">
                <div class="table-toolbar">
                    <div class="search-box">
                        <i class="fas fa-search"></i>
                        <input type="text" id="tableSearch" placeholder="Search..." value="${this.searchTerm}">
                    </div>
                    <span class="table-info">${this.filteredData.length} records</span>
                </div>
                <table class="data-table">
                    <thead>
                        <tr>
                            ${this.options.columns.map(col => `
                                <th>${col.header}</th>
                            `).join('')}
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${paginatedData.length === 0 ? `
                            <tr>
                                <td colspan="${this.options.columns.length + 1}" class="empty-state">
                                    No records found
                                </td>
                            </tr>
                        ` : paginatedData.map(row => `
                            <tr>
                                ${this.options.columns.map(col => `
                                    <td>${this.formatCell(row[col.field], col.type)}</td>
                                `).join('')}
                                <td class="actions">
                                    ${this.options.onView ? `
                                        <button class="btn btn-sm btn-secondary" data-action="view" data-id="${row.id}">
                                            <i class="fas fa-eye"></i>
                                        </button>
                                    ` : ''}
                                    ${this.options.onEdit ? `
                                        <button class="btn btn-sm btn-primary" data-action="edit" data-id="${row.id}">
                                            <i class="fas fa-edit"></i>
                                        </button>
                                    ` : ''}
                                    ${this.options.onDelete ? `
                                        <button class="btn btn-sm btn-danger" data-action="delete" data-id="${row.id}">
                                            <i class="fas fa-trash"></i>
                                        </button>
                                    ` : ''}
                                </td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
                ${totalPages > 1 ? `
                    <div class="pagination">
                        <button class="btn btn-sm" ${this.currentPage === 1 ? 'disabled' : ''} data-page="prev">
                            <i class="fas fa-chevron-left"></i>
                        </button>
                        <span>Page ${this.currentPage} of ${totalPages}</span>
                        <button class="btn btn-sm" ${this.currentPage === totalPages ? 'disabled' : ''} data-page="next">
                            <i class="fas fa-chevron-right"></i>
                        </button>
                    </div>
                ` : ''}
            </div>
        `;

        this.attachEventListeners();
    }

    attachEventListeners() {
        // Search
        const searchInput = this.container.querySelector('#tableSearch');
        if (searchInput) {
            searchInput.addEventListener('input', (e) => {
                this.searchTerm = e.target.value;
                this.currentPage = 1;
                this.render();
            });
        }

        // Actions
        const actionButtons = this.container.querySelectorAll('[data-action]');
        actionButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                const action = e.currentTarget.dataset.action;
                const id = e.currentTarget.dataset.id;
                
                switch(action) {
                    case 'view':
                        if (this.options.onView) this.options.onView(id);
                        break;
                    case 'edit':
                        if (this.options.onEdit) this.options.onEdit(id);
                        break;
                    case 'delete':
                        if (this.options.onDelete && confirm('Are you sure you want to delete this item?')) {
                            this.options.onDelete(id);
                        }
                        break;
                }
            });
        });

        // Pagination
        const prevBtn = this.container.querySelector('[data-page="prev"]');
        const nextBtn = this.container.querySelector('[data-page="next"]');

        if (prevBtn) {
            prevBtn.addEventListener('click', () => {
                if (this.currentPage > 1) {
                    this.currentPage--;
                    this.render();
                }
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', () => {
                const totalPages = Math.ceil(this.filteredData.length / this.pageSize);
                if (this.currentPage < totalPages) {
                    this.currentPage++;
                    this.render();
                }
            });
        }
    }

    filterData() {
        if (!this.searchTerm) return this.options.data;
        
        const term = this.searchTerm.toLowerCase();
        return this.options.data.filter(row => {
            return this.options.columns.some(col => {
                const value = String(row[col.field] || '').toLowerCase();
                return value.includes(term);
            });
        });
    }

    formatCell(value, type) {
        if (value === null || value === undefined) return '-';
        
        switch(type) {
            case 'date':
                return new Date(value).toLocaleDateString();
            case 'datetime':
                return new Date(value).toLocaleString();
            case 'currency':
                return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
            case 'boolean':
                return value ? '<span class="badge badge-success">Yes</span>' : '<span class="badge badge-secondary">No</span>';
            case 'status':
                const statusClass = this.getStatusClass(value);
                return `<span class="badge ${statusClass}">${value}</span>`;
            default:
                return value;
        }
    }

    getStatusClass(status) {
        switch(String(status).toLowerCase()) {
            case 'active':
            case 'completed':
            case 'approved':
            case 'paid':
                return 'badge-success';
            case 'inactive':
            case 'draft':
            case 'pending':
                return 'badge-warning';
            case 'cancelled':
            case 'rejected':
            case 'overdue':
                return 'badge-danger';
            default:
                return 'badge-info';
        }
    }

    setData(data) {
        this.options.data = data;
        this.currentPage = 1;
        this.render();
    }

    refresh() {
        this.render();
    }
}
