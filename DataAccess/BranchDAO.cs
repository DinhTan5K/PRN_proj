using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class BranchDAO
    {
        public List<Branch> GetAllBranches()
        {
            using var db = new HrmanagementDbContext();
            return db.Branches
                     .AsNoTracking()
                     .OrderBy(b => b.BranchName)
                     .ToList();
        }

        public int CreateBranch(Branch branch)
        {
            if (branch == null) throw new ArgumentNullException(nameof(branch));
            using var db = new HrmanagementDbContext();
            db.Branches.Add(branch);
            db.SaveChanges();
            return branch.BranchId;
        }

        /// <summary>
        /// Kiểm tra branch còn employee không (trả về số lượng employee).
        /// </summary>
        public int CountEmployeesInBranch(int branchId)
        {
            using var db = new HrmanagementDbContext();
            return db.Employees.Count(e => e.BranchId == branchId);
        }

        /// <summary>
        /// Xóa branch (chỉ gọi khi đảm bảo branch không còn employee).
        /// </summary>
        public void DeleteBranch(int branchId)
        {
            using var db = new HrmanagementDbContext();
            using var tx = db.Database.BeginTransaction();
            try
            {
                var branch = db.Branches.FirstOrDefault(b => b.BranchId == branchId);
                if (branch == null)
                    throw new InvalidOperationException("Chi nhánh không tồn tại.");

                db.Branches.Remove(branch);
                db.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Lấy danh sách department distinct có employee thuộc branch.
        /// </summary>
        public List<Department> GetDepartmentsByBranch(int branchId)
        {
            using var db = new HrmanagementDbContext();

            var q = from e in db.Employees
                    join d in db.Departments on e.DepartmentId equals d.DepartmentId
                    where e.BranchId == branchId && e.DepartmentId != null
                    select d;

            return q.Distinct().AsNoTracking().OrderBy(d => d.DepartmentName).ToList();
        }

        /// <summary>
        /// Lấy employees theo branch + department
        /// </summary>
        public List<Employee> GetEmployeesByBranchAndDepartment(int branchId, int departmentId)
        {
            using var db = new HrmanagementDbContext();
            return db.Employees
                     .AsNoTracking()
                     .Where(e => e.BranchId == branchId && e.DepartmentId == departmentId)
                     .OrderBy(e => e.FullName)
                     .ToList();
        }

        /// <summary>
        /// Lấy tất cả employees của 1 branch (dùng cho chuyển nhân viên).
        /// </summary>
        public List<Employee> GetEmployeesByBranch(int branchId)
        {
            using var db = new HrmanagementDbContext();
            return db.Employees
                     .AsNoTracking()
                     .Where(e => e.BranchId == branchId)
                     .OrderBy(e => e.FullName)
                     .ToList();
        }

        /// <summary>
        /// Chuyển list employee (employeeIds) sang targetBranchId.
        /// </summary>
        public void TransferEmployeesToBranch(List<string> employeeIds, int targetBranchId)
        {
            if (employeeIds == null || !employeeIds.Any())
                throw new ArgumentException("Không có nhân viên để chuyển.");

            using var db = new HrmanagementDbContext();
            using var tx = db.Database.BeginTransaction();
            try
            {
                var emps = db.Employees.Where(e => employeeIds.Contains(e.EmployeeId)).ToList();
                if (!emps.Any())
                    throw new InvalidOperationException("Không tìm thấy nhân viên.");

                // Cập nhật BranchId cho các employee
                foreach (var e in emps)
                {
                    e.BranchId = targetBranchId;
                    // giữ nguyên DepartmentId, RoleId, IsActive ...
                    db.Employees.Update(e);
                }

                db.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
