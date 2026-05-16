using Lab_11_be.Data;
using Lab_11_be.Models;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Lab_11_be
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            using (var context = new AppDbContext())
            {
                if (!context.Products.Any())
                {
                    var products = new[]
                    {
                        new Product { Name = "коньки фигурные Edea Ice Fly", Category = "коньки", Price = 45000, Stock = 15 },
                        new Product { Name = "коньки фигурные Jackson Ultima", Category = "коньки", Price = 38000, Stock = 10 },
                        new Product { Name = "платье для фигурного катания, голубое со стразами", Category = "одежда", Price = 12000, Stock = 8 },
                        new Product { Name = "платье для фигурного катания, красное с паетками", Category = "одежда", Price = 13500, Stock = 5 },
                        new Product { Name = "лезвия MK Professional", Category = "лезвия", Price = 8000, Stock = 20 },
                        new Product { Name = "лезвия John Wilson Pattern 99", Category = "лезвия", Price = 11000, Stock = 12 },
                        new Product { Name = "чехлы для коньков силиконовые", Category = "аксессуары", Price = 1500, Stock = 30 },
                        new Product { Name = "сумка для коньков", Category = "аксессуары", Price = 3500, Stock = 10 },
                        new Product { Name = "термогетры (нагреватели)", Category = "аксессуары", Price = 2500, Stock = 18 },
                        new Product { Name = "спортивные колготки телесного цвета", Category = "одежда", Price = 800, Stock = 40 },
                        new Product { Name = "юбка для выступлений с пайетками", Category = "одежда", Price = 6500, Stock = 7 },
                        new Product { Name = "диски для хореографии музыкальные", Category = "медиа", Price = 500, Stock = 25 },
                        new Product { Name = "утяжелители для прыжков", Category = "тренировки", Price = 1800, Stock = 14 }
                    };
                    context.Products.AddRange(products);
                    context.SaveChanges();
                }
            }
        }
    }
}

