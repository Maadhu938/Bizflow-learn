// API Service for BizFlow Learn
const API_BASE_URL = 'http://localhost:5000/api';

class ApiService {
    constructor() {
        this.baseUrl = API_BASE_URL;
        this.token = localStorage.getItem('token');
    }

    setToken(token) {
        this.token = token;
        localStorage.setItem('token', token);
    }

    getHeaders() {
        const headers = {
            'Content-Type': 'application/json'
        };
        if (this.token) {
            headers['Authorization'] = `Bearer ${this.token}`;
        }
        return headers;
    }

    async request(method, endpoint, data = null) {
        const options = {
            method,
            headers: this.getHeaders()
        };

        if (data) {
            options.body = JSON.stringify(data);
        }

        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, options);
            
            if (response.status === 401) {
                localStorage.removeItem('token');
                window.location.href = '/login';
                return null;
            }

            if (!response.ok) {
                const error = await response.json();
                throw new Error(error.message || `HTTP ${response.status}`);
            }

            if (response.status === 204) {
                return null;
            }

            return await response.json();
        } catch (error) {
            console.error('API Error:', error);
            throw error;
        }
    }

    // Auth
    async login(email, password) {
        const result = await this.request('POST', '/auth/login', { email, password });
        if (result?.token) {
            this.setToken(result.token);
        }
        return result;
    }

    async register(data) {
        return await this.request('POST', '/auth/register', data);
    }

    async logout() {
        await this.request('POST', '/auth/logout');
        localStorage.removeItem('token');
        this.token = null;
    }

    // Companies
    async getCompanies() {
        return await this.request('GET', '/companies');
    }

    async getCompany(id) {
        return await this.request('GET', `/companies/${id}`);
    }

    async createCompany(data) {
        return await this.request('POST', '/companies', data);
    }

    async updateCompany(id, data) {
        return await this.request('PUT', `/companies/${id}`, data);
    }

    async deleteCompany(id) {
        return await this.request('DELETE', `/companies/${id}`);
    }

    // Employees
    async getEmployees() {
        return await this.request('GET', '/employees');
    }

    async getEmployee(id) {
        return await this.request('GET', `/employees/${id}`);
    }

    async createEmployee(data) {
        return await this.request('POST', '/employees', data);
    }

    async updateEmployee(id, data) {
        return await this.request('PUT', `/employees/${id}`, data);
    }

    async deleteEmployee(id) {
        return await this.request('DELETE', `/employees/${id}`);
    }

    // Suppliers
    async getSuppliers() {
        return await this.request('GET', '/suppliers');
    }

    async createSupplier(data) {
        return await this.request('POST', '/suppliers', data);
    }

    async updateSupplier(id, data) {
        return await this.request('PUT', `/suppliers/${id}`, data);
    }

    async deleteSupplier(id) {
        return await this.request('DELETE', `/suppliers/${id}`);
    }

    // Customers
    async getCustomers() {
        return await this.request('GET', '/customers');
    }

    async createCustomer(data) {
        return await this.request('POST', '/customers', data);
    }

    async updateCustomer(id, data) {
        return await this.request('PUT', `/customers/${id}`, data);
    }

    async deleteCustomer(id) {
        return await this.request('DELETE', `/customers/${id}`);
    }

    // Learning Modules
    async getLearningModules() {
        return await this.request('GET', '/learning/modules');
    }

    async getLearningModule(id) {
        return await this.request('GET', `/learning/modules/${id}`);
    }

    async createLearningModule(data) {
        return await this.request('POST', '/learning/modules', data);
    }

    async updateLearningModule(id, data) {
        return await this.request('PUT', `/learning/modules/${id}`, data);
    }

    async deleteLearningModule(id) {
        return await this.request('DELETE', `/learning/modules/${id}`);
    }

    // Progress
    async getProgress() {
        return await this.request('GET', '/learning/progress');
    }

    async updateProgress(moduleId, progress) {
        return await this.request('POST', '/learning/progress', { moduleId, progress });
    }

    // Quizzes
    async getQuizzes() {
        return await this.request('GET', '/learning/quizzes');
    }

    async submitQuiz(quizId, answers) {
        return await this.request('POST', `/learning/quizzes/${quizId}/submit`, { answers });
    }
}

// Toast notifications
export function showToast(message, type = 'info') {
    const container = document.getElementById('toastContainer') || createToastContainer();
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <i class="fas fa-${type === 'success' ? 'check-circle' : type === 'error' ? 'exclamation-circle' : 'info-circle'}"></i>
        <span>${message}</span>
    `;
    container.appendChild(toast);
    
    setTimeout(() => {
        toast.style.opacity = '0';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toastContainer';
    container.className = 'toast-container';
    document.body.appendChild(container);
    return container;
}

export const api = new ApiService();
export default api;
