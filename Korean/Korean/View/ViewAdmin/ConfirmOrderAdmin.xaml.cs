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
using System.Windows.Shapes;

namespace Korean.View.ViewAdmin
{
    public interface IEmailSender
    {
        void SendEmail(string to, string subject, string body);
    }

    public class MockEmailSender : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Message sent to: {to}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Body: {body}");
        }
    }

    public partial class ConfirmOrderAdmin : Window
    {
        private IEmailSender _emailSender;
        private orders _currentOrder = new orders();

        public ConfirmOrderAdmin(orders selectedOrder, IEmailSender emailSender)
        {
            InitializeComponent();
            _currentOrder = selectedOrder;
            _emailSender = emailSender;
            DataContext = _currentOrder;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentOrder.OrderStatus = 1;

                StringBuilder errors = new StringBuilder();
                if (_currentOrder.OrderStatus == null)
                    errors.AppendLine("Для подтверждения нужно указать 1");

                if (errors.Length > 0)
                {
                    Message.Show(errors.ToString(), MessageBoxButton.OKCancel);
                    return;
                }

                Korean_Entities.GetContext().SaveChanges();
                Message.Show("Статус заказа обновлён", MessageBoxButton.OKCancel);

                _emailSender.SendEmail(_currentOrder.UserEmail, "Подтверждение заказа", $"Ваш заказ был подтверждён. Дата и время, на которое забронирован столик - {_currentOrder.BookingDatetime}, номер столика - {_currentOrder.TableOID}. Спасибо, что выбираете нас! Будем ждать Вас с нетерпением :)");

                this.Close();
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OKCancel);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentOrder.OrderStatus = -1;

                Korean_Entities.GetContext().SaveChanges();
                Message.Show("Статус заказа обновлён", MessageBoxButton.OKCancel);

                _emailSender.SendEmail(_currentOrder.UserEmail, "Отмена заказа", $"Ваш заказ был отменен. Дата и время, на которое был забронирован столик - {_currentOrder.BookingDatetime}, номер столика - {_currentOrder.TableOID}. Пожалуйста, свяжитесь с нами для получения дополнительной информации.");

                this.Close();
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OKCancel);
            }
        }
    }
}

