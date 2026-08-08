import { api, showToast } from '../services/ApiService.js';

export class Dashboard {
    constructor(containerId) {
        this.container = document.getElementById(containerId);
        this.stats = {
            totalModules: 0,
            completedModules: 0,
            averageScore: 0,
            timeSpent: 0
        };
    }

    async render() {
        await this.loadStats();
        
        this.container.innerHTML = `
            <div class="page-header">
                <h1>Dashboard</h1>
                <p>Welcome to BizFlow Learn - Your Enterprise Learning Platform</p>
            </div>
            
            <div class="stats-grid">
                <div class="stat-card">
                    <div class="stat-icon">
                        <i class="fas fa-book-open"></i>
                    </div>
                    <div class="stat-info">
                        <h3>${this.stats.totalModules}</h3>
                        <p>Learning Modules</p>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon">
                        <i class="fas fa-check-circle"></i>
                    </div>
                    <div class="stat-info">
                        <h3>${this.stats.completedModules}</h3>
                        <p>Completed</p>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon">
                        <i class="fas fa-trophy"></i>
                    </div>
                    <div class="stat-info">
                        <h3>${this.stats.averageScore}%</h3>
                        <p>Average Score</p>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon">
                        <i class="fas fa-clock"></i>
                    </div>
                    <div class="stat-info">
                        <h3>${this.stats.timeSpent}h</h3>
                        <p>Time Spent</p>
                    </div>
                </div>
            </div>

            <div class="dashboard-grid">
                <div class="card">
                    <div class="card-header">
                        <h3>Continue Learning</h3>
                    </div>
                    <div class="card-body" id="continueLearning">
                        <p class="empty-state">No modules in progress</p>
                    </div>
                </div>
                
                <div class="card">
                    <div class="card-header">
                        <h3>Recent Activity</h3>
                    </div>
                    <div class="card-body" id="recentActivity">
                        <p class="empty-state">No recent activity</p>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <h3>Quick Actions</h3>
                </div>
                <div class="card-body">
                    <div class="quick-actions">
                        <button class="btn btn-primary" data-action="modules">
                            <i class="fas fa-book"></i> Browse Modules
                        </button>
                        <button class="btn btn-secondary" data-action="companies">
                            <i class="fas fa-building"></i> Manage Companies
                        </button>
                        <button class="btn btn-secondary" data-action="employees">
                            <i class="fas fa-users"></i> Manage Employees
                        </button>
                        <button class="btn btn-secondary" data-action="reports">
                            <i class="fas fa-chart-bar"></i> View Reports
                        </button>
                    </div>
                </div>
            </div>
        `;

        this.attachEventListeners();
    }

    async loadStats() {
        try {
            const modules = await api.getLearningModules();
            const progress = await api.getProgress();
            
            this.stats.totalModules = modules?.length || 0;
            this.stats.completedModules = progress?.filter(p => p.status === 'Completed')?.length || 0;
            
            const totalScore = progress?.reduce((sum, p) => sum + (p.score || 0), 0) || 0;
            this.stats.averageScore = progress?.length > 0 ? Math.round(totalScore / progress.length) : 0;
            
            // Calculate time spent (mock data for now)
            this.stats.timeSpent = Math.round((progress?.length || 0) * 2.5);
        } catch (error) {
            console.error('Failed to load stats:', error);
        }
    }

    attachEventListeners() {
        const quickActions = this.container.querySelectorAll('[data-action]');
        quickActions.forEach(btn => {
            btn.addEventListener('click', (e) => {
                const action = e.currentTarget.dataset.action;
                this.handleQuickAction(action);
            });
        });
    }

    handleQuickAction(action) {
        // Dispatch event to navigate
        window.dispatchEvent(new CustomEvent('navigate', { detail: action }));
    }
}
