using DataAccess;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class DepartmentDAO
    {
        public List<Department> GetAll()
        {
            using var db = new HrmanagementDbContext();
            return db.Departments
                     .Include(d => d.Employees)
                     .ThenInclude(e => e.Branch)
                     .ToList();
        }

        public Department? GetById(int id)
        {
            using var db = new HrmanagementDbContext();
            return db.Departments
                     .Include(d => d.Employees)
                     .FirstOrDefault(d => d.DepartmentId == id);
        }

        public void Add(Department dept)
        {
            using var db = new HrmanagementDbContext();
            db.Departments.Add(dept);
            db.SaveChanges();
        }

        public void Update(Department dept)
        {
            using var db = new HrmanagementDbContext();
            db.Departments.Update(dept);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new HrmanagementDbContext();
            var dept = db.Departments.FirstOrDefault(d => d.DepartmentId == id);
            if (dept != null)
            {
                db.Departments.Remove(dept);
                db.SaveChanges();
            }
        }
        public bool TransferEmployee(string employeeId, int newDeptId)
        {
            using var db = new HrmanagementDbContext();

            var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (emp == null)
                return false;

            emp.DepartmentId = newDeptId;
            db.SaveChanges();
            return true;
        }


        public bool AddEmployeeToDepartment(string employeeId, int deptId)
        {
            using var db = new HrmanagementDbContext();

            var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (emp == null)
                return false;

            emp.DepartmentId = deptId;
            db.SaveChanges();
            return true;
        }
    }
}
