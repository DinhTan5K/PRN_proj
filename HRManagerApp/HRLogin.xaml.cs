using DataAccess;
using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for HRLogin.xaml
    /// </summary>
    public partial class HRLogin : Window
    {
        public HRLogin()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password.Trim();

                using (var db = new HrmanagementDbContext())
                {
                    var user = db.UserLogins
                        .FirstOrDefault(x => x.Username == username && x.Password == password);

                    if (user == null)
                    {
                        lblError.Text = "Sai username hoặc password!";
                        lblError.Visibility = Visibility.Visible;
                        return;
                    }
                }

                // =============================
                // FIX CRASH CHUẨN
                // =============================

                MainWindow main = new MainWindow();
                main.Show();

                this.Close();  // đóng login, không Hide()
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "LOGIN ERROR:\n" + ex.Message +
                    "\n\nSTACKTRACE:\n" + ex.StackTrace,
                    "LOGIN CRASH DEBUG");
            }
        }



    }
}
