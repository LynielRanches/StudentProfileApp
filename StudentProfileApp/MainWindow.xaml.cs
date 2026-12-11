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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentProfileApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdateLoginButton();
        }

        private void UpdateLoginButton()
        {
            btnLogin.IsEnabled =
                !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                !string.IsNullOrWhiteSpace(pwdPassword.Password);
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsername.Text == "student" &&
                pwdPassword.Password == "wpf2026")
            {
                ProfileWindow profile = new ProfileWindow(txtUsername.Text);
                profile.Show();
                Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
                tbLoginStatus.Foreground = Brushes.Red;

                pwdPassword.Clear();
                pwdPassword.Focus();
            }
        }
    }
}
