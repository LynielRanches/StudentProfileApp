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

namespace StudentProfileApp
{
    /// <summary>
    /// Interaction logic for ProfileWindow.xaml
    /// </summary>
  public partial class ProfileWindow : Window
    {
        private readonly string _username;

        public ProfileWindow(string username)
        {
            InitializeComponent();
            _username = username;
        }

        private void ProfileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            tbWelcome.Text = "Welcome, " + _username + "!";
            tbStatus.Text = "Logged in at " + DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow login = new MainWindow();
                login.Show();
                Close();
            }
            else
            {
                tbStatus.Text = "Logout cancelled";
            }
        }
    }
}
