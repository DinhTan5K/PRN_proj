using DataAccess;
using HRManagerApp;
using Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HRManagerApp
{
    public partial class BranchView : Window
    {
        private readonly BranchService _service = new BranchService();

        public BranchView()
        {
            InitializeComponent();
            Loaded += BranchView_Loaded;
        }

        private void BranchView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTree();
        }

        private void LoadTree()
        {
            TvBranches.Items.Clear();
            var branches = _service.GetAllBranches();
            foreach (var b in branches)
            {
                var branchNode = new TreeViewItem { Header = $"{b.BranchName} ({b.City})", Tag = b, IsExpanded = false };
                var depts = _service.GetDepartmentsByBranch(b.BranchId);
                if (depts != null && depts.Any())
                {
                    foreach (var d in depts)
                    {
                        var deptNode = new TreeViewItem { Header = d.DepartmentName, Tag = d, IsExpanded = false };
                        var emps = _service.GetEmployeesByBranchAndDepartment(b.BranchId, d.DepartmentId);
                        foreach (var emp in emps)
                        {
                            var empNode = new TreeViewItem { Header = $"{emp.FullName} [{emp.EmployeeId}]", Tag = emp };
                            deptNode.Items.Add(empNode);
                        }
                        branchNode.Items.Add(deptNode);
                    }
                }
                else
                {
                    branchNode.Items.Add(new TreeViewItem { Header = "(Chưa có phòng ban/nhân viên)", IsEnabled = false });
                }

                TvBranches.Items.Add(branchNode);
            }

            // Disable transfer/delete until item selected
            BtnTransfer.IsEnabled = false;
            BtnDelete.IsEnabled = false;
        }

        private void TvBranches_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var sel = TvBranches.SelectedItem as TreeViewItem;
            if (sel == null)
            {
                TxtSelectedHeader.Text = "";
                BtnTransfer.IsEnabled = BtnDelete.IsEnabled = false;
                return;
            }

            TxtSelectedHeader.Text = sel.Header.ToString();

            // Enable delete/transfer only when a branch node is selected (Tag is Branch)
            if (sel.Tag is Branch)
            {
                BtnDelete.IsEnabled = true;
                BtnTransfer.IsEnabled = true;
            }
            else
            {
                BtnDelete.IsEnabled = false;
                BtnTransfer.IsEnabled = false;
            }

            if (sel.Tag is Employee emp)
            {
                TxtEmpID.Text = emp.EmployeeId;
                TxtEmpName.Text = emp.FullName;
                TxtEmpEmail.Text = emp.Email ?? "-";
                TxtEmpPhone.Text = emp.Phone ?? "-";
                TxtEmpActive.Text = emp.IsActive ? "Active" : "Inactive";
            }
            else
            {
                TxtEmpID.Text = TxtEmpName.Text = TxtEmpEmail.Text = TxtEmpPhone.Text = TxtEmpActive.Text = "";
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new BranchFormWindow { Owner = Window.GetWindow(this) };
            if (win.ShowDialog() == true)
            {
                LoadTree();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var sel = TvBranches.SelectedItem as TreeViewItem;
            if (sel == null || !(sel.Tag is Branch branch))
            {
                MessageBox.Show("Vui lòng chọn 1 chi nhánh (node chi nhánh) để xóa.", "Xóa chi nhánh", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra nếu còn nhân viên -> không cho xóa
            if (_service.HasEmployees(branch.BranchId))
            {
                MessageBox.Show("Chi nhánh vẫn còn nhân viên nên không thể xóa", "Không thể xóa", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa chi nhánh '{branch.BranchName}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _service.DeleteBranch(branch.BranchId);
                MessageBox.Show("Xóa chi nhánh thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadTree();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            var sel = TvBranches.SelectedItem as TreeViewItem;
            if (sel == null || !(sel.Tag is Branch branch))
            {
                MessageBox.Show("Vui lòng chọn 1 chi nhánh (node chi nhánh) để chuyển nhân viên.", "Chuyển nhân viên", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var win = new TransferEmployeeWindow(branch.BranchId) { Owner = Window.GetWindow(this) };
            if (win.ShowDialog() == true)
            {
                // Sau khi chuyển, refresh cây
                LoadTree();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTree();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();  
            main.Show();                        

        }
    }
    }
