using Korean.Model;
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

namespace Korean.View.ViewAdmin
{
    /// <summary>
    /// Логика взаимодействия для UsersEditAdmin.xaml
    /// </summary>
    public partial class UsersEditAdmin : Window
    {
        private users _user;

        public UsersEditAdmin(users user = null)
        {
            InitializeComponent();
            _user = user ?? new users();
            DataContext = _user;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (txtUserPassword != null)
            {
                _user.UserPassword = txtUserPassword.Password;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_user.UserLogin))
                errors.AppendLine("Укажите логин пользователя.");
            if (string.IsNullOrWhiteSpace(_user.UserPassword))
                errors.AppendLine("Укажите пароль пользователя.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var context = Korean_Entities.GetContext();
                context.users.Add(_user);
                context.SaveChanges();
                MessageBox.Show("Информация сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
