using Microsoft.EntityFrameworkCore;
using BizFlow.Domain.Entities;

namespace BizFlow.Infrastructure.Data
{
    /// <summary>
    /// Application DbContext - main database context for the application.
    /// Configures all entities and their relationships.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Authentication & Security
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        // Organization
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Designation> Designations => Set<Designation>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();

        // Procurement
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Material> Materials => Set<Material>();
        public DbSet<PurchaseRequisition> PurchaseRequisitions => Set<PurchaseRequisition>();
        public DbSet<PurchaseRequisitionItem> PurchaseRequisitionItems => Set<PurchaseRequisitionItem>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
        public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
        public DbSet<GoodsReceiptItem> GoodsReceiptItems => Set<GoodsReceiptItem>();
        public DbSet<Approval> Approvals => Set<Approval>();

        // Inventory
        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        public DbSet<WarehouseTransfer> WarehouseTransfers => Set<WarehouseTransfer>();
        public DbSet<WarehouseTransferItem> WarehouseTransferItems => Set<WarehouseTransferItem>();

        // Sales
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Quotation> Quotations => Set<Quotation>();
        public DbSet<QuotationItem> QuotationItems => Set<QuotationItem>();
        public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
        public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();
        public DbSet<Delivery> Deliveries => Set<Delivery>();
        public DbSet<DeliveryItem> DeliveryItems => Set<DeliveryItem>();

        // Finance
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

        // HR
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<Payroll> Payrolls => Set<Payroll>();
        public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();

        // Manufacturing
        public DbSet<BillOfMaterials> BillOfMaterials => Set<BillOfMaterials>();
        public DbSet<BillOfMaterialItem> BillOfMaterialItems => Set<BillOfMaterialItem>();
        public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
        public DbSet<ProductionOrderItem> ProductionOrderItems => Set<ProductionOrderItem>();
        public DbSet<WorkCenter> WorkCenters => Set<WorkCenter>();
        public DbSet<QualityCheck> QualityChecks => Set<QualityCheck>();

        // Learning Hub
        public DbSet<LearningModule> LearningModules => Set<LearningModule>();
        public DbSet<LearningContent> LearningContents => Set<LearningContent>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<QuizResponse> QuizResponses => Set<QuizResponse>();
        public DbSet<LearningProgress> LearningProgress => Set<LearningProgress>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply global query filter for soft delete
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(ModelBuilder)
                        .GetMethods()
                        .FirstOrDefault(m => m.Name == "Entity" && m.IsGenericMethod && m.GetParameters().Length == 0)?
                        .MakeGenericMethod(entityType.ClrType);

