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

namespace Korean.View.ViewAdmin
{
    public partial class AdminMessage : UserControl
    {
        private MessageManager messageManager;
        public AdminMessage(MessageManager manager)
        {
            InitializeComponent();
            messageManager = manager;
            DataContext = messageManager;
            MessagesListView.ItemsSource = messageManager.Messages;
        }
    }
}
