using DataAccess;
using HRManagerApp;
using Services;
using System;
using System.Windows;
using System.Xml.Linq;

namespace HRManagerApp
{
    public partial class BranchFormWindow : Window
    {
        private readonly BranchService _service = new BranchService();

        public BranchFormWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var name = TxtName.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên chi nhánh.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var b = new Branch
            {
                BranchName = name,
                City = TxtCity.Text?.Trim(),
                Address = TxtAddress.Text?.Trim()
            };

            try
            {
                _service.CreateBranch(b);
                MessageBox.Show("Thêm chi nhánh thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
