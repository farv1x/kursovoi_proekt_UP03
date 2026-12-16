using System.Linq;
using System.Windows;

namespace ServiceCenterApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var pass = pbPass.Password.Trim();

            using (var db = new user42_dbEntities())
            {
                var user = db.Service_Users.FirstOrDefault(u =>
                    u.Email == login && u.Password == pass);

                if (user == null)
                {
                    lblError.Text = "Неверный логин или пароль";
                    return;
                }

                var role = db.Service_Roles
                    .FirstOrDefault(r => r.RoleID == user.RoleID)?.RoleName
                    ?? string.Empty;

                new DashboardWindow(user.UserID, role).Show();
                Close();
            }
        }
    }
}