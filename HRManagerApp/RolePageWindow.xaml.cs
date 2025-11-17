using DataAccess;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HRManagerApp
{
    /// <summary>
    /// Interaction logic for RolePageWindow.xaml
    /// </summary>
    public partial class RolePageWindow : Window
    {
        private readonly RoleService _service = new RoleService();
        private Role? selectedRole = null;
        private List<Role> originalRoles;
        public RolePageWindow()
        {
            InitializeComponent();
            LoadRoles();
        }
        private void LoadRoles()
        {
            originalRoles = _service.GetAll();
            dgRoles.ItemsSource = null;
            dgRoles.ItemsSource = originalRoles;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            var filtered = originalRoles
                .Where(r => r.RoleName.ToLower().Contains(keyword))
                .ToList();

            dgRoles.ItemsSource = filtered;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Chưa nhập tên role.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalary.Text?.Trim(), out decimal salary))
            {
                MessageBox.Show("Base salary phải là số hợp lệ.", "Sai định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedRole == null) // Add
            {
                var r = new Role
                {
                    RoleName = txtRoleName.Text.Trim(),
                    BaseSalary = salary,
                    Description = txtDescription.Text?.Trim()
                };

                try
                {
                    _service.Add(r);
                    MessageBox.Show("Đã thêm role mới.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else // Update
            {
                selectedRole.RoleName = txtRoleName.Text.Trim();
                selectedRole.BaseSalary = salary;
                selectedRole.Description = txtDescription.Text?.Trim();

                try
                {
                    _service.Update(selectedRole);
                    MessageBox.Show("Đã cập nhật role.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            ClearForm();
            LoadRoles();
        }


        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSort.SelectedItem is ComboBoxItem item)
            {
                string sortType = item.Tag.ToString();
                IEnumerable<Role> sorted = originalRoles;

                switch (sortType)
                {
                    case "NameAsc":
                        sorted = originalRoles.OrderBy(r => r.RoleName);
                        break;

                    case "NameDesc":
                        sorted = originalRoles.OrderByDescending(r => r.RoleName);
                        break;

                    case "SalaryAsc":
                        sorted = originalRoles.OrderBy(r => r.BaseSalary);
                        break;

                    case "SalaryDesc":
                        sorted = originalRoles.OrderByDescending(r => r.BaseSalary);
                        break;
                }

                dgRoles.ItemsSource = sorted.ToList();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var contextRole = btn?.DataContext as Role;

            if (contextRole == null)
            {
                MessageBox.Show("Không tìm thấy role để sửa.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Optionally fetch fresh from DB
            selectedRole = _service.GetById(contextRole.RoleId) ?? contextRole;

            formTitle.Text = "Edit Role";
            txtRoleName.Text = selectedRole.RoleName;
            txtSalary.Text = selectedRole.BaseSalary.ToString();
            txtDescription.Text = selectedRole.Description;
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var contextRole = btn?.DataContext as Role;

            if (contextRole == null)
            {
                MessageBox.Show("Không tìm thấy role để xóa.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc muốn xóa role '{contextRole.RoleName}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _service.Delete(contextRole.RoleId);
                MessageBox.Show("Đã xóa role.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            selectedRole = null;
            formTitle.Text = "Add New Role";
            txtRoleName.Text = string.Empty;
            txtSalary.Text = string.Empty;
            txtDescription.Text = string.Empty;

            // nếu muốn bỏ chọn dòng DataGrid:
            dgRoles.SelectedItem = null;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow m = new MainWindow();
            m.Show();
            this.Close();
        }
    }
}
