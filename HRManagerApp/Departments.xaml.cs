using DataAccess;
using Services;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class Departments : Window
    {
        private DepartmentService service = new DepartmentService();
        private Department? selectedDept;

        public Departments()
        {
            InitializeComponent();
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            var list = service.GetAll();

            lvDepartments.ItemsSource = list;
            cbNewDepartment.ItemsSource = list;
        }

        private void lvDepartments_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedDept = lvDepartments.SelectedItem as Department;
            if (selectedDept != null)
            {
                txtName.Text = selectedDept.DepartmentName;
                txtDesc.Text = selectedDept.Description;

                dgEmployee.ItemsSource = selectedDept.Employees.ToList();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên phòng ban không được để trống!");
                return;
            }

            var dept = new Department
            {
                DepartmentName = txtName.Text.Trim(),
                Description = txtDesc.Text.Trim()
            };

            service.Add(dept);
            MessageBox.Show("Thêm phòng ban thành công!");

            LoadDepartments();
            txtName.Clear();
            txtDesc.Clear();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDept == null)
            {
                MessageBox.Show("Vui lòng chọn phòng ban cần sửa.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên phòng ban không được để trống!");
                return;
            }

            selectedDept.DepartmentName = txtName.Text.Trim();
            selectedDept.Description = txtDesc.Text.Trim();

            service.Update(selectedDept);
            MessageBox.Show("Cập nhật phòng ban thành công!");

            LoadDepartments();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDept == null)
            {
                MessageBox.Show("Vui lòng chọn phòng ban cần xóa.");
                return;
            }

            if (selectedDept.Employees != null && selectedDept.Employees.Count > 0)
            {
                MessageBox.Show("Không thể xóa phòng ban này vì vẫn còn nhân viên đang trực thuộc.");
                return;
            }

            service.Delete(selectedDept.DepartmentId);

            MessageBox.Show("Xóa phòng ban thành công!");

            LoadDepartments();
            dgEmployee.ItemsSource = null;
            txtName.Clear();
            txtDesc.Clear();
        }

        private void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployee.SelectedItem is not Employee emp)
            {
                MessageBox.Show("Hãy chọn nhân viên cần chuyển.");
                return;
            }

            if (cbNewDepartment.SelectedValue is null)
            {
                MessageBox.Show("Hãy chọn phòng ban mới.");
                return;
            }

            int newDeptId = (int)cbNewDepartment.SelectedValue;

            bool ok = service.TransferEmployee(emp.EmployeeId, newDeptId);

            if (ok)
            {
                MessageBox.Show("Chuyển phòng ban thành công!");
                LoadDepartments();
                dgEmployee.ItemsSource = null;
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên!");
            }
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }


    }
}
