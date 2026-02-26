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

namespace Korean.View.ViewUser
{
    public partial class MenuUser : UserControl
    {
        public MenuUser()
        {
            InitializeComponent();
            LoadAllProducts();
        }

        private void LoadAllProducts()
        {
            try
            {
                using (var context = new Korean_Entities())
                {
                    var dishes = context.menu.ToList();
                    DishesMenu.Items.Clear();

                    foreach (var dish in dishes)
                    {
                        var stackPanel = new StackPanel();
                        stackPanel.Orientation = Orientation.Vertical;
                        stackPanel.Margin = new Thickness(10);

                        var image = new Image
                        {
                            Source = new BitmapImage(new Uri(dish.DishImage, UriKind.RelativeOrAbsolute)),
                            Width = 100,
                            Height = 100,
                            Margin = new Thickness(0, 0, 0, 10),
                            Tag = dish
                        };

                        image.MouseDown += Image_MouseDown;

                        var nameLabel = new TextBlock
                        {
                            Text = dish.DishName,
                            FontWeight = FontWeights.Bold
                        };

                        var descriptionLabel = new TextBlock
                        {
                            Text = dish.DishDescription,
                            TextWrapping = TextWrapping.Wrap
                        };

                        stackPanel.Children.Add(image);
                        stackPanel.Children.Add(nameLabel);
                        stackPanel.Children.Add(descriptionLabel);

                        DishesMenu.Items.Add(stackPanel);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке блюд: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Image image && image.Tag is menu dish)
            {
                ShowDishDetails(dish);
            }
        }

        private void ShowDishDetails(menu dish)
        {
            string message = $"Название: {dish.DishName}\nОписание: {dish.DishDescription}\nЦена: {dish.DishPrice}\nВес: {dish.DishWeight}г";
            Message.Show(message, MessageBoxButton.OK);
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(query))
            {
                SearchProducts(query);
            }
            else
            {
                LoadAllProducts();
            }
        }

        private void SearchProducts(string query)
        {
            try
            {
                using (var context = new Korean_Entities())
                {
                    var filteredProducts = context.menu
                        .Where(p => p.DishName.ToLower().Contains(query))
                        .ToList();
                    DishesMenu.Items.Clear();

                    foreach (var dish in filteredProducts)
                    {
                        var stackPanel = new StackPanel();
                        stackPanel.Orientation = Orientation.Vertical;
                        stackPanel.Margin = new Thickness(10);

                        var image = new Image
                        {
                            Source = new BitmapImage(new Uri(dish.DishImage, UriKind.RelativeOrAbsolute)),
                            Width = 100,
                            Height = 100,
                            Margin = new Thickness(0, 0, 0, 10),
                            Tag = dish
                        };

                        image.MouseDown += Image_MouseDown;

                        var nameLabel = new TextBlock
                        {
                            Text = dish.DishName,
                            FontWeight = FontWeights.Bold
                        };

                        var descriptionLabel = new TextBlock
                        {
                            Text = dish.DishDescription,
                            TextWrapping = TextWrapping.Wrap
                        };

                        stackPanel.Children.Add(image);
                        stackPanel.Children.Add(nameLabel);
                        stackPanel.Children.Add(descriptionLabel);

                        DishesMenu.Items.Add(stackPanel);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске блюд: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
