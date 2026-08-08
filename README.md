# BizFlow Learn

**Tagline:** "Learn Enterprise Business Processes Through Interactive Business Simulations."

## Overview

BizFlow Learn is a production-quality Enterprise Business Process Learning Platform that teaches users how ERP systems work through hands-on business process execution.

## Architecture

This project follows Clean Architecture principles with the following structure:

```
BizFlowLearn/
├── backend/
│   ├── BizFlow.Api/           # Web API layer
│   ├── BizFlow.Application/   # Business logic
│   ├── BizFlow.Domain/        # Domain entities
│   └── BizFlow.Infrastructure/# Data access & external services
├── frontend/
│   ├── assets/                # Images, fonts
│   ├── css/                   # Stylesheets
│   ├── js/                    # JavaScript modules
│   ├── pages/                 # Page templates
│   ├── components/            # Reusable components
│   └── layouts/               # Layout templates
├── database/                  # SQL scripts & migrations
└── docs/                      # Documentation
```

## Tech Stack

### Frontend
- HTML5, CSS3, JavaScript (ES6)
- Bootstrap 5
- Chart.js
- Font Awesome

### Backend
- ASP.NET Core 9 Web API
- C#
- Entity Framework Core
- JWT Authentication
- Fluent Validation
- AutoMapper
- Serilog

### Database
- PostgreSQL

## Modules

1. **Authentication** - Login, Register, JWT, Roles, Permissions
2. **Organization** - Company, Departments, Employees, Branches
3. **Procurement** - Supplier, Material, Purchase Requisition, Purchase Order
4. **Inventory** - Categories, Products, Stock, Stock Movement
5. **Sales** - Customers, Quotations, Sales Orders, Delivery
6. **Finance** - Invoice, Payment, Accounts Payable/Receivable
7. **HR** - Employees, Attendance, Leave, Payroll
8. **Manufacturing** - Bill of Materials, Production Orders
9. **Reports** - Dashboard, KPIs, Analytics
10. **Learning Hub** - Interactive tutorials, quizzes, progress tracking

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL 15+
- Node.js 18+

### Setup
1. Clone the repository
2. Configure database connection in `appsettings.json`
3. Run database migrations
4. Start the API
5. Open frontend in browser

## License

MIT License