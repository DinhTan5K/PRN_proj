using DataAccess;
using HRManagerApp;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HRManagerApp
{
    public partial class TransferEmployeeWindow : Window
    {
        private readonly BranchService _service = new BranchService();
        private readonly int _fromBranchId;
        private List<Employee> _employees;

        public TransferEmployeeWindow(int fromBranchId)
        {
            InitializeComponent();
            _fromBranchId = fromBranchId;
            Loaded += TransferEmployeeWindow_Loaded;
        }

        private void TransferEmployeeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Load from-branch name
            var branches = _service.GetAllBranches();
            var fromBranch = branches.FirstOrDefault(b => b.BranchId == _fromBranchId);
            TxtFromBranch.Text = fromBranch?.BranchName ?? $"ID {_fromBranchId}";

            // Target branch combobox: exclude from-branch
            var targets = branches.Where(b => b.BranchId != _fromBranchId).ToList();
            CmbTargetBranch.ItemsSource = targets;
            if (targets.Any()) CmbTargetBranch.SelectedIndex = 0;

            // Load employees of from-branch
            _employees = _service.GetEmployeesByBranch(_fromBranchId);
            IcEmployees.ItemsSource = _employees;
        }

        private void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            var target = CmbTargetBranch.SelectedItem as Branch;
            if (target == null)
            {
                MessageBox.Show("Vui lòng chọn chi nhánh nhận.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Lấy employeeId của những checkbox đã checked
            var selectedIds = new List<string>();
            foreach (var item in IcEmployees.Items)
            {
                var container = IcEmployees.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;
                // Because ItemsControl doesn't generate container with CheckBox directly, better find checkboxes via VisualTree:
            }

            // Simpler: iterate VisualChildren of IcEmployees (the DataTemplate creates CheckBoxes as direct children in the ScrollViewer),
            // so we search for CheckBox descendants of IcEmployees.
            var checkBoxes = FindVisualChildren<CheckBox>(IcEmployees).Where(cb => cb.IsChecked == true).ToList();
            foreach (var cb in checkBoxes)
            {
                if (cb.Tag is string empId)
                    selectedIds.Add(empId);
            }

            if (!selectedIds.Any())
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 nhân viên để chuyển.", "Thiếu chọn", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn chuyển {selectedIds.Count} nhân viên sang '{target.BranchName}'?", "Xác nhận chuyển", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _service.TransferEmployees(selectedIds, target.BranchId);
                MessageBox.Show("Chuyển nhân viên thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuyển nhân viên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Utility to find visual children
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                if (child is T t) yield return t;
                foreach (var childOfChild in FindVisualChildren<T>(child))
                    yield return childOfChild;
            }
        }
    }
}
