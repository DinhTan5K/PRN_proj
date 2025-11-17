using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BranchService
    {
        private readonly BranchDAO _dao;

        public BranchService()
        {
            _dao = new BranchDAO();
        }

        public List<Branch> GetAllBranches()
        {
            return _dao.GetAllBranches();
        }

        public int CreateBranch(Branch b)
        {
            if (b == null) throw new ArgumentNullException(nameof(b));
            if (string.IsNullOrWhiteSpace(b.BranchName))
                throw new ArgumentException("Tên chi nhánh là bắt buộc.");
            return _dao.CreateBranch(b);
        }

        /// <summary>
        /// Kiểm tra xem chi nhánh có nhân viên không (true nếu còn).
        /// </summary>
        public bool HasEmployees(int branchId)
        {
            var count = _dao.CountEmployeesInBranch(branchId);
            return count > 0;
        }

        /// <summary>
        /// Xóa chi nhánh; nếu còn nhân viên sẽ ném InvalidOperationException.
        /// </summary>
        public void DeleteBranch(int branchId)
        {
            if (HasEmployees(branchId))
            {
                throw new InvalidOperationException("Chi nhánh vẫn còn nhân viên nên không thể xóa");
            }
            _dao.DeleteBranch(branchId);
        }

        public List<Department> GetDepartmentsByBranch(int branchId)
        {
            return _dao.GetDepartmentsByBranch(branchId);
        }

        public List<Employee> GetEmployeesByBranchAndDepartment(int branchId, int departmentId)
        {
            return _dao.GetEmployeesByBranchAndDepartment(branchId, departmentId);
        }

        public List<Employee> GetEmployeesByBranch(int branchId)
        {
            return _dao.GetEmployeesByBranch(branchId);
        }

        /// <summary>
        /// Chuyển nhân viên (list employeeIds) sang chi nhánh targetBranchId.
        /// </summary>
        public void TransferEmployees(List<string> employeeIds, int targetBranchId)
        {
            if (employeeIds == null || employeeIds.Count == 0)
                throw new ArgumentException("Không có nhân viên để chuyển.");
            _dao.TransferEmployeesToBranch(employeeIds, targetBranchId);
        }
    }
}
