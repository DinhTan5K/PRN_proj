using DataAccess;
using Services;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class EditEmployeeWindow : Window
    {
        private EmployeeService _service = new EmployeeService();
        private string _id;   // EmployeeID được truyền vào từ EmployeeWindow

        public EditEmployeeWindow(string id)
        {
            InitializeComponent();
            _id = id;

            LoadComboboxes();   // load danh sách Department, Role, Branch
            LoadEmployee();     // load thông tin nhân viên cần edit
        }

        // LOAD COMBOBOXES
        private void LoadComboboxes()
        {
            using (var db = new HrmanagementDbContext())
            {
                cbDept.ItemsSource = db.Departments.ToList();
                cbDept.DisplayMemberPath = "DepartmentName";
                cbDept.SelectedValuePath = "DepartmentId";

                cbRole.ItemsSource = db.Roles.ToList();
                cbRole.DisplayMemberPath = "RoleName";
                cbRole.SelectedValuePath = "RoleId";

                cbBranch.ItemsSource = db.Branches.ToList();
                cbBranch.DisplayMemberPath = "BranchName";
                cbBranch.SelectedValuePath = "BranchId";
            }
        }

        // LOAD EMPLOYEE INFO
        private void LoadEmployee()
        {
            var emp = _service.GetEmployeeById(_id);

            txtId.Text = emp.EmployeeId;
            txtName.Text = emp.FullName;
            txtEmail.Text = emp.Email;
            txtPhone.Text = emp.Phone;
            txtAddress.Text = emp.Address;
            txtGender.Text = emp.Gender;

            // Convert DateOnly -> DateTime
            dpDob.SelectedDate = emp.DateOfBirth.ToDateTime(TimeOnly.MinValue);
            dpHire.SelectedDate = emp.HireDate.ToDateTime(TimeOnly.MinValue);

            cbDept.SelectedValue = emp.DepartmentId;
            cbRole.SelectedValue = emp.RoleId;
            cbBranch.SelectedValue = emp.BranchId;
        }

        // SAVE UPDATE
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var emp = _service.GetEmployeeById(_id);

            emp.FullName = txtName.Text;
            emp.Email = txtEmail.Text;
            emp.Phone = txtPhone.Text;
            emp.Address = txtAddress.Text;
            emp.Gender = txtGender.Text;

            emp.DateOfBirth = DateOnly.FromDateTime(dpDob.SelectedDate.Value);
            emp.HireDate = DateOnly.FromDateTime(dpHire.SelectedDate.Value);

            emp.DepartmentId = (int)cbDept.SelectedValue;
            emp.RoleId = (int)cbRole.SelectedValue;
            emp.BranchId = (int)cbBranch.SelectedValue;

            _service.UpdateEmployee(emp);

            MessageBox.Show("Employee updated successfully!");
            this.Close();
        }
    }
}
