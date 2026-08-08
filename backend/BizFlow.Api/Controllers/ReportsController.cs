using BizFlow.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var companies = await _unitOfWork.Repository<Domain.Entities.Company>().CountAsync();
            var employees = await _unitOfWork.Repository<Domain.Entities.Employee>().CountAsync();
            var suppliers = await _unitOfWork.Repository<Domain.Entities.Supplier>().CountAsync();
            var customers = await _unitOfWork.Repository<Domain.Entities.Customer>().CountAsync();
            var modules = await _unitOfWork.Repository<Domain.Entities.LearningModule>().CountAsync();
            var users = await _unitOfWork.Repository<Domain.Entities.User>().CountAsync();

            return Ok(new
            {
                companies,
                employees,
                suppliers,
                customers,
                modules,
                users
            });
        }

        [HttpGet("learning")]
        public async Task<IActionResult> GetLearningStats()
        {
            var modules = await _unitOfWork.Repository<Domain.Entities.LearningModule>().GetAllAsync();
            var progress = await _unitOfWork.Repository<Domain.Entities.LearningProgress>().GetAllAsync();
            var attempts = await _unitOfWork.Repository<Domain.Entities.QuizAttempt>().GetAllAsync();

            var totalModules = modules.Count();
            var totalEnrollments = progress.Count();
            var completedModules = progress.Count(p => p.Status == "Completed");
            var inProgressModules = progress.Count(p => p.Status == "InProgress");
            var averageProgress = progress.Any() ? progress.Average(p => p.ProgressPercent) : 0;
            var totalAttempts = attempts.Count();
            var averageScore = attempts.Any() 
                ? attempts.Average(a => a.Score) 
                : 0;

            return Ok(new
            {
                totalModules,
                totalEnrollments,
                completedModules,
                inProgressModules,
                averageProgress = Math.Round(averageProgress, 2),
                totalAttempts,
                averageScore = Math.Round(averageScore, 2)
            });
        }

        [HttpGet("procurement")]
        public async Task<IActionResult> GetProcurementStats()
        {
            var requisitions = await _unitOfWork.Repository<Domain.Entities.PurchaseRequisition>().GetAllAsync();
            var orders = await _unitOfWork.Repository<Domain.Entities.PurchaseOrder>().GetAllAsync();
            var suppliers = await _unitOfWork.Repository<Domain.Entities.Supplier>().GetAllAsync();

            var totalRequisitions = requisitions.Count();
            var pendingRequisitions = requisitions.Count(r => r.Status == "Pending");
            var approvedRequisitions = requisitions.Count(r => r.Status == "Approved");
            
            var totalOrders = orders.Count();
            var pendingOrders = orders.Count(o => o.Status == "Pending");
            var completedOrders = orders.Count(o => o.Status == "Completed");
            
            var totalOrderValue = orders.Sum(o => o.TotalAmount);
            var activeSuppliers = suppliers.Count(s => s.Status == "Active");

            return Ok(new
            {
                totalRequisitions,
                pendingRequisitions,
                approvedRequisitions,
                totalOrders,
                pendingOrders,
                completedOrders,
                totalOrderValue = Math.Round(totalOrderValue, 2),
                activeSuppliers
            });
        }

        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesStats()
        {
            var quotations = await _unitOfWork.Repository<Domain.Entities.Quotation>().GetAllAsync();
            var orders = await _unitOfWork.Repository<Domain.Entities.SalesOrder>().GetAllAsync();
            var invoices = await _unitOfWork.Repository<Domain.Entities.Invoice>().GetAllAsync();
            var customers = await _unitOfWork.Repository<Domain.Entities.Customer>().GetAllAsync();

            var totalQuotations = quotations.Count();
            var totalOrders = orders.Count();
            var totalInvoices = invoices.Count();
            var totalRevenue = invoices.Sum(i => i.TotalAmount);
            var paidAmount = invoices.Sum(i => i.PaidAmount);
            var outstandingAmount = totalRevenue - paidAmount;
            var activeCustomers = customers.Count(c => c.Status == "Active");

            return Ok(new
            {
                totalQuotations,
                totalOrders,
                totalInvoices,
                totalRevenue = Math.Round(totalRevenue, 2),
                paidAmount = Math.Round(paidAmount, 2),
                outstandingAmount = Math.Round(outstandingAmount, 2),
                activeCustomers
            });
        }

        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventoryStats()
        {
            var warehouses = await _unitOfWork.Repository<Domain.Entities.Warehouse>().GetAllAsync();
            var stock = await _unitOfWork.Repository<Domain.Entities.Stock>().GetAllAsync();
            var materials = await _unitOfWork.Repository<Domain.Entities.Material>().GetAllAsync();
            var movements = await _unitOfWork.Repository<Domain.Entities.StockMovement>().GetAllAsync();

            var totalWarehouses = warehouses.Count();
            var totalMaterials = materials.Count();
            var totalStockItems = stock.Count();
            var totalStockQuantity = stock.Sum(s => s.Quantity);
            var lowStockItems = stock.Count(s => s.Quantity <= (s.ReorderPoint ?? 0));
            var totalMovements = movements.Count();

            return Ok(new
            {
                totalWarehouses,
                totalMaterials,
                totalStockItems,
                totalStockQuantity,
                lowStockItems,
                totalMovements
            });
        }

        [HttpGet("hr")]
        public async Task<IActionResult> GetHrStats()
        {
            var departments = await _unitOfWork.Repository<Domain.Entities.Department>().GetAllAsync();
            var employees = await _unitOfWork.Repository<Domain.Entities.Employee>().GetAllAsync();
            var attendance = await _unitOfWork.Repository<Domain.Entities.Attendance>().GetAllAsync();
            var leaveRequests = await _unitOfWork.Repository<Domain.Entities.LeaveRequest>().GetAllAsync();

            var totalDepartments = departments.Count();
            var totalEmployees = employees.Count();
            var activeEmployees = employees.Count(e => e.Status == "Active");
            var presentToday = attendance.Count(a => a.Date.Date == DateTime.UtcNow.Date && a.Status == "Present");
            var onLeave = leaveRequests.Count(l => l.Status == "Approved" && l.StartDate <= DateTime.UtcNow && l.EndDate >= DateTime.UtcNow);
            var pendingLeaveRequests = leaveRequests.Count(l => l.Status == "Pending");

            return Ok(new
            {
                totalDepartments,
                totalEmployees,
                activeEmployees,
                presentToday,
                onLeave,
                pendingLeaveRequests
            });
        }
    }
}
