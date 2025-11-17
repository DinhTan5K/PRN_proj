using DataAccess;
using System.Collections.Generic;
using System.Linq;

namespace Services
{
    public class EmployeeService
    {
        private readonly EmployeeDAO _dao = new EmployeeDAO();

        // GET LIST (format để UI dùng)
        public List<dynamic> GetEmployees()
        {
            var list = _dao.GetAll();

            return list.Select(e => new
            {
                EmployeeId = e.EmployeeId ?? "",
                FullName = e.FullName ?? "",
                Gender = e.Gender ?? "",
                Phone = e.Phone ?? "",
                Email = e.Email ?? "",
                Address = e.Address ?? "",

                DateOfBirth = e.DateOfBirth.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd"),
                HireDate = e.HireDate.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd"),

                DepartmentName = e.Department?.DepartmentName ?? "",
                RoleName = e.Role?.RoleName ?? "",
                BranchName = e.Branch?.BranchName ?? ""
            }).ToList<dynamic>();
        }

        // GET ONE
        public Employee GetEmployeeById(string id)
        {
            return _dao.GetById(id);
        }

        // ADD
        public void AddEmployee(Employee emp)
        {
            _dao.Add(emp);
        }

        // UPDATE
        public void UpdateEmployee(Employee emp)
        {
            _dao.Update(emp);
        }

        // DELETE
        public void DeleteEmployee(string id)
        {
            _dao.Delete(id);
        }
    }
}
