using OnlineStore.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

internal class Program
{
    static void Main(string[] args)
    {
        var laptop = new Electronics("LapTop", 28500, "Vivibook", "Asus", "Vivobook 16 pro", 12);
        Console.WriteLine(laptop.GetInfo());
        var phone = new Electronics("Phone", 60000, "Iphone", "Apple", "Iphone 15 pro max", 12);
        Console.WriteLine(phone.GetInfo());

        decimal discountedPrice = phone.GetDiscountPrice(0);
        //Console.WriteLine($"Цiна телефону зi знижкою 50%: {discountedPrice} UAH");

        Console.WriteLine("");

        var jacket = new Clothing("Куртка", 3500, "Повсякденна", "M", "Чорний", "Хлопок");
        Console.WriteLine(jacket.GetInfo());
        var trousers = new Clothing("Штани", 1600, "ОверСайз", "M", "Синiй", "Джинс");
        Console.WriteLine(trousers.GetInfo());
        Console.WriteLine("");

        var customer1 = new Customer("Nikita", "nikita.petrov1005@gmail.com", "Kyiv", "0958034234");
        var admin = new Admin("Admin", "admin@mail.com", "IT", "Manager", true);

        Order.OnOrderCreated += (newOrder) =>
        {
            Console.WriteLine($"Нове замовлення #{newOrder.OrderId} вiд {newOrder.Customer.Username}");
        };

        var order = new Order(customer1, new List<Product> { phone, jacket }, "Credit Card", 0);

        Console.WriteLine("");
        Console.WriteLine($"Покупець #{customer1.UserId}, {customer1.Username}. Сума замовлення: {order.TotalPrice()} UAH");
        Console.WriteLine($"Статус: {order.Status}, Оплата: {order.PaymentMethod}");
        Console.WriteLine("");
        Customer.ShowTotalCustomers();

        var productService = new CrudService<Product>();
        productService.Create(laptop);
        productService.Create(phone);

        Console.WriteLine("\n=== Список всех товаров в CRUD ===");
        foreach (var p in productService.ReadAll())
        {
            Console.WriteLine(p.GetInfo());
        }

        string filePath = "products.json";
        productService.Save(filePath);
        Console.WriteLine($"\nТовари збережено у файл {filePath}");

        var newProductService = new CrudService<Product>();
        newProductService.Load(filePath);
        Console.WriteLine("\n=== Товари після завантаження з файлу ===");
        foreach (var p in newProductService.ReadAll())
        {
            Console.WriteLine(p.GetInfo());
        }
    }
}

