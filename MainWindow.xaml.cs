using Lab_11_be.Data;
using Lab_11_be.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_11_be
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Customer _currentUser;
        private List<(int ProductId, int Quantity)> _cart = new List<(int, int)>();

        public MainWindow(Customer user)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeText.Text = $"добро пожаловать, {_currentUser.FirstName} {_currentUser.LastName} ({(user.Role == "Admin" ? "админ" : "покупатель")})";

            if (_currentUser.Role == "Admin")
            {
                ManageProductsTab.Visibility = Visibility.Visible;
                AllOrdersTab.Visibility = Visibility.Visible;
                UsersTab.Visibility = Visibility.Visible;
                AddToCartBtn.Visibility = Visibility.Collapsed;
                CheckoutBtn.Visibility = Visibility.Collapsed;
                QuantityBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                ManageProductsTab.Visibility = Visibility.Collapsed;
                AllOrdersTab.Visibility = Visibility.Collapsed;
                UsersTab.Visibility = Visibility.Collapsed;
            }

            LoadData();
        }

        private void LoadData()
        {
            LoadProducts();
            if (_currentUser.Role == "Customer")
                LoadMyOrders();
            else
            {
                LoadAdminProducts();
                LoadAllOrders();
                LoadUsers();
            }
        }

        private void LoadProducts(string searchText = null)
        {
            using (var context = new AppDbContext())
            {
                var products = context.Products.AsQueryable();
                if (!string.IsNullOrWhiteSpace(searchText))
                    products = products.Where(p => p.Name.Contains(searchText));
                ProductsGrid.ItemsSource = products.ToList();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadProducts(SearchBox.Text);

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsGrid.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("выберите товар.", "корзина", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("введите корректное количество.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (qty > selectedProduct.Stock)
            {
                MessageBox.Show($"недостаточно товара. доступно: {selectedProduct.Stock}", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = _cart.FirstOrDefault(c => c.ProductId == selectedProduct.Id);
            if (existing.ProductId != 0)
            {
                _cart.Remove(existing);
                _cart.Add((selectedProduct.Id, existing.Quantity + qty));
            }
            else
                _cart.Add((selectedProduct.Id, qty));

            MessageBox.Show($"товар \"{selectedProduct.Name}\" добавлен. всего позиций: {_cart.Count}", "корзина", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("корзина пуста.", "оформление", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new AppDbContext())
            {
                var productIds = _cart.Select(c => c.ProductId).ToList();
                var products = context.Products.Where(p => productIds.Contains(p.Id)).ToDictionary(p => p.Id);
                foreach (var item in _cart)
                {
                    if (products[item.ProductId].Stock < item.Quantity)
                    {
                        MessageBox.Show($"недостаточно товара \"{products[item.ProductId].Name}\".", "ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                var order = new Order
                {
                    CustomerId = _currentUser.Id,
                    OrderDate = DateTime.Now,
                    Status = "новый",
                    TotalAmount = 0
                };
                context.Orders.Add(order);
                context.SaveChanges();

                decimal total = 0;
                foreach (var item in _cart)
                {
                    var product = products[item.ProductId];
                    context.OrderProducts.Add(new OrderProduct
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    });
                    product.Stock -= item.Quantity;
                    total += product.Price * item.Quantity;
                }
                order.TotalAmount = total;
                context.SaveChanges();

                _cart.Clear();
                MessageBox.Show($"заказ №{order.Id} оформлен на сумму {total:C}", "успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadMyOrders();
                LoadProducts();
            }
        }

        private void LoadMyOrders()
        {
            using (var context = new AppDbContext())
            {
                var orders = context.Orders
                    .Where(o => o.CustomerId == _currentUser.Id)
                    .Select(o => new { o.Id, o.OrderDate, o.Status, o.TotalAmount })
                    .ToList();
                MyOrdersGrid.ItemsSource = orders;
            }
        }

        private void LoadAdminProducts() => using (var context = new AppDbContext()) AdminProductsGrid.ItemsSource = context.Products.ToList();
        private void LoadAllOrders()
    {
        using (var context = new AppDbContext())
        {
            var orders = context.Orders.Select(o => new
            {
                o.Id,
                Покупатель = o.Customer.FirstName + " " + o.Customer.LastName,
                o.OrderDate,
                o.Status,
                o.TotalAmount
            }).ToList();
            AllOrdersGrid.ItemsSource = orders;
        }
    }
    private void LoadUsers() => using (var context = new AppDbContext()) UsersGrid.ItemsSource = context.Customers.ToList();

        // CRUD товары
        private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        using (var context = new AppDbContext())
        {
            var p = context.Products.Find(id);
            if (p == null) return;
            var dlg = new ProductDialog(p);
            if (dlg.ShowDialog() == true)
            {
                p.Name = dlg.ProductName;
                p.Category = dlg.ProductCategory;
                p.Price = dlg.ProductPrice;
                p.Stock = dlg.ProductStock;
                context.SaveChanges();
                LoadAdminProducts();
                LoadProducts();
            }
        }
    }
    private void DeleteProduct_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            using (var context = new AppDbContext())
            {
                var p = context.Products.Include(x => x.OrderProducts).FirstOrDefault(x => x.Id == id);
                if (p != null)
                {
                    context.Products.Remove(p);
                    context.SaveChanges();
                    LoadAdminProducts();
                    LoadProducts();
                }
            }
        }
    }
    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new ProductDialog();
        if (dlg.ShowDialog() == true)
        {
            using (var context = new AppDbContext())
            {
                context.Products.Add(new Product
                {
                    Name = dlg.ProductName,
                    Category = dlg.ProductCategory,
                    Price = dlg.ProductPrice,
                    Stock = dlg.ProductStock
                });
                context.SaveChanges();
                LoadAdminProducts();
                LoadProducts();
            }
        }
    }

    // CRUD заказы (админ)
    private void ChangeOrderStatus_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        var dlg = new InputDialog("Выберите статус", new[] { "новый", "оплачен", "отправлен", "доставлен", "отменён" });
        if (dlg.ShowDialog() == true)
        {
            using (var context = new AppDbContext())
            {
                var order = context.Orders.Find(id);
                if (order != null)
                {
                    order.Status = dlg.SelectedValue;
                    context.SaveChanges();
                    LoadAllOrders();
                }
            }
        }
    } 
    
    private void DeleteOrder_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        if (MessageBox.Show($"Удалить заказ №{id}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            using (var context = new AppDbContext())
            {
                var order = context.Orders.Include(o => o.OrderProducts).FirstOrDefault(o => o.Id == id);
                if (order != null)
                {
                    context.Orders.Remove(order);
                    context.SaveChanges();
                    LoadAllOrders();
                }
            }
        }
    }

    // CRUD пользователи (админ)
    private void EditUser_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        using (var context = new AppDbContext())
        {
            var u = context.Customers.Find(id);
            if (u == null) return;
            var dlg = new UserEditDialog(u);
            if (dlg.ShowDialog() == true)
            {
                u.FirstName = dlg.FirstName;
                u.LastName = dlg.LastName;
                u.Email = dlg.Email;
                u.PhoneNumber = dlg.PhoneNumber;
                u.DeliveryAddress = dlg.DeliveryAddress;
                u.Role = dlg.Role;
                context.SaveChanges();
                LoadUsers();
            }
        }
    }
    private void DeleteUser_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        if (MessageBox.Show("Удалить пользователя? Все его заказы также будут удалены.", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            using (var context = new AppDbContext())
            {
                var u = context.Customers.Include(c => c.Orders).FirstOrDefault(c => c.Id == id);
                if (u != null)
                {
                    context.Customers.Remove(u);
                    context.SaveChanges();
                    LoadUsers();
                }
            }
        }
    }
    private void ResetPassword_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        string newPass = "123456";
        using (var context = new AppDbContext())
        {
            var u = context.Customers.Find(id);
            if (u != null)
            {
                u.Password = newPass;
                context.SaveChanges();
                MessageBox.Show($"Пароль сброшен на '{newPass}'", "Успех", MessageBoxButton.OK);
            }
        }
    }

    // Редактирование профиля покупателя
    private void EditProfile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new UserEditDialog(_currentUser, false);
        if (dlg.ShowDialog() == true)
        {
            using (var context = new AppDbContext())
            {
                var u = context.Customers.Find(_currentUser.Id);
                u.FirstName = dlg.FirstName;
                u.LastName = dlg.LastName;
                u.PhoneNumber = dlg.PhoneNumber;
                u.DeliveryAddress = dlg.DeliveryAddress;
                context.SaveChanges();
                _currentUser = u;
                WelcomeText.Text = $"добро пожаловать, {_currentUser.FirstName} {_currentUser.LastName} ({(u.Role == "Admin" ? "админ" : "покупатель")})";
                MessageBox.Show("Профиль обновлён.", "Успех", MessageBoxButton.OK);
            }
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }
}
