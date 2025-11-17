using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HRManagerApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new WelcomePage();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string tag = btn.Tag.ToString();

            switch (tag)
            {
                case "Dashboard":
                    DashboardWindow d = new DashboardWindow();
                    d.Show();
                    this.Hide();
                    break;

                case "Employees":
                    EmployeeWindow ew = new EmployeeWindow();
                    ew.Show();
                    this.Close();
                    break;

                case "Departments":
                    Departments de = new Departments();
                    de.Show();
                    this.Close();
                    break;

                case "Branches":
                    BranchView br = new BranchView();
                    br.Show();
                    this.Close();
                    break;

                case "Roles":
                    RolePageWindow ro = new RolePageWindow();
                    ro.Show();
                    this.Close();
                    break;

                case "Review":
                    PerformanceReviewWindow pe = new PerformanceReviewWindow();
                    pe.Show();
                    this.Close();
                    break;

                case "Logout":
                    HRLogin login = new HRLogin();
                    login.Show();    
                    this.Close();   
                    break;
            }
        }



    }
}