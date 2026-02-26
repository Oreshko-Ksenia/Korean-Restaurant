using Korean.Model;
using Korean.Properties;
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
    /// <summary>
    /// Логика взаимодействия для ReserveEditAdmin.xaml
    /// </summary>
    public partial class ReserveEditAdmin : Window
    {
        private orders _reservation = new orders();
        public string Path { get; set; }
        public string Type { get; set; }

        public ReserveEditAdmin()
        {
            InitializeComponent();
            DataContext = _reservation;
        }

        private void BtnSaveReserve_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            string tableNumberText = t1.Text.Trim();

            if (!int.TryParse(tableNumberText, out int tableNumber))
            {
                errors.AppendLine("Укажите корректный номер столика.");
            }

            if (Picker.Value == null)
            {
                errors.AppendLine("Укажите дату и время брони.");
            }

            string emailText = t3.Text.Trim();
            if (string.IsNullOrWhiteSpace(emailText) || emailText.Length > 50)
            {
                errors.AppendLine("Укажите корректный email.");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show($"Вы допустили ошибки при изменении бронирования:\n{errors}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _reservation.TableOID = tableNumber;
            _reservation.BookingDatetime = Picker.Value.Value;
            _reservation.UserEmail = emailText;

            try
            {
                var context = Korean_Entities.GetContext();

                var user1 = context.users.Where(p => p.UserLogin == MySettings.Default.ThisLogin).FirstOrDefault();

                if (_reservation.OrderID == 0)
                {
                    context.orders.Add(_reservation);
                }
                else
                {
                    var existingReservation = context.orders.Find(_reservation.OrderID);
                    if (existingReservation != null)
                    {
                        existingReservation.TableOID = _reservation.TableOID;
                        existingReservation.BookingDatetime = _reservation.BookingDatetime;
                        existingReservation.UserEmail = _reservation.UserEmail;
                    }
                }

                context.SaveChanges();

                MessageBox.Show("Информация сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.Close();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                StringBuilder errorMessage = new StringBuilder();
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errorMessage.AppendLine($"{validationErrors.Entry.Entity}:{validationError.ErrorMessage}");
                    }
                }
                MessageBox.Show(errorMessage.ToString(), "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
