// BizFlow Learn - Frontend Application
// Complete working version with real API integration

const API_BASE_URL = (() => {
    const meta = document.querySelector('meta[name="api-base-url"]');
    if (meta && meta.content) return meta.content;
    if (window.BIZFLOW_API_URL) return window.BIZFLOW_API_URL;
    return 'http://localhost:5000/api';
})();

// State management
const state = {
    currentUser: null,
    token: null,
    companies: [],
    employees: [],
    suppliers: [],
    customers: [],
    modules: [],
    progress: [],
    currentPage: 'dashboard',
    isAuthenticated: false
};

// Utility functions
const utils = {
    escapeHtml(str) {
        if (str === null || str === undefined) return '';
        const div = document.createElement('div');
        div.textContent = str;
        return div.innerHTML;
    },

    showToast(message, type = 'info') {
        const container = document.getElementById('toastContainer');
        if (!container) return;
        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        const icon = document.createElement('i');
        icon.className = `fas fa-${type === 'success' ? 'check-circle' : type === 'error' ? 'exclamation-circle' : 'info-circle'}`;
        const span = document.createElement('span');
        span.textContent = message;
        toast.appendChild(icon);
        toast.appendChild(span);
        container.appendChild(toast);
        setTimeout(() => toast.remove(), 3000);
    },

    formatDate(date) {
        if (!date) return 'N/A';
        return new Date(date).toLocaleDateString();
    },

    formatCurrency(amount) {
        if (amount === null || amount === undefined) return 'N/A';
        return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount);
    },

    generateId() {
        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function(c) {
            const r = Math.random() * 16 | 0;
            const v = c === 'x' ? r : (r & 0x3 | 0x8);
            return v.toString(16);
        });
    },

    getAuthHeaders() {
        const token = localStorage.getItem('token');
        return token ? { 'Authorization': `Bearer ${token}`, 'Content-Type': 'application/json' } : { 'Content-Type': 'application/json' };
    }
};

// API functions with real backend integration
const api = {
    async request(endpoint, options = {}) {
        try {
            const url = `${API_BASE_URL}${endpoint}`;
            const headers = utils.getAuthHeaders();
            
            const response = await fetch(url, {
                ...options,
                headers: { ...headers, ...options.headers }
            });

            if (response.status === 401) {
                // Token expired, try to refresh or logout
                localStorage.removeItem('token');
                localStorage.removeItem('refreshToken');
                localStorage.removeItem('user');
                window.location.href = 'login.html';
                return null;
            }

            if (!response.ok) {
                const error = await response.json().catch(() => ({ message: `HTTP ${response.status}` }));
                throw new Error(error.message || `HTTP ${response.status}`);
            }

            const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('application/json')) {
                return await response.json();
            }
            return await response.text();
        } catch (error) {
            console.error('API Error:', error);
            utils.showToast(error.message || 'Request failed', 'error');
            throw error;
        }
    },

    async get(endpoint) {
        return this.request(endpoint, { method: 'GET' });
    },

    async post(endpoint, data) {
        return this.request(endpoint, {
            method: 'POST',
            body: JSON.stringify(data)
        });
    },

    async put(endpoint, data) {
        return this.request(endpoint, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    },

    async delete(endpoint) {
        return this.request(endpoint, { method: 'DELETE' });
    },

    // Auth endpoints
    async login(email, password) {
        return this.post('/auth/login', { email, password });
    },

    async register(email, password, firstName, lastName) {
        return this.post('/auth/register', { email, password, firstName, lastName });
    },

    async logout() {
        return this.post('/auth/logout', {});
    },

    async getCurrentUser() {
        return this.get('/auth/me');
    },

    // Companies
    async getCompanies() {
        return this.get('/companies');
    },

    async createCompany(data) {
        return this.post('/companies', data);
    },

    async updateCompany(id, data) {
        return this.put(`/companies/${id}`, data);
    },

    async deleteCompany(id) {
        return this.delete(`/companies/${id}`);
    },

    // Employees
    async getEmployees() {
        return this.get('/employees');
    },

    async createEmployee(data) {
        return this.post('/employees', data);
    },

    async updateEmployee(id, data) {
        return this.put(`/employees/${id}`, data);
    },

    async deleteEmployee(id) {
        return this.delete(`/employees/${id}`);
    },

    // Suppliers
    async getSuppliers() {
        return this.get('/suppliers');
    },

    async createSupplier(data) {
        return this.post('/suppliers', data);
    },

    async updateSupplier(id, data) {
        return this.put(`/suppliers/${id}`, data);
    },

    async deleteSupplier(id) {
        return this.delete(`/suppliers/${id}`);
    },

    // Customers
    async getCustomers() {
        return this.get('/customers');
    },

    async createCustomer(data) {
        return this.post('/customers', data);
    },

    async updateCustomer(id, data) {
        return this.put(`/customers/${id}`, data);
    },

    async deleteCustomer(id) {
        return this.delete(`/customers/${id}`);
    },

    // Learning Modules
    async getModules() {
        return this.get('/learning/modules');
    },

    async getModuleById(id) {
        return this.get(`/learning/modules/${id}`);
    },

    async createModule(data) {
        return this.post('/learning/modules', data);
    },

    async updateModule(id, data) {
        return this.put(`/learning/modules/${id}`, data);
    },

    async deleteModule(id) {
        return this.delete(`/learning/modules/${id}`);
    },

    async publishModule(id) {
        return this.post(`/learning/modules/${id}/publish`, {});
    },

    // Learning Progress
    async getUserProgress(userId) {
        return this.get(`/learning/progress/${userId}`);
    },

    // Reports
    async getDashboardStats() {
        return this.get('/reports/dashboard');
    },

    async getLearningStats() {
        return this.get('/reports/learning');
    },

    async getProcurementStats() {
        return this.get('/reports/procurement');
    },

    async getSalesStats() {
        return this.get('/reports/sales');
    },

    async getInventoryStats() {
        return this.get('/reports/inventory');
    },

    async getHrStats() {
        return this.get('/reports/hr');
    }
};

