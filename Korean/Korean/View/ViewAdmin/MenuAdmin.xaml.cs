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
    /// Логика взаимодействия для MenuAdmin.xaml
    /// </summary>
    public partial class MenuAdmin : UserControl
    {

        public MenuAdmin()
        {
            InitializeComponent();
            DispatcherTimer dispatcher = new DispatcherTimer();
            dispatcher.Tick += new EventHandler(ItemReload);
            dispatcher.Interval = new TimeSpan(0, 0, 2);
            dispatcher.Start();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var dishesDelete = DGridMenu.SelectedItems.Cast<menu>().ToList();

            if (MessageBox.Show($"Вы точно хотите удалить следующие {dishesDelete.Count()} Элементов?", "Внимание",
               MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Korean_Entities.GetContext().menu.RemoveRange(dishesDelete);
                    Korean_Entities.GetContext().SaveChanges();
                    Message.Show("Данные удалены", MessageBoxButton.OKCancel);

                    DGridMenu.ItemsSource = Korean_Entities.GetContext().menu.ToList();
                }
                catch (Exception ex)
                {
                    Message.Show(ex.Message.ToString(), MessageBoxButton.OKCancel);
                }
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MenuEditAdmin editMenu = new MenuEditAdmin();
            editMenu.Show();
        }

        private void Menu_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (Visibility == Visibility.Visible)
                {

                    Korean_Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                    DGridMenu.ItemsSource = Korean_Entities.GetContext().menu.ToList();

                }
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }

        }

        private void ItemReload(object sender, EventArgs e)
        {
            DGridMenu.ItemsSource = Korean_Entities.GetContext().menu.ToList();
        }


    }
}

