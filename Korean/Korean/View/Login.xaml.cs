using Korean.View.ViewAdmin;
using Korean.View.ViewKitchen;
using Korean.View.ViewUser;
using System;
using System.Collections.Generic;
using System.Data;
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
using Korean.Properties;

namespace Korean.View
{
    public partial class Login : UserControl
    {
        public Authorization authorization;
        public Login(Authorization _authorization)
        {
            InitializeComponent();
            authorization = _authorization;
        }

        private void enter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (loginField.Text.Length == 0 && passwordField.Password.Length == 0)
                {
                    Message.Show("Логин и пароль должны быть заполнены", MessageBoxButton.OK);
                }
                if (loginField.Text.Length > 0)
                {
                    if (loginField.Text.Length > 20)
                    {
                        Message.Show("Логин не может быть длинной больше 20 символов!", MessageBoxButton.OK);
                    }
                    else
                    {
                        if (passwordField.Password.Length > 20)
                        {
                            Message.Show("Логин не может быть длинной больше 20 символов!", MessageBoxButton.OK);
                        }
                        else
                        {
                            if (passwordField.Password.Length > 0)
                            {
                                DataTable dt_user = authorization.Select("SELECT * FROM [dbo].[USERS] WHERE [UserLogin] = '" + loginField.Text +
                                                                                                    "' AND [UserPassword] = '" + passwordField.Password + "'");
                                if (dt_user.Rows.Count > 0)
                                {
                                    MySettings.Default.ThisLogin = loginField.Text;
                                    MySettings.Default.Save();

                                    Message.Show("Добро пожаловать!", MessageBoxButton.OK);
                                    AdminWindow win1 = new AdminWindow();
                                    UserWindow win2 = new UserWindow();
                                    KitchenWindow win3 = new KitchenWindow();
                                    if (loginField.Text == "admin")
                                    {
                                        win1.Show();

                                    }
                                    else if (loginField.Text == "kitchen")
                                    {
                                        win3.Show();
                                    }
                                    else
                                    {
                                        win2.Show();
                                    }
                                    authorization.Close();
                                }
                                else Message.Show("Пользователь с таким логином и паролем не существует", MessageBoxButton.OK);
                            }
                            else Message.Show("Введите пароль", MessageBoxButton.OK);
                        }
                    }
                }
                else Message.Show("Введите логин", MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }

        private void reg_Click(object sender, RoutedEventArgs e)
        {
            authorization.OpenControl(Authorization.controls.register);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.authorization.Close();
        }
    }
}