// Main Application Object
const app = {
    init() {
        this.checkAuth();
        this.setupNavigation();
        this.setupEventListeners();
        this.setupTabs();
        
        if (state.isAuthenticated) {
            this.loadInitialData();
        }
    },

    checkAuth() {
        const token = localStorage.getItem('token');
        const user = localStorage.getItem('user');
        
        if (token && user) {
            state.token = token;
            state.currentUser = JSON.parse(user);
            state.isAuthenticated = true;
            this.updateUserInfo();
        } else {
            // Redirect to login if not on login page
            if (!window.location.pathname.includes('login.html')) {
                window.location.href = 'login.html';
            }
        }
    },

    updateUserInfo() {
        const userName = document.getElementById('userName');
        const userRole = document.getElementById('userRole');
        
        if (userName && state.currentUser) {
            userName.textContent = `${state.currentUser.firstName} ${state.currentUser.lastName}`;
        }
        if (userRole && state.currentUser) {
            userRole.textContent = state.currentUser.roles?.[0] || 'User';
        }
    },

    async loadInitialData() {
        try {
            await Promise.all([
                this.loadDashboard(),
                this.loadCompanies(),
                this.loadEmployees(),
                this.loadSuppliers(),
                this.loadCustomers(),
                this.loadModules()
            ]);
        } catch (error) {
            console.error('Error loading initial data:', error);
        }
    },

    setupNavigation() {
        const navItems = document.querySelectorAll('.nav-item');
        navItems.forEach(item => {
            item.addEventListener('click', (e) => {
                e.preventDefault();
                const page = item.dataset.page;
                if (page) {
                    this.navigateTo(page);
                }
            });
        });

        // Sidebar toggle
        const sidebarToggle = document.getElementById('sidebarToggle');
        if (sidebarToggle) {
            sidebarToggle.addEventListener('click', () => {
                document.getElementById('sidebar').classList.toggle('collapsed');
            });
        }

        // Logout button
        const logoutBtn = document.getElementById('logoutBtn');
        if (logoutBtn) {
            logoutBtn.addEventListener('click', () => this.handleLogout());
        }
    },

    setupTabs() {
        document.querySelectorAll('.tabs').forEach(tabContainer => {
            tabContainer.addEventListener('click', (e) => {
                if (e.target.classList.contains('tab-btn')) {
                    const tabId = e.target.dataset.tab;
                    const container = e.target.closest('.page');
                    
                    // Update active tab button
                    container.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
                    e.target.classList.add('active');
                    
                    // Update active tab content
                    container.querySelectorAll('.tab-content').forEach(content => content.classList.remove('active'));
                    const tabContent = container.querySelector(`#${tabId}`);
                    if (tabContent) {
                        tabContent.classList.add('active');
                    }
                }
            });
        });
    },

    setupEventListeners() {
        // Modal controls
        const modalClose = document.getElementById('modalClose');
        const modalCancel = document.getElementById('modalCancel');
        
        if (modalClose) modalClose.addEventListener('click', () => this.closeModal());
        if (modalCancel) modalCancel.addEventListener('click', () => this.closeModal());

        // Close modal on backdrop click
        const modal = document.getElementById('modal');
        if (modal) {
            modal.addEventListener('click', (e) => {
                if (e.target === modal) this.closeModal();
            });
        }

        // Search and filters
        const moduleSearch = document.getElementById('moduleSearch');
        if (moduleSearch) {
            moduleSearch.addEventListener('input', (e) => this.filterModules(e.target.value));
        }

        const categoryFilter = document.getElementById('categoryFilter');
        if (categoryFilter) {
            categoryFilter.addEventListener('change', () => this.renderModules());
        }

        const difficultyFilter = document.getElementById('difficultyFilter');
        if (difficultyFilter) {
            difficultyFilter.addEventListener('change', () => this.renderModules());
        }
    },

    navigateTo(page) {
        // Update active nav item
        document.querySelectorAll('.nav-item').forEach(item => {
            item.classList.toggle('active', item.dataset.page === page);
        });

        // Show selected page
        document.querySelectorAll('.page').forEach(p => {
            p.classList.toggle('active', p.id === page);
        });

        // Update breadcrumb
        const breadcrumb = document.getElementById('breadcrumb');
        if (breadcrumb) {
            breadcrumb.textContent = '';
            const home = document.createElement('span');
            home.textContent = 'Home';
            breadcrumb.appendChild(home);
            const sep = document.createElement('span');
            sep.className = 'separator';
            sep.textContent = '/';
            breadcrumb.appendChild(sep);
            const active = document.createElement('span');
            active.className = 'active';
            active.textContent = pageNames[page] || page;
            breadcrumb.appendChild(active);
        }

        state.currentPage = page;

        // Load page-specific data
        switch(page) {
            case 'dashboard':
                this.loadDashboard();
                break;
            case 'companies':
                this.loadCompanies();
                break;
            case 'employees':
                this.loadEmployees();
                break;
            case 'suppliers':
                this.loadSuppliers();
                break;
            case 'customers':
                this.loadCustomers();
                break;
            case 'learning-hub':
                this.loadModules();
                break;
            case 'reports':
                this.loadReports();
                break;
        }
    },

    // Authentication Handlers
    async handleLogin(email, password) {
        try {
            const response = await api.login(email, password);
            if (response && response.token) {
                localStorage.setItem('token', response.token);
                localStorage.setItem('refreshToken', response.refreshToken);
                localStorage.setItem('user', JSON.stringify(response.user));
                state.token = response.token;
                state.currentUser = response.user;
                state.isAuthenticated = true;
                window.location.href = 'index.html';
            }
        } catch (error) {
            utils.showToast('Invalid email or password', 'error');
        }
    },

    async handleRegister(email, password, firstName, lastName) {
        try {
            const response = await api.register(email, password, firstName, lastName);
            if (response) {
                utils.showToast('Registration successful! Please login.', 'success');
                return true;
            }
        } catch (error) {
            utils.showToast(error.message || 'Registration failed', 'error');
            return false;
        }
    },

    async handleLogout() {
        try {
            await api.logout();
        } catch (error) {
            console.error('Logout error:', error);
        } finally {
            localStorage.removeItem('token');
            localStorage.removeItem('refreshToken');
            localStorage.removeItem('user');
            state.token = null;
            state.currentUser = null;
            state.isAuthenticated = false;
            window.location.href = 'login.html';
        }
    },

    // Dashboard
    async loadDashboard() {
        try {
            const stats = await api.getDashboardStats();
            const learningStats = await api.getLearningStats();
            
            // Update stats
            if (stats) {
                document.getElementById('totalModules').textContent = stats.modules || 0;
                document.getElementById('reportCompanies').textContent = stats.companies || 0;
                document.getElementById('reportEmployees').textContent = stats.employees || 0;
                document.getElementById('reportSuppliers').textContent = stats.suppliers || 0;
                document.getElementById('reportCustomers').textContent = stats.customers || 0;
            }

            if (learningStats) {
                document.getElementById('completedModules').textContent = learningStats.completedModules || 0;
                document.getElementById('averageScore').textContent = Math.round(learningStats.averageScore || 0) + '%';
            }

            // Load continue learning section
            if (state.currentUser) {
                const progress = await api.getUserProgress(state.currentUser.id);
                this.renderContinueLearning(progress || []);
            }
        } catch (error) {
            console.error('Error loading dashboard:', error);
        }
    },

    renderContinueLearning(progress) {
        const container = document.getElementById('continueLearning');
        if (!container) return;

        const inProgress = progress.filter(p => p.status === 'InProgress');
        
        if (inProgress.length === 0) {
            container.textContent = 'No modules in progress';
            return;
        }

        container.innerHTML = inProgress.slice(0, 3).map(p => `
            <div class="module-item">
                <div class="module-info">
                    <h4>${p.moduleTitle}</h4>
                    <div class="progress-bar">
                        <div class="progress-fill" style="width: ${p.progressPercentage}%"></div>
                    </div>
                    <span>${p.progressPercentage}% complete</span>
                </div>
                <button class="btn btn-primary btn-sm" onclick="app.startModule('${p.learningModuleId}')">
                    Continue
                </button>
            </div>
        `).join('');
    },

    // Companies
    async loadCompanies() {
        try {
            const companies = await api.getCompanies();
            state.companies = companies || [];
            this.renderCompanies();
        } catch (error) {
            console.error('Error loading companies:', error);
        }
    },

    renderCompanies() {
        const tbody = document.querySelector('#companiesTable tbody');
        if (!tbody) return;

        if (state.companies.length === 0) {
            tbody.textContent = 'No companies found';
            return;
        }

        tbody.innerHTML = state.companies.map(company => `
            <tr>
                <td>${utils.escapeHtml(company.name)}</td>
                <td>${utils.escapeHtml(company.email || 'N/A')}</td>
                <td>${utils.escapeHtml(company.phone || 'N/A')}</td>
                <td>${utils.escapeHtml(company.industry || 'N/A')}</td>
                <td><span class="badge ${company.isActive ? 'badge-success' : 'badge-danger'}">${company.isActive ? 'Active' : 'Inactive'}</span></td>
                <td>
                    <button class="btn btn-sm btn-secondary" onclick="app.editCompany('${company.id}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="app.deleteCompany('${company.id}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
    },

    showCompanyModal(company = null) {
        const isEdit = company !== null;
        document.getElementById('modalTitle').textContent = isEdit ? 'Edit Company' : 'Create Company';
        document.getElementById('modalBody').innerHTML = `
            <div class="form-group">
                <label>Name *</label>
                <input type="text" id="companyName" class="form-input" value="${company?.name || ''}" required>
            </div>
            <div class="form-group">
                <label>Legal Name</label>
                <input type="text" id="companyLegalName" class="form-input" value="${company?.legalName || ''}">
            </div>
            <div class="form-group">
                <label>Email</label>
                <input type="email" id="companyEmail" class="form-input" value="${company?.email || ''}">
            </div>
            <div class="form-group">
                <label>Phone</label>
                <input type="text" id="companyPhone" class="form-input" value="${company?.phone || ''}">
            </div>
            <div class="form-group">
                <label>Address</label>
                <textarea id="companyAddress" class="form-input" rows="2">${company?.address || ''}</textarea>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>City</label>
                    <input type="text" id="companyCity" class="form-input" value="${company?.city || ''}">
                </div>
                <div class="form-group">
                    <label>Country</label>
                    <input type="text" id="companyCountry" class="form-input" value="${company?.country || ''}">
                </div>
            </div>
            <div class="form-group">
                <label>Tax ID</label>
                <input type="text" id="companyTaxId" class="form-input" value="${company?.taxId || ''}">
            </div>
            <div class="form-group">
                <label>Website</label>
                <input type="url" id="companyWebsite" class="form-input" value="${company?.website || ''}">
            </div>
        `;
        
        document.getElementById('modalSave').onclick = () => this.saveCompany(company?.id);
        document.getElementById('modal').classList.add('active');
    },

    async saveCompany(id = null) {
        const companyData = {
            name: document.getElementById('companyName').value,
            legalName: document.getElementById('companyLegalName').value || null,
            email: document.getElementById('companyEmail').value || null,
            phone: document.getElementById('companyPhone').value || null,
            address: document.getElementById('companyAddress').value || null,
            city: document.getElementById('companyCity').value || null,
            country: document.getElementById('companyCountry').value || null,
            taxId: document.getElementById('companyTaxId').value || null,
            website: document.getElementById('companyWebsite').value || null
        };

        if (!companyData.name) {
            utils.showToast('Company name is required', 'error');
            return;
        }

        try {
            if (id) {
                await api.updateCompany(id, companyData);
                utils.showToast('Company updated successfully', 'success');
            } else {
                await api.createCompany(companyData);
                utils.showToast('Company created successfully', 'success');
            }
            this.closeModal();
            await this.loadCompanies();
        } catch (error) {
            console.error('Error saving company:', error);
        }
    },

    editCompany(id) {
        const company = state.companies.find(c => c.id === id);
        if (company) {
            this.showCompanyModal(company);
        }
    },

    async deleteCompany(id) {
        if (confirm('Are you sure you want to delete this company?')) {
            try {
                await api.deleteCompany(id);
                utils.showToast('Company deleted successfully', 'success');
                await this.loadCompanies();
            } catch (error) {
                console.error('Error deleting company:', error);
            }
        }
    },

    // Employees
    async loadEmployees() {
        try {
            const employees = await api.getEmployees();
            state.employees = employees || [];
            this.renderEmployees();
        } catch (error) {
            console.error('Error loading employees:', error);
        }
    },

    renderEmployees() {
        const tbody = document.querySelector('#employeesTable tbody');
        if (!tbody) return;

        if (state.employees.length === 0) {
            tbody.textContent = 'No employees found';
            return;
        }

        tbody.innerHTML = state.employees.map(emp => `
            <tr>
                <td>${utils.escapeHtml(emp.employeeCode)}</td>
                <td>${utils.escapeHtml(emp.fullName)}</td>
                <td>${utils.escapeHtml(emp.email || 'N/A')}</td>
                <td>${utils.escapeHtml(emp.departmentName || 'N/A')}</td>
                <td>${utils.escapeHtml(emp.designationTitle || 'N/A')}</td>
                <td><span class="badge ${emp.status === 'Active' ? 'badge-success' : 'badge-warning'}">${utils.escapeHtml(emp.status)}</span></td>
                <td>
                    <button class="btn btn-sm btn-secondary" onclick="app.editEmployee('${emp.id}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="app.deleteEmployee('${emp.id}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
    },

    showEmployeeModal(employee = null) {
        const isEdit = employee !== null;
        document.getElementById('modalTitle').textContent = isEdit ? 'Edit Employee' : 'Create Employee';
        document.getElementById('modalBody').innerHTML = `
            <div class="form-row">
                <div class="form-group">
                    <label>Employee Code *</label>
                    <input type="text" id="empCode" class="form-input" value="${employee?.employeeCode || ''}" required>
                </div>
                <div class="form-group">
                    <label>Employment Type</label>
                    <select id="empType" class="form-select">
                        <option value="FullTime" ${employee?.employmentType === 'FullTime' ? 'selected' : ''}>Full Time</option>
                        <option value="PartTime" ${employee?.employmentType === 'PartTime' ? 'selected' : ''}>Part Time</option>
                        <option value="Contract" ${employee?.employmentType === 'Contract' ? 'selected' : ''}>Contract</option>
                    </select>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>First Name *</label>
                    <input type="text" id="empFirstName" class="form-input" value="${employee?.firstName || ''}" required>
                </div>
                <div class="form-group">
                    <label>Last Name *</label>
                    <input type="text" id="empLastName" class="form-input" value="${employee?.lastName || ''}" required>
                </div>
            </div>
            <div class="form-group">
                <label>Email</label>
                <input type="email" id="empEmail" class="form-input" value="${employee?.email || ''}">
            </div>
            <div class="form-group">
                <label>Phone</label>
                <input type="text" id="empPhone" class="form-input" value="${employee?.phone || ''}">
            </div>
            <div class="form-group">
                <label>Address</label>
                <textarea id="empAddress" class="form-input" rows="2">${employee?.address || ''}</textarea>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Hire Date</label>
                    <input type="date" id="empHireDate" class="form-input" value="${employee?.hireDate ? new Date(employee.hireDate).toISOString().split('T')[0] : ''}">
                </div>
                <div class="form-group">
                    <label>Salary</label>
                    <input type="number" id="empSalary" class="form-input" value="${employee?.salary || ''}">
                </div>
            </div>
        `;
        
        document.getElementById('modalSave').onclick = () => this.saveEmployee(employee?.id);
        document.getElementById('modal').classList.add('active');
    },

    async saveEmployee(id = null) {
        const employeeData = {
            employeeCode: document.getElementById('empCode').value,
            firstName: document.getElementById('empFirstName').value,
            lastName: document.getElementById('empLastName').value,
            email: document.getElementById('empEmail').value || null,
            phone: document.getElementById('empPhone').value || null,
            address: document.getElementById('empAddress').value || null,
            hireDate: document.getElementById('empHireDate').value ? new Date(document.getElementById('empHireDate').value) : new Date(),
            salary: document.getElementById('empSalary').value ? parseFloat(document.getElementById('empSalary').value) : null,
            employmentType: document.getElementById('empType').value,
            companyId: state.companies[0]?.id || '00000000-0000-0000-0000-000000000000'
        };

        if (!employeeData.employeeCode || !employeeData.firstName || !employeeData.lastName) {
            utils.showToast('Please fill in all required fields', 'error');
            return;
        }

        try {
            if (id) {
                await api.updateEmployee(id, employeeData);
                utils.showToast('Employee updated successfully', 'success');
            } else {
                await api.createEmployee(employeeData);
                utils.showToast('Employee created successfully', 'success');
            }
            this.closeModal();
            await this.loadEmployees();
        } catch (error) {
            console.error('Error saving employee:', error);
        }
    },

    editEmployee(id) {
        const employee = state.employees.find(e => e.id === id);
        if (employee) {
            this.showEmployeeModal(employee);
        }
    },

    async deleteEmployee(id) {
        if (confirm('Are you sure you want to delete this employee?')) {
            try {
                await api.deleteEmployee(id);
                utils.showToast('Employee deleted successfully', 'success');
                await this.loadEmployees();
            } catch (error) {
                console.error('Error deleting employee:', error);
            }
        }
    },

    // Suppliers
    async loadSuppliers() {
        try {
            const suppliers = await api.getSuppliers();
            state.suppliers = suppliers || [];
            this.renderSuppliers();
        } catch (error) {
            console.error('Error loading suppliers:', error);
        }
    },

    renderSuppliers() {
        const tbody = document.querySelector('#suppliersTable tbody');
        if (!tbody) return;

        if (state.suppliers.length === 0) {
            tbody.textContent = 'No suppliers found';
            return;
        }

        tbody.innerHTML = state.suppliers.map(supplier => `
            <tr>
                <td>${utils.escapeHtml(supplier.name)}</td>
                <td>${utils.escapeHtml(supplier.contactPerson || 'N/A')}</td>
                <td>${utils.escapeHtml(supplier.email || 'N/A')}</td>
                <td>${utils.escapeHtml(supplier.phone || 'N/A')}</td>
                <td>${supplier.leadTimeDays || 0} days</td>
                <td><span class="badge ${supplier.isActive ? 'badge-success' : 'badge-danger'}">${supplier.isActive ? 'Active' : 'Inactive'}</span></td>
                <td>
                    <button class="btn btn-sm btn-secondary" onclick="app.editSupplier('${supplier.id}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="app.deleteSupplier('${supplier.id}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
    },

    showSupplierModal(supplier = null) {
        const isEdit = supplier !== null;
        document.getElementById('modalTitle').textContent = isEdit ? 'Edit Supplier' : 'Create Supplier';
        document.getElementById('modalBody').innerHTML = `
            <div class="form-row">
                <div class="form-group">
                    <label>Code *</label>
                    <input type="text" id="supplierCode" class="form-input" value="${supplier?.code || ''}" required>
                </div>
                <div class="form-group">
                    <label>Name *</label>
                    <input type="text" id="supplierName" class="form-input" value="${supplier?.name || ''}" required>
                </div>
            </div>
            <div class="form-group">
                <label>Contact Person</label>
                <input type="text" id="supplierContact" class="form-input" value="${supplier?.contactPerson || ''}">
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Email</label>
                    <input type="email" id="supplierEmail" class="form-input" value="${supplier?.email || ''}">
                </div>
                <div class="form-group">
                    <label>Phone</label>
                    <input type="text" id="supplierPhone" class="form-input" value="${supplier?.phone || ''}">
                </div>
            </div>
            <div class="form-group">
                <label>Address</label>
                <textarea id="supplierAddress" class="form-input" rows="2">${supplier?.address || ''}</textarea>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>City</label>
                    <input type="text" id="supplierCity" class="form-input" value="${supplier?.city || ''}">
                </div>
                <div class="form-group">
                    <label>Country</label>
                    <input type="text" id="supplierCountry" class="form-input" value="${supplier?.country || ''}">
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Payment Terms</label>
                    <input type="text" id="supplierPaymentTerms" class="form-input" value="${supplier?.paymentTerms || ''}">
                </div>
                <div class="form-group">
                    <label>Lead Time (Days)</label>
                    <input type="number" id="supplierLeadTime" class="form-input" value="${supplier?.leadTimeDays || 0}">
                </div>
            </div>
        `;
        
        document.getElementById('modalSave').onclick = () => this.saveSupplier(supplier?.id);
        document.getElementById('modal').classList.add('active');
    },

    async saveSupplier(id = null) {
        const supplierData = {
            code: document.getElementById('supplierCode').value,
            name: document.getElementById('supplierName').value,
            contactPerson: document.getElementById('supplierContact').value || null,
            email: document.getElementById('supplierEmail').value || null,
            phone: document.getElementById('supplierPhone').value || null,
            address: document.getElementById('supplierAddress').value || null,
            city: document.getElementById('supplierCity').value || null,
            country: document.getElementById('supplierCountry').value || null,
            paymentTerms: document.getElementById('supplierPaymentTerms').value || null,
            leadTimeDays: parseInt(document.getElementById('supplierLeadTime').value) || 0
        };

        if (!supplierData.code || !supplierData.name) {
            utils.showToast('Code and name are required', 'error');
            return;
        }

        try {
            if (id) {
                await api.updateSupplier(id, supplierData);
                utils.showToast('Supplier updated successfully', 'success');
            } else {
                await api.createSupplier(supplierData);
                utils.showToast('Supplier created successfully', 'success');
            }
            this.closeModal();
            await this.loadSuppliers();
        } catch (error) {
            console.error('Error saving supplier:', error);
        }
    },

    editSupplier(id) {
        const supplier = state.suppliers.find(s => s.id === id);
        if (supplier) {
            this.showSupplierModal(supplier);
        }
    },

    async deleteSupplier(id) {
        if (confirm('Are you sure you want to delete this supplier?')) {
            try {
                await api.deleteSupplier(id);
                utils.showToast('Supplier deleted successfully', 'success');
                await this.loadSuppliers();
            } catch (error) {
                console.error('Error deleting supplier:', error);
            }
        }
    },

    // Customers
    async loadCustomers() {
        try {
            const customers = await api.getCustomers();
            state.customers = customers || [];
            this.renderCustomers();
        } catch (error) {
            console.error('Error loading customers:', error);
        }
    },

    renderCustomers() {
        const tbody = document.querySelector('#customersTable tbody');
        if (!tbody) return;

        if (state.customers.length === 0) {
            tbody.textContent = 'No customers found';
            return;
        }

        tbody.innerHTML = state.customers.map(customer => `
            <tr>
                <td>${utils.escapeHtml(customer.name)}</td>
                <td>${utils.escapeHtml(customer.contactPerson || 'N/A')}</td>
                <td>${utils.escapeHtml(customer.email || 'N/A')}</td>
                <td>${utils.escapeHtml(customer.phone || 'N/A')}</td>
                <td>${utils.formatCurrency(customer.creditLimit)}</td>
                <td><span class="badge ${customer.isActive ? 'badge-success' : 'badge-danger'}">${customer.isActive ? 'Active' : 'Inactive'}</span></td>
                <td>
                    <button class="btn btn-sm btn-secondary" onclick="app.editCustomer('${customer.id}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="app.deleteCustomer('${customer.id}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
    },

    showCustomerModal(customer = null) {
        const isEdit = customer !== null;
        document.getElementById('modalTitle').textContent = isEdit ? 'Edit Customer' : 'Create Customer';
        document.getElementById('modalBody').innerHTML = `
            <div class="form-row">
                <div class="form-group">
                    <label>Code *</label>
                    <input type="text" id="customerCode" class="form-input" value="${customer?.code || ''}" required>
                </div>
                <div class="form-group">
                    <label>Name *</label>
                    <input type="text" id="customerName" class="form-input" value="${customer?.name || ''}" required>
                </div>
            </div>
            <div class="form-group">
                <label>Contact Person</label>
                <input type="text" id="customerContact" class="form-input" value="${customer?.contactPerson || ''}">
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Email</label>
                    <input type="email" id="customerEmail" class="form-input" value="${customer?.email || ''}">
                </div>
                <div class="form-group">
                    <label>Phone</label>
                    <input type="text" id="customerPhone" class="form-input" value="${customer?.phone || ''}">
                </div>
            </div>
            <div class="form-group">
                <label>Address</label>
                <textarea id="customerAddress" class="form-input" rows="2">${customer?.address || ''}</textarea>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>City</label>
                    <input type="text" id="customerCity" class="form-input" value="${customer?.city || ''}">
                </div>
                <div class="form-group">
                    <label>Country</label>
                    <input type="text" id="customerCountry" class="form-input" value="${customer?.country || ''}">
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Payment Terms</label>
                    <input type="text" id="customerPaymentTerms" class="form-input" value="${customer?.paymentTerms || ''}">
                </div>
                <div class="form-group">
                    <label>Credit Limit</label>
                    <input type="number" id="customerCreditLimit" class="form-input" value="${customer?.creditLimit || 0}">
                </div>
            </div>
        `;
        
        document.getElementById('modalSave').onclick = () => this.saveCustomer(customer?.id);
        document.getElementById('modal').classList.add('active');
    },

    async saveCustomer(id = null) {
        const customerData = {
            code: document.getElementById('customerCode').value,
            name: document.getElementById('customerName').value,
            contactPerson: document.getElementById('customerContact').value || null,
            email: document.getElementById('customerEmail').value || null,
            phone: document.getElementById('customerPhone').value || null,
            address: document.getElementById('customerAddress').value || null,
            city: document.getElementById('customerCity').value || null,
            country: document.getElementById('customerCountry').value || null,
            paymentTerms: document.getElementById('customerPaymentTerms').value || null,
            creditLimit: parseFloat(document.getElementById('customerCreditLimit').value) || 0
        };

        if (!customerData.code || !customerData.name) {
            utils.showToast('Code and name are required', 'error');
            return;
        }

        try {
            if (id) {
                await api.updateCustomer(id, customerData);
                utils.showToast('Customer updated successfully', 'success');
            } else {
                await api.createCustomer(customerData);
                utils.showToast('Customer created successfully', 'success');
            }
            this.closeModal();
            await this.loadCustomers();
        } catch (error) {
            console.error('Error saving customer:', error);
        }
    },

    editCustomer(id) {
        const customer = state.customers.find(c => c.id === id);
        if (customer) {
            this.showCustomerModal(customer);
        }
    },

    async deleteCustomer(id) {
        if (confirm('Are you sure you want to delete this customer?')) {
            try {
                await api.deleteCustomer(id);
                utils.showToast('Customer deleted successfully', 'success');
                await this.loadCustomers();
            } catch (error) {
                console.error('Error deleting customer:', error);
            }
        }
    },

    // Learning Modules
    async loadModules() {
        try {
            const modules = await api.getModules();
            state.modules = modules || [];
            this.renderModules();
        } catch (error) {
            console.error('Error loading modules:', error);
        }
    },

    renderModules() {
        const grid = document.getElementById('modulesGrid');
        if (!grid) return;

        const categoryFilter = document.getElementById('categoryFilter')?.value || '';
        const difficultyFilter = document.getElementById('difficultyFilter')?.value || '';
        
        let filtered = state.modules;
        if (categoryFilter) filtered = filtered.filter(m => m.category === categoryFilter);
        if (difficultyFilter) filtered = filtered.filter(m => m.difficultyLevel === difficultyFilter);

        if (filtered.length === 0) {
            grid.textContent = 'No modules found';
            return;
        }

        grid.innerHTML = filtered.map(module => `
            <div class="module-card">
                <div class="module-thumbnail">
                    <i class="fas fa-graduation-cap"></i>
                </div>
                <div class="module-content">
                    <div class="module-title">${utils.escapeHtml(module.title)}</div>
                    <div class="module-description">${utils.escapeHtml(module.description || 'No description')}</div>
                    <div class="module-meta">
                        <span><i class="fas fa-tag"></i> ${utils.escapeHtml(module.category || 'General')}</span>
                        <span><i class="fas fa-signal"></i> ${utils.escapeHtml(module.difficultyLevel)}</span>
                        <span><i class="fas fa-clock"></i> ${module.estimatedDurationMinutes} min</span>
                    </div>
                </div>
                <div class="module-footer">
                    <span class="badge ${module.isPublished ? 'badge-success' : 'badge-warning'}">
                        ${module.isPublished ? 'Published' : 'Draft'}
                    </span>
                    <button class="btn btn-primary btn-sm" onclick="app.viewModule('${module.id}')">
                        ${module.isPublished ? 'Start Learning' : 'Edit'}
                    </button>
                </div>
            </div>
        `).join('');
    },

    filterModules(searchTerm) {
        const term = searchTerm.toLowerCase();
        const filtered = state.modules.filter(m => 
            m.title.toLowerCase().includes(term) || 
            (m.description && m.description.toLowerCase().includes(term))
        );
        
        const grid = document.getElementById('modulesGrid');
        if (!grid) return;

        if (filtered.length === 0) {
            grid.textContent = 'No modules found';
            return;
        }

        grid.innerHTML = filtered.map(module => `
            <div class="module-card">
                <div class="module-thumbnail">
                    <i class="fas fa-graduation-cap"></i>
                </div>
                <div class="module-content">
                    <div class="module-title">${utils.escapeHtml(module.title)}</div>
                    <div class="module-description">${utils.escapeHtml(module.description || 'No description')}</div>
                    <div class="module-meta">
                        <span><i class="fas fa-tag"></i> ${utils.escapeHtml(module.category || 'General')}</span>
                        <span><i class="fas fa-signal"></i> ${utils.escapeHtml(module.difficultyLevel)}</span>
                        <span><i class="fas fa-clock"></i> ${module.estimatedDurationMinutes} min</span>
                    </div>
                </div>
                <div class="module-footer">
                    <span class="badge ${module.isPublished ? 'badge-success' : 'badge-warning'}">
                        ${module.isPublished ? 'Published' : 'Draft'}
                    </span>
                    <button class="btn btn-primary btn-sm" onclick="app.viewModule('${module.id}')">
                        ${module.isPublished ? 'Start Learning' : 'Edit'}
                    </button>
                </div>
            </div>
        `).join('');
    },

    showModuleModal(module = null) {
        const isEdit = module !== null;
        document.getElementById('modalTitle').textContent = isEdit ? 'Edit Module' : 'Create Module';
        document.getElementById('modalBody').innerHTML = `
            <div class="form-group">
                <label>Title *</label>
                <input type="text" id="moduleTitle" class="form-input" value="${module?.title || ''}" required>
            </div>
            <div class="form-group">
                <label>Description</label>
                <textarea id="moduleDescription" class="form-input" rows="3">${module?.description || ''}</textarea>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <label>Category</label>
                    <select id="moduleCategory" class="form-select">
                        <option value="Procurement" ${module?.category === 'Procurement' ? 'selected' : ''}>Procurement</option>
                        <option value="Inventory" ${module?.category === 'Inventory' ? 'selected' : ''}>Inventory</option>
                        <option value="Sales" ${module?.category === 'Sales' ? 'selected' : ''}>Sales</option>
                        <option value="Finance" ${module?.category === 'Finance' ? 'selected' : ''}>Finance</option>
                        <option value="HR" ${module?.category === 'HR' ? 'selected' : ''}>HR</option>
                        <option value="Manufacturing" ${module?.category === 'Manufacturing' ? 'selected' : ''}>Manufacturing</option>
                    </select>
                </div>
                <div class="form-group">
                    <label>Difficulty Level</label>
                    <select id="moduleDifficulty" class="form-select">
                        <option value="Beginner" ${module?.difficultyLevel === 'Beginner' ? 'selected' : ''}>Beginner</option>
                        <option value="Intermediate" ${module?.difficultyLevel === 'Intermediate' ? 'selected' : ''}>Intermediate</option>
                        <option value="Advanced" ${module?.difficultyLevel === 'Advanced' ? 'selected' : ''}>Advanced</option>
                    </select>
                </div>
            </div>
            <div class="form-group">
                <label>Duration (Minutes)</label>
                <input type="number" id="moduleDuration" class="form-input" value="${module?.estimatedDurationMinutes || 45}">
            </div>
        `;
        
        document.getElementById('modalSave').onclick = () => this.saveModule(module?.id);
        document.getElementById('modal').classList.add('active');
    },

    async saveModule(id = null) {
        const moduleData = {
            title: document.getElementById('moduleTitle').value,
            description: document.getElementById('moduleDescription').value || null,
            category: document.getElementById('moduleCategory').value,
            difficultyLevel: document.getElementById('moduleDifficulty').value,
            estimatedDurationMinutes: parseInt(document.getElementById('moduleDuration').value) || 45
        };

        if (!moduleData.title) {
            utils.showToast('Title is required', 'error');
            return;
        }

        try {
            if (id) {
                await api.updateModule(id, moduleData);
                utils.showToast('Module updated successfully', 'success');
            } else {
                await api.createModule(moduleData);
                utils.showToast('Module created successfully', 'success');
            }
            this.closeModal();
            await this.loadModules();
        } catch (error) {
            console.error('Error saving module:', error);
        }
    },

    viewModule(id) {
        const module = state.modules.find(m => m.id === id);
        if (module) {
            utils.showToast(`Opening module: ${module.title}`, 'info');
            // TODO: Navigate to module detail page
        }
    },

    startModule(id) {
        utils.showToast('Starting module...', 'info');
        // TODO: Implement module start logic
    },

    // Reports
    async loadReports() {
        try {
            const [dashboard, learning, procurement, sales, inventory, hr] = await Promise.all([
                api.getDashboardStats(),
                api.getLearningStats(),
                api.getProcurementStats(),
                api.getSalesStats(),
                api.getInventoryStats(),
                api.getHrStats()
            ]);

            // Update dashboard stats
            if (dashboard) {
                document.getElementById('reportCompanies').textContent = dashboard.companies || 0;
                document.getElementById('reportEmployees').textContent = dashboard.employees || 0;
                document.getElementById('reportSuppliers').textContent = dashboard.suppliers || 0;
                document.getElementById('reportCustomers').textContent = dashboard.customers || 0;
            }

            // Update procurement stats
            const procurementStats = document.getElementById('procurementStats');
            if (procurementStats && procurement) {
                procurementStats.innerHTML = '';
                const rows = [
                    { label: 'Total Requisitions:', value: procurement.totalRequisitions || 0 },
                    { label: 'Pending Requisitions:', value: procurement.pendingRequisitions || 0 },
                    { label: 'Total Orders:', value: procurement.totalOrders || 0 },
                    { label: 'Order Value:', value: utils.formatCurrency(procurement.totalOrderValue) }
                ];
                rows.forEach(row => {
                    const div = document.createElement('div');
                    div.className = 'stat-row';
                    const span = document.createElement('span');
                    span.textContent = row.label;
                    const strong = document.createElement('strong');
                    strong.textContent = row.value;
                    div.appendChild(span);
                    div.appendChild(strong);
                    procurementStats.appendChild(div);
                });
            }

            // Update sales stats
            const salesStats = document.getElementById('salesStats');
            if (salesStats && sales) {
                salesStats.innerHTML = '';
                const rows = [
                    { label: 'Total Quotations:', value: sales.totalQuotations || 0 },
                    { label: 'Total Orders:', value: sales.totalOrders || 0 },
                    { label: 'Total Revenue:', value: utils.formatCurrency(sales.totalRevenue) },
                    { label: 'Outstanding:', value: utils.formatCurrency(sales.outstandingAmount) }
                ];
                rows.forEach(row => {
                    const div = document.createElement('div');
                    div.className = 'stat-row';
                    const span = document.createElement('span');
                    span.textContent = row.label;
                    const strong = document.createElement('strong');
                    strong.textContent = row.value;
                    div.appendChild(span);
                    div.appendChild(strong);
                    salesStats.appendChild(div);
                });
            }

            // Update inventory stats
            const inventoryStats = document.getElementById('inventoryStats');
            if (inventoryStats && inventory) {
                inventoryStats.innerHTML = '';
                const rows = [
                    { label: 'Total Warehouses:', value: inventory.totalWarehouses || 0 },
                    { label: 'Total Materials:', value: inventory.totalMaterials || 0 },
                    { label: 'Stock Items:', value: inventory.totalStockItems || 0 },
                    { label: 'Low Stock Items:', value: inventory.lowStockItems || 0 }
                ];
                rows.forEach(row => {
                    const div = document.createElement('div');
                    div.className = 'stat-row';
                    const span = document.createElement('span');
                    span.textContent = row.label;
                    const strong = document.createElement('strong');
                    strong.textContent = row.value;
                    div.appendChild(span);
                    div.appendChild(strong);
                    inventoryStats.appendChild(div);
                });
            }

            // Update learning stats
            const learningStats = document.getElementById('learningStats');
            if (learningStats && learning) {
                learningStats.innerHTML = '';
                const rows = [
                    { label: 'Total Modules:', value: learning.totalModules || 0 },
                    { label: 'Completed:', value: learning.completedModules || 0 },
                    { label: 'In Progress:', value: learning.inProgressModules || 0 },
                    { label: 'Average Score:', value: Math.round(learning.averageScore || 0) + '%' }
                ];
                rows.forEach(row => {
                    const div = document.createElement('div');
                    div.className = 'stat-row';
                    const span = document.createElement('span');
                    span.textContent = row.label;
                    const strong = document.createElement('strong');
                    strong.textContent = row.value;
                    div.appendChild(span);
                    div.appendChild(strong);
                    learningStats.appendChild(div);
                });
            }
        } catch (error) {
            console.error('Error loading reports:', error);
        }
    },

    // Modal
    closeModal() {
        const modal = document.getElementById('modal');
        if (modal) {
            modal.classList.remove('active');
        }
    }
};

// Login Page Functions
const auth = {
    init() {
        // Check if already logged in
        const token = localStorage.getItem('token');
        if (token && window.location.pathname.includes('login.html')) {
            window.location.href = 'index.html';
            return;
        }

        this.setupEventListeners();
    },

    setupEventListeners() {
        const loginForm = document.getElementById('loginForm');
        const registerForm = document.getElementById('registerForm');
        const toggleAuth = document.getElementById('toggleAuth');

        if (loginForm) {
            loginForm.addEventListener('submit', (e) => {
                e.preventDefault();
                this.handleLogin();
            });
        }

        if (registerForm) {
            registerForm.addEventListener('submit', (e) => {
                e.preventDefault();
                this.handleRegister();
            });
        }

        if (toggleAuth) {
            toggleAuth.addEventListener('click', (e) => {
                e.preventDefault();
                this.toggleAuthMode();
            });
        }
    },

    async handleLogin() {
        const email = document.getElementById('loginEmail').value;
        const password = document.getElementById('loginPassword').value;

        if (!email || !password) {
            utils.showToast('Please enter email and password', 'error');
            return;
        }

        try {
            const response = await api.login(email, password);
            if (response && response.token) {
                localStorage.setItem('token', response.token);
                localStorage.setItem('refreshToken', response.refreshToken);
                localStorage.setItem('user', JSON.stringify(response.user));
                utils.showToast('Login successful!', 'success');
                window.location.href = 'index.html';
            }
        } catch (error) {
            utils.showToast('Invalid email or password', 'error');
        }
    },

    async handleRegister() {
        const name = document.getElementById('regName').value;
        const email = document.getElementById('regEmail').value;
        const password = document.getElementById('regPassword').value;
        const confirmPassword = document.getElementById('regConfirmPassword').value;

        if (!name || !email || !password) {
            utils.showToast('Please fill in all fields', 'error');
            return;
        }

        if (password !== confirmPassword) {
            utils.showToast('Passwords do not match', 'error');
            return;
        }

        const nameParts = name.trim().split(' ');
        const firstName = nameParts[0];
        const lastName = nameParts.slice(1).join(' ') || '';

        try {
            const response = await api.register(email, password, firstName, lastName);
            if (response) {
                utils.showToast('Registration successful! Please login.', 'success');
                this.toggleAuthMode();
            }
        } catch (error) {
            utils.showToast(error.message || 'Registration failed', 'error');
        }
    },

    toggleAuthMode() {
        const loginForm = document.getElementById('loginForm');
        const registerForm = document.getElementById('registerForm');
        const authToggleText = document.getElementById('authToggleText');
        const toggleAuth = document.getElementById('toggleAuth');

        if (loginForm.style.display === 'none') {
            loginForm.style.display = 'block';
            registerForm.style.display = 'none';
            document.getElementById('authToggleMessage').textContent = "Don't have an account? ";
            toggleAuth.textContent = 'Sign up';
        } else {
            loginForm.style.display = 'none';
            registerForm.style.display = 'block';
            document.getElementById('authToggleMessage').textContent = 'Already have an account? ';
            toggleAuth.textContent = 'Sign in';
        }
    }
};

// Initialize based on current page
document.addEventListener('DOMContentLoaded', () => {
    if (window.location.pathname.includes('login.html')) {
        auth.init();
    } else {
        app.init();
    }
});

// Export for global access
window.app = app;
window.auth = auth;
window.utils = utils;
window.api = api;
