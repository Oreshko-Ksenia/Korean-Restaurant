using Korean.ViewModel;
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

namespace Korean.View.ViewKitchen
{
    public partial class KitchenMessage : UserControl
    {
        private MessageManager messageManager;

        public KitchenMessage(MessageManager manager)
        {
            InitializeComponent();
            messageManager = AppViewModel.GlobalMessageManager;
            messageManager = manager;
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            string messageText = MessageTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(messageText))
            {
                messageManager.AddMessage(messageText);
                MessageTextBox.Clear();
            }
            else
            {
                Message.Show("Пожалуйста введите сообщение.", MessageBoxButton.OK);
            }
        }
    }
}
