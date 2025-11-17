using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class EmployeeDAO
    {
        // GET ALL
        public List<Employee> GetAll()
        {
            using var db = new HrmanagementDbContext();

            return db.Employees
                .Include(e => e.Department)
                .Include(e => e.Role)
                .Include(e => e.Branch)
                .ToList();
        }

        // GET ONE
        public Employee GetById(string id)
        {
            using var db = new HrmanagementDbContext();
            return db.Employees.FirstOrDefault(e => e.EmployeeId == id);
        }

        // ADD
        public void Add(Employee emp)
        {
            using var db = new HrmanagementDbContext();
            db.Employees.Add(emp);
            db.SaveChanges();
        }

        // UPDATE
        public void Update(Employee emp)
        {
            using var db = new HrmanagementDbContext();
            db.Employees.Update(emp);
            db.SaveChanges();
        }

        // DELETE
        public void Delete(string id)
        {
            using var db = new HrmanagementDbContext();
            var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == id);

            if (emp != null)
            {
                db.Employees.Remove(emp);
                db.SaveChanges();
            }
        }
    }
}
