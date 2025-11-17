using Services;
using System.Windows;
using System.Windows.Controls;

namespace HRManagerApp
{
    public partial class EmployeeWindow : Window
    {
        private EmployeeService _service = new EmployeeService();
        private bool _isLoading = false;
        private bool _isSelecting = false;

        public EmployeeWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        // LOAD LIST
        private void LoadEmployees()
        {
            _isLoading = true;

            dgEmployees.ItemsSource = _service.GetEmployees();

            _isLoading = false;
        }



        private string SafeGet(object obj, string property)
        {
            try
            {
                var p = obj.GetType().GetProperty(property);

                if (p == null)
                    return $"[❌ Missing: {property}]";

                var value = p.GetValue(obj);

                return value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                return $"[❌ ERROR {property}: {ex.Message}]";
            }
        }


        // SELECT EMPLOYEE
        private void dgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
                if (dgEmployees.SelectedItem == null)
                    return;

                var emp = dgEmployees.SelectedItem;
                var props = emp.GetType().GetProperties()
                    .Select(p => $"{p.Name} = {p.GetValue(emp)}")
                    .ToList();
                txtId.Text = SafeGet(emp, "EmployeeId");
                txtName.Text = SafeGet(emp, "FullName");
                txtGender.Text = SafeGet(emp, "Gender");
                txtPhone.Text = SafeGet(emp, "Phone");
                txtEmail.Text = SafeGet(emp, "Email");
                txtAddress.Text = SafeGet(emp, "Address");

                txtDob.Text = SafeGet(emp, "DateOfBirth");
                txtHireDate.Text = SafeGet(emp, "HireDate");

                txtDept.Text = SafeGet(emp, "DepartmentName");
                txtRole.Text = SafeGet(emp, "RoleName");
                txtBranch.Text = SafeGet(emp, "BranchName");
            }


        private async void AskAi_Click(object sender, RoutedEventArgs e)
        {
            var ai = new GeminiService();

            string info = $@"
Tên: {txtName.Text}
Giới tính: {txtGender.Text}
Ngày sinh: {txtDob.Text}
Phòng ban: {txtDept.Text}
Chức vụ: {txtRole.Text}
Chi nhánh: {txtBranch.Text}
";

            string reply = await ai.AskAsync(
                $"Hãy phân tích nhân viên sau và viết mô tả ngắn, rõ ràng:\n{info}"
            );

            MessageBox.Show(reply, "AI phân tích");
        }




        private async void BtnAIExec_Click(object sender, RoutedEventArgs e)
        {
            var service = new AICommandService();

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lệnh AI:", "AI Command", "");

            if (string.IsNullOrWhiteSpace(input)) return;

            try
            {
                string result = await service.ExecuteCommand(input);
                MessageBox.Show(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "AI ERROR:\n" + ex.Message +
                    "\n\nSTACKTRACE:\n" + ex.StackTrace);
            }

        }




        // DELETE
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Select employee first!");
                return;
            }

            string id = txtId.Text;

            if (MessageBox.Show("Delete this employee?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                return;

            _service.DeleteEmployee(id);

            LoadEmployees();

            MessageBox.Show("Deleted successfully!");
        }

        // ADD
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeWindow add = new AddEmployeeWindow();
            add.ShowDialog();
            LoadEmployees();
        }

        // EDIT
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Select employee to edit!");
                return;
            }

            string id = txtId.Text;

            EditEmployeeWindow edit = new EditEmployeeWindow(id);
            edit.ShowDialog();
            LoadEmployees();
        }

        // REFRESH
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow m = new MainWindow();
            m.Show();
            Close();
        }
    }
}