                    if (method != null)
                    {
                        var entityBuilder = method.Invoke(modelBuilder, null);
                        var hasQueryFilterMethod = entityBuilder?.GetType().GetMethods()
                            .FirstOrDefault(m => m.Name == "HasQueryFilter" && m.GetParameters().Length == 1);

                        if (hasQueryFilterMethod != null)
                        {
                            var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                            var property = System.Linq.Expressions.Expression.Property(parameter, "IsDeleted");
                            var constant = System.Linq.Expressions.Expression.Constant(false);
                            var equals = System.Linq.Expressions.Expression.Equal(property, constant);
                            var lambda = System.Linq.Expressions.Expression.Lambda(equals, parameter);

                            hasQueryFilterMethod.Invoke(entityBuilder, new object[] { lambda });
                        }
                    }
                }
            }

            // Configure many-to-many relationships
            ConfigureUserRoles(modelBuilder);
            ConfigureRolePermissions(modelBuilder);

            // Configure entity relationships and indexes
            ConfigureCompanyEntities(modelBuilder);
            ConfigureEmployeeEntities(modelBuilder);
            ConfigureProcurementEntities(modelBuilder);
            ConfigureInventoryEntities(modelBuilder);
            ConfigureSalesEntities(modelBuilder);
            ConfigureFinanceEntities(modelBuilder);
            ConfigureHREntities(modelBuilder);
            ConfigureManufacturingEntities(modelBuilder);
            ConfigureLearningHubEntities(modelBuilder);
        }

        private void ConfigureUserRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });
                entity.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
                entity.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);
            });
        }

        private void ConfigureRolePermissions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(rp => new { rp.RoleId, rp.PermissionId });
                entity.HasOne(rp => rp.Role).WithMany(r => r.RolePermissions).HasForeignKey(rp => rp.RoleId);
                entity.HasOne(rp => rp.Permission).WithMany(p => p.RolePermissions).HasForeignKey(rp => rp.PermissionId);
            });
        }

        private void ConfigureCompanyEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
                entity.HasIndex(e => e.TaxId).IsUnique(false);
                entity.Property(e => e.Currency).HasDefaultValue("USD");
                entity.Property(e => e.TimeZone).HasDefaultValue("UTC");
            });

            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany(c => c.Branches).HasForeignKey(e => e.CompanyId);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany(c => c.Departments).HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.ParentDepartment).WithMany(d => d.SubDepartments).HasForeignKey(e => e.ParentDepartmentId);
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
            });

            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany(c => c.Warehouses).HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Branch).WithMany(b => b.Warehouses).HasForeignKey(e => e.BranchId);
            });
        }

        private void ConfigureEmployeeEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.EmployeeCode }).IsUnique();
                entity.HasOne(e => e.Company).WithMany(c => c.Employees).HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Branch).WithMany(b => b.Employees).HasForeignKey(e => e.BranchId);
                entity.HasOne(e => e.Department).WithMany(d => d.Employees).HasForeignKey(e => e.DepartmentId);
                entity.HasOne(e => e.Designation).WithMany(d => d.Employees).HasForeignKey(e => e.DesignationId);
                entity.HasOne(e => e.Manager).WithMany(e => e.Subordinates).HasForeignKey(e => e.ManagerId);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasOne(e => e.Employee).WithOne(e => e.User).HasForeignKey<User>(e => e.EmployeeId);
            });
        }

        private void ConfigureProcurementEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Approval>(entity =>
            {
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Approver).WithMany(e => e.Approvals).HasForeignKey(e => e.ApproverId);
                entity.HasOne(e => e.RequestedBy).WithMany().HasForeignKey(e => e.RequestedById);
                entity.HasOne(e => e.PurchaseRequisition).WithMany(pr => pr.Approvals).HasForeignKey(e => e.PurchaseRequisitionId);
                entity.HasOne(e => e.PurchaseOrder).WithMany(po => po.Approvals).HasForeignKey(e => e.PurchaseOrderId);
                entity.HasOne(e => e.LeaveRequest).WithMany(lr => lr.Approvals).HasForeignKey(e => e.LeaveRequestId);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
            });

            modelBuilder.Entity<Material>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Category).WithMany(c => c.Materials).HasForeignKey(e => e.CategoryId);
                entity.HasOne(e => e.PreferredSupplier).WithMany(s => s.Materials).HasForeignKey(e => e.PreferredSupplierId);
            });

            modelBuilder.Entity<PurchaseRequisition>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.RequisitionNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Requestor).WithMany(e => e.PurchaseRequisitions).HasForeignKey(e => e.RequestorId);
                entity.HasOne(e => e.Department).WithMany().HasForeignKey(e => e.DepartmentId);
                entity.HasOne(e => e.PurchaseOrder).WithOne(po => po.PurchaseRequisition).HasForeignKey<PurchaseOrder>(e => e.PurchaseRequisitionId);
            });

            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.OrderNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Supplier).WithMany(s => s.PurchaseOrders).HasForeignKey(e => e.SupplierId);
            });

            modelBuilder.Entity<GoodsReceipt>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.ReceiptNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.PurchaseOrder).WithMany(po => po.GoodsReceipts).HasForeignKey(e => e.PurchaseOrderId);
            });
        }

        private void ConfigureInventoryEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.ParentCategory).WithMany(c => c.SubCategories).HasForeignKey(e => e.ParentCategoryId);
            });

            modelBuilder.Entity<Stock>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.MaterialId, e.WarehouseId }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Material).WithMany(m => m.Stocks).HasForeignKey(e => e.MaterialId);
                entity.HasOne(e => e.Warehouse).WithMany(w => w.Stocks).HasForeignKey(e => e.WarehouseId);
            });

            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.HasIndex(e => e.MovementNumber).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Material).WithMany(m => m.StockMovements).HasForeignKey(e => e.MaterialId);
                entity.HasOne(e => e.Warehouse).WithMany(w => w.StockMovements).HasForeignKey(e => e.WarehouseId);
                entity.HasOne(e => e.SourceWarehouse).WithMany().HasForeignKey(e => e.SourceWarehouseId);
                entity.HasOne(e => e.DestinationWarehouse).WithMany().HasForeignKey(e => e.DestinationWarehouseId);
            });

            modelBuilder.Entity<WarehouseTransfer>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.TransferNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.SourceWarehouse).WithMany(w => w.SourceTransfers).HasForeignKey(e => e.SourceWarehouseId);
                entity.HasOne(e => e.DestinationWarehouse).WithMany(w => w.DestinationTransfers).HasForeignKey(e => e.DestinationWarehouseId);
            });
        }

        private void ConfigureSalesEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
            });

            modelBuilder.Entity<Quotation>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.QuotationNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Customer).WithMany(c => c.Quotations).HasForeignKey(e => e.CustomerId);
                entity.HasOne(e => e.ConvertedToSalesOrder).WithOne(so => so.Quotation).HasForeignKey<SalesOrder>(e => e.QuotationId);
            });

            modelBuilder.Entity<SalesOrder>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.OrderNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Customer).WithMany(c => c.SalesOrders).HasForeignKey(e => e.CustomerId);
            });

            modelBuilder.Entity<Delivery>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.DeliveryNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.SalesOrder).WithMany(so => so.Deliveries).HasForeignKey(e => e.SalesOrderId);
            });
        }

        private void ConfigureFinanceEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.InvoiceNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Customer).WithMany(c => c.Invoices).HasForeignKey(e => e.CustomerId);
                entity.HasOne(e => e.Supplier).WithMany(s => s.Invoices).HasForeignKey(e => e.SupplierId);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.PaymentNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Invoice).WithMany(i => i.Payments).HasForeignKey(e => e.InvoiceId);
            });

            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.EntryNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Invoice).WithMany(i => i.JournalEntries).HasForeignKey(e => e.InvoiceId);
                entity.HasOne(e => e.Payment).WithMany().HasForeignKey(e => e.PaymentId);
            });
        }

        private void ConfigureHREntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Date }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Employee).WithMany(e => e.Attendances).HasForeignKey(e => e.EmployeeId);
            });

            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.RequestNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Employee).WithMany(e => e.LeaveRequests).HasForeignKey(e => e.EmployeeId);
            });

            modelBuilder.Entity<Payroll>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Year, e.Month }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Employee).WithMany(e => e.Payrolls).HasForeignKey(e => e.EmployeeId);
            });

            modelBuilder.Entity<PerformanceReview>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.ReviewNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Employee).WithMany(e => e.PerformanceReviews).HasForeignKey(e => e.EmployeeId);
                entity.HasOne(e => e.Reviewer).WithMany().HasForeignKey(e => e.ReviewerId);
                entity.HasOne(e => e.HrReviewer).WithMany().HasForeignKey(e => e.HrReviewerId);
            });
        }

        private void ConfigureManufacturingEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BillOfMaterials>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.BOMNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            });

            modelBuilder.Entity<ProductionOrder>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.OrderNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
                entity.HasOne(e => e.BillOfMaterials).WithMany(bom => bom.ProductionOrders).HasForeignKey(e => e.BillOfMaterialsId);
            });

            modelBuilder.Entity<WorkCenter>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Warehouse).WithMany(w => w.WorkCenters).HasForeignKey(e => e.WarehouseId);
            });

            modelBuilder.Entity<QualityCheck>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.CheckNumber }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.ProductionOrder).WithMany(po => po.QualityChecks).HasForeignKey(e => e.ProductionOrderId);
                entity.HasOne(e => e.GoodsReceipt).WithMany(gr => gr.QualityChecks).HasForeignKey(e => e.GoodsReceiptId);
            });
        }

        private void ConfigureLearningHubEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LearningModule>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.ParentModule).WithMany(m => m.SubModules).HasForeignKey(e => e.ParentModuleId);
            });

            modelBuilder.Entity<LearningContent>(entity =>
            {
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.LearningModule).WithMany(m => m.Contents).HasForeignKey(e => e.LearningModuleId);
            });

            modelBuilder.Entity<Quiz>(entity =>
            {
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.LearningModule).WithMany(m => m.Quizzes).HasForeignKey(e => e.LearningModuleId);
            });

            modelBuilder.Entity<QuizQuestion>(entity =>
            {
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Quiz).WithMany(q => q.Questions).HasForeignKey(e => e.QuizId);
            });

            modelBuilder.Entity<QuizAttempt>(entity =>
            {
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.Quiz).WithMany(q => q.Attempts).HasForeignKey(e => e.QuizId);
                entity.HasOne(e => e.User).WithMany(u => u.QuizAttempts).HasForeignKey(e => e.UserId);
            });

            modelBuilder.Entity<LearningProgress>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.CompanyId, e.UserId, e.LearningModuleId }).IsUnique();
                entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
                entity.HasOne(e => e.LearningModule).WithMany(m => m.LearningProgress).HasForeignKey(e => e.LearningModuleId);
                entity.HasOne(e => e.User).WithMany(u => u.LearningProgress).HasForeignKey(e => e.UserId);
            });
        }
    }
}