using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class DepartmentService
    {
        private readonly DepartmentDAO _dao;

        public DepartmentService()
        {
            _dao = new DepartmentDAO();
        }

        // Lấy tất cả phòng ban
        public List<Department> GetAll()
        {
            return _dao.GetAll();
        }

        // Lấy phòng ban theo ID
        public Department? GetById(int id)
        {
            return _dao.GetById(id);
        }

        // Thêm phòng ban
        public bool Add(Department dept)
        {
            _dao.Add(dept);
            return true;
        }

        // Cập nhật phòng ban
        public bool Update(Department dept)
        {
            _dao.Update(dept);
            return true;
        }

        // Xóa phòng ban
        public bool Delete(int id)
        {
            _dao.Delete(id);
            return true;
        }

        // Chuyển nhân viên sang phòng ban khác
        public bool TransferEmployee(string employeeId, int newDeptId)
        {
            return _dao.TransferEmployee(employeeId, newDeptId);
        }

        // Thêm nhân viên vào phòng khi chưa có
        public bool AddEmployeeToDepartment(string employeeId, int deptId)
        {
            return _dao.AddEmployeeToDepartment(employeeId, deptId);
        }
    }
}
