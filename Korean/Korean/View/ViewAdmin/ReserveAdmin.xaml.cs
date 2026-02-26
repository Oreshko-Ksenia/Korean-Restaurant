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
    /// Логика взаимодействия для ReserveAdmin.xaml
    /// </summary>
    public partial class ReserveAdmin : UserControl
    {
        private readonly Korean_Entities context;

        public ReserveAdmin()
        {
            InitializeComponent();
            context = Korean_Entities.GetContext();
            DispatcherTimer dispatcher = new DispatcherTimer();
            dispatcher.Tick += new EventHandler(ItemReload);
            dispatcher.Interval = new TimeSpan(0, 0, 2);
            dispatcher.Start();
            this.IsVisibleChanged += Reserve_IsVisibleChanged;
        }

        private void Reserve_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                try
                {
                    context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                    DGridReserve.ItemsSource = context.orders.Where(p => p.OrderStatus == 0)
                        .Select(p => new {
                            p.TableOID,
                            p.UserEmail,
                            p.BookingDatetime
                        })
                        .ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dishesDelete = DGridReserve.SelectedItems.Cast<orders>().ToList();

                if (MessageBox.Show($"Вы точно хотите удалить следующие {dishesDelete.Count()} элементов?", "Внимание",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    context.orders.RemoveRange(dishesDelete);
                    context.SaveChanges();

                    MessageBox.Show("Данные удалены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    ItemReload(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ItemReload(object sender, EventArgs e)
        {
            DGridReserve.ItemsSource = context.orders.ToList();
        }

        private void BtnSaveReserve_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ReserveEditAdmin editReserve = new ReserveEditAdmin();
                editReserve.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

}

