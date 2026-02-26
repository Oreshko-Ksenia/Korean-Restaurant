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
using System.Windows.Threading;

namespace Korean.View.ViewAdmin
{
    /// <summary>
    /// Логика взаимодействия для OrdersAdmin.xaml
    /// </summary>
    public partial class OrdersAdmin : UserControl
    {
        private orders _order = new orders();

        public OrdersAdmin()
        {
            InitializeComponent();
            DispatcherTimer dispatcher = new DispatcherTimer();
            dispatcher.Tick += new EventHandler(ItemReload);
            dispatcher.Interval = new TimeSpan(0, 0, 2);
            dispatcher.Start();
        }

        private void Order_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                try
                {
                    Korean_Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                    DGridOrders.ItemsSource = Korean_Entities.GetContext().orders.Where(p => p.OrderStatus == 0).ToList();
                }
                catch (Exception ex)
                {
                    Message.Show(ex.Message, MessageBoxButton.OK);
                }
            }
        }

        private void ItemReload(object sender, EventArgs e)
        {
            DGridOrders.ItemsSource = Korean_Entities.GetContext().orders.Where(p => p.OrderStatus == 0).ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IEmailSender emailSender = new MockEmailSender();

                ConfirmOrderAdmin confirmOrderAdmin = new ConfirmOrderAdmin((sender as Button).DataContext as orders, emailSender);
                confirmOrderAdmin.Show();
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }
    }
}
