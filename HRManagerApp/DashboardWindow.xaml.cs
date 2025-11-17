using DataAccess;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class DashboardWindow : Window
    {
        public DashboardWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new HrmanagementDbContext())
            {
                txtEmployees.Text = db.Employees.Count().ToString();
                txtDepartments.Text = db.Departments.Count().ToString();
                txtBranches.Text = db.Branches.Count().ToString();
                txtRoles.Text = db.Roles.Count().ToString();
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

    }
}
