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
using Korean.Properties;
using System.Windows.Threading;
using Microsoft.Maps.MapControl.WPF;
using Korean.View.ViewAdmin;

namespace Korean.View.ViewUser
{
    public partial class ReviewsUser : UserControl
    {
        public ApplicationIdCredentialsProvider Provider { get; set; } = new ApplicationIdCredentialsProvider("yUEYrzfL9ZYgm1UQ5KJl~yFMemSXAmt9B1IMoY9TvNw~ApHWaiv9BWijN1VESXCP_2YdlGmU7SiG142BdT3NdWwtzcRsWQcd1eVJxGHdFeKY");
        public ReviewsUser()
        {
            InitializeComponent();
            this.DataContext = this;
            DispatcherTimer dispatcher = new DispatcherTimer();
            dispatcher.Tick += new EventHandler(ItemReload);
            dispatcher.Interval = new TimeSpan(0, 0, 2);
            dispatcher.Start();
        }

        private void ItemReload(object sender, EventArgs e)
        {
            try
            {
                nood.ItemsSource = Korean_Entities.GetContext().reviews.ToList();
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
             ReveiwsAddUser reveiwsAddUser = new ReveiwsAddUser();
            reveiwsAddUser.Show();
        }
    }
}
