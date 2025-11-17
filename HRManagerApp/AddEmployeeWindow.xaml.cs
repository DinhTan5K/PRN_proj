using DataAccess;
using Services;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class AddEmployeeWindow : Window
    {
        private EmployeeService _service = new EmployeeService();

        public AddEmployeeWindow()
        {
            InitializeComponent();
            LoadComboboxes();
        }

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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtId.Text == "" || txtName.Text == "" || dpDob.SelectedDate == null)
            {
                MessageBox.Show("Please fill required fields!");
                return;
            }

            Employee emp = new Employee
            {
                EmployeeId = txtId.Text,
                FullName = txtName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                Gender = txtGender.Text,

                // FIX DATEONLY HERE
                DateOfBirth = DateOnly.FromDateTime(dpDob.SelectedDate.Value),
                HireDate = DateOnly.FromDateTime(dpHire.SelectedDate ?? System.DateTime.Now),

                DepartmentId = (int)cbDept.SelectedValue,
                RoleId = (int)cbRole.SelectedValue,
                BranchId = (int)cbBranch.SelectedValue,
                IsActive = true
            };

            _service.AddEmployee(emp);

            MessageBox.Show("Employee added!");
            this.Close();
        }
    }
}
