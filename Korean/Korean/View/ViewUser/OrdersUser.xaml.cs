using Korean.Model;
using Korean.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace Korean.View.ViewUser
{
    public partial class OrdersUser : UserControl
    {
        DateTime date = DateTime.Now;
        private orders _order = new orders();
        int userid;
        public string email;
        public string wish;
        public DateTime reservedDate; 
        List<orders> orderedtables; 
        List<orders> usersOrdered;
        List<orders> usersOrdered1

        public OrdersUser()
        {
            InitializeComponent();
            try
            {
                using (var db = new Korean_Entities())
                {
                    var user1 = Korean_Entities.GetContext().users.Where(p => p.UserLogin == MySettings.Default.ThisLogin).FirstOrDefault();
                    userid = user1.UserID;
                    usersOrdered = Korean_Entities.GetContext().orders.Where(p => p.OrderStatus == 0).ToList();
                    usersOrdered1 = Korean_Entities.GetContext().orders.Where(p => p.OrderStatus == 1).ToList();
                    orderedtables = Korean_Entities.GetContext().orders.ToList();
                }
            }
            catch (Exception ex)
            {
                Message.Show(ex.Message, MessageBoxButton.OK);
            }
        }

        private void b1_Click(object sender, RoutedEventArgs e)
        {
            DataContext = _order;
            try
            {
                // Инициализация полей
                _order.UserOID = userid;
                email = Email.Text;
                wish = Wishes.Text;
                reservedDate = (DateTime)Picker.Value;

                // Валидация полей
                StringBuilder errors = new StringBuilder();
                if (string.IsNullOrWhiteSpace(email) || email.Length > 30)
                    errors.AppendLine("Неверный формат почты.");
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase))
                    errors.AppendLine("Неправильный формат почты.");
                if (wish.Length > 200)
                    errors.AppendLine("Пожелания слишком длинные.");
                if (reservedDate.Hour < 8 || reservedDate.Hour > 22)
                    errors.AppendLine("Время брони вне рабочего времени ресторана.");
                if (errors.Length > 0)
                {
                    Message.Show($"Вы допустили ошибку при оформлении заказа: {errors.ToString()}", MessageBoxButton.OK);
                    return;
                }

                // Заполнение полей
                _order.UserEmail = email;
                _order.Wishes = wish;
                _order.BookingDatetime = reservedDate;
                _order.OrderStatus = 0;
                _order.TableOID = MySettings.Default.ThisTable;

                // Сохранение данных
                if (_order.OrderID == 0)
                    Korean_Entities.GetContext().orders.Add(_order);
                Korean_Entities.GetContext().SaveChanges();

                Message.Show("Заказ успешно оформлен!", MessageBoxButton.OK);
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        sb.AppendLine($"{validationErrors.Entry.Entity}:{validationError.ErrorMessage}");
                    }
                }
                string errorMessage = $"Ошибка валидации данных: {sb.ToString()}";
                Message.Show(errorMessage, MessageBoxButton.OK);
                Console.WriteLine(errorMessage); // Вывод в консоль
                System.IO.File.WriteAllText("validation_errors.log", errorMessage); // Логирование
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при сохранении данных: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nВнутреннее исключение: {ex.InnerException.Message}";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += $"\nВнутреннее внутреннее исключение: {ex.InnerException.InnerException.Message}";
                    }
                }
                Message.Show(errorMessage, MessageBoxButton.OK);
                Console.WriteLine(errorMessage); // Вывод в консоль
                System.IO.File.WriteAllText("errors.log", errorMessage); // Логирование
            }
        }


    }
}

