export class Navigation {
    constructor(containerId, onNavigate) {
        this.container = document.getElementById(containerId);
        this.onNavigate = onNavigate;
        this.currentPage = 'dashboard';
        this.init();
    }

    init() {
        this.render();
        this.attachEventListeners();
    }

    render() {
        this.container.innerHTML = `
            <nav class="navbar">
                <div class="nav-brand">
                    <i class="fas fa-graduation-cap"></i>
                    <span>BizFlow Learn</span>
                </div>
                <div class="nav-links" id="navLinks">
                    <a href="#dashboard" class="nav-link active" data-page="dashboard">
                        <i class="fas fa-home"></i> Dashboard
                    </a>
                    <a href="#modules" class="nav-link" data-page="modules">
                        <i class="fas fa-book"></i> Learning Modules
                    </a>
                    <a href="#quizzes" class="nav-link" data-page="quizzes">
                        <i class="fas fa-question-circle"></i> Quizzes
                    </a>
                    <a href="#progress" class="nav-link" data-page="progress">
                        <i class="fas fa-chart-line"></i> Progress
                    </a>
                    <div class="nav-divider"></div>
                    <a href="#companies" class="nav-link" data-page="companies">
                        <i class="fas fa-building"></i> Companies
                    </a>
                    <a href="#employees" class="nav-link" data-page="employees">
                        <i class="fas fa-users"></i> Employees
                    </a>
                    <a href="#suppliers" class="nav-link" data-page="suppliers">
                        <i class="fas fa-truck"></i> Suppliers
                    </a>
                    <a href="#customers" class="nav-link" data-page="customers">
                        <i class="fas fa-handshake"></i> Customers
                    </a>
                    <a href="#inventory" class="nav-link" data-page="inventory">
                        <i class="fas fa-boxes"></i> Inventory
                    </a>
                    <a href="#procurement" class="nav-link" data-page="procurement">
                        <i class="fas fa-shopping-cart"></i> Procurement
                    </a>
                    <a href="#sales" class="nav-link" data-page="sales">
                        <i class="fas fa-dollar-sign"></i> Sales
                    </a>
                    <a href="#finance" class="nav-link" data-page="finance">
                        <i class="fas fa-chart-pie"></i> Finance
                    </a>
                    <a href="#manufacturing" class="nav-link" data-page="manufacturing">
                        <i class="fas fa-industry"></i> Manufacturing
                    </a>
                    <a href="#reports" class="nav-link" data-page="reports">
                        <i class="fas fa-file-alt"></i> Reports
                    </a>
                </div>
                <div class="nav-user">
                    <span id="userName">Guest</span>
                    <button id="logoutBtn" class="btn btn-secondary">
                        <i class="fas fa-sign-out-alt"></i>
                    </button>
                </div>
            </nav>
        `;
    }

    attachEventListeners() {
        const navLinks = this.container.querySelectorAll('.nav-link');
        navLinks.forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();
                const page = link.dataset.page;
                this.navigateTo(page);
            });
        });

        const logoutBtn = this.container.querySelector('#logoutBtn');
        if (logoutBtn) {
            logoutBtn.addEventListener('click', () => {
                this.handleLogout();
            });
        }
    }

    navigateTo(page) {
        this.currentPage = page;
        
        // Update active state
        this.container.querySelectorAll('.nav-link').forEach(link => {
            link.classList.toggle('active', link.dataset.page === page);
        });

        // Call navigation callback
        if (this.onNavigate) {
            this.onNavigate(page);
        }
    }

    handleLogout() {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        window.location.reload();
    }

    setUserName(name) {
        const userNameEl = this.container.querySelector('#userName');
        if (userNameEl) {
            userNameEl.textContent = name;
        }
    }
}
