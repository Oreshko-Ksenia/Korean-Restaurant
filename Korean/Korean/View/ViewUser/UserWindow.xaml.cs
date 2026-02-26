using Korean.Model;
using Korean.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using System.Windows.Threading;

namespace Korean.View.ViewUser
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        List<orders> user;

        public UserWindow()
        {
            InitializeComponent();
            MySettings.Default.ThisTable = 0;
            DispatcherTimer dispatcher = new DispatcherTimer();
            dispatcher.Tick += new EventHandler(ItemReload);
            dispatcher.Interval = new TimeSpan(0, 0, 2);
            dispatcher.Start();

            try
            {
                App.LanguageChanged += LanguageChanged;

                CultureInfo currLang = App.Language;

                menuLanguage.Items.Clear();
                foreach (var lang in App.Languages)
                {
                    ComboBoxItem menuLang = new ComboBoxItem();
                    menuLang.Content = lang.DisplayName;
                    menuLang.Tag = lang;
                    menuLang.IsSelected = lang.Equals(currLang);
                    menuLang.Selected += ChangeLanguageClick;
                    menuLanguage.Items.Add(menuLang);
                }
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OKCancel);
            }
        }

        private void LanguageChanged(Object sender, EventArgs e)
        {
            CultureInfo currLang = App.Language;

            foreach (ComboBoxItem i in menuLanguage.Items)
            {
                CultureInfo ci = i.Tag as CultureInfo;
                i.IsSelected = ci != null && ci.Equals(currLang);
            }
        }

        private void ChangeLanguageClick(Object sender, EventArgs e)
        {
            ComboBoxItem mi = sender as ComboBoxItem;
            if (mi != null)
            {
                CultureInfo lang = mi.Tag as CultureInfo;
                if (lang != null)
                {
                    App.Language = lang;
                }
            }
        }

        private void LV_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = LV.SelectedIndex;
            LV.SelectedItem = null;
            switch (index)
            {
                case 0:
                    MainGrid.Children.Clear();
                    MainGrid.Children.Add(new MenuUser());
                    break;
                case 1:
                    MainGrid.Children.Clear();
                    MainGrid.Children.Add(new OrdersUser());
                    break;
                case 2:
                    MainGrid.Children.Clear();
                    MainGrid.Children.Add(new ReserveUser());
                    break;
                case 3:
                    MainGrid.Children.Clear();
                    MainGrid.Children.Add(new ReviewsUser());
                    break;
                default: break;
            }
        }

        private void ItemReload(object sender, EventArgs e)
        {
            try
            {
                var user1 = Korean_Entities.GetContext().users.FirstOrDefault(p => p.UserLogin == MySettings.Default.ThisLogin);
                if (user1 != null)
                {
                    user = Korean_Entities.GetContext().orders.Where(p => p.UserOID == user1.UserID).ToList();
                }
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user1 = Korean_Entities.GetContext().users.FirstOrDefault(p => p.UserLogin == MySettings.Default.ThisLogin);
                if (user1 != null)
                {
                    var orders = Korean_Entities.GetContext().orders.Where(p => p.UserOID == user1.UserID).ToList();
                    if (orders.Count > 0)
                    {
                        StringBuilder orderInfo = new StringBuilder();
                        foreach (var order in orders)
                        {
                            string orderStatus = order.OrderStatus == 1 ? "Подтверждён" : "Не подтверждён";
                            orderInfo.AppendLine($"Дата: {order.BookingDatetime}");
                            orderInfo.AppendLine($"Email: {order.UserEmail}");
                            orderInfo.AppendLine($"Пожелания: {order.Wishes}");
                            orderInfo.AppendLine($"Статус: {orderStatus}");
                            orderInfo.AppendLine();
                        }
                        Message.Show(orderInfo.ToString(), MessageBoxButton.OK);
                    }
                    else
                    {
                        Message.Show("У вас ещё нет заказов", MessageBoxButton.OK);
                    }
                }
                else
                {
                    Message.Show("Пользователь не найден", MessageBoxButton.OK);
                }
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }
    }
}
