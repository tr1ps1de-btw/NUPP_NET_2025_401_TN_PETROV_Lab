using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineStore.Common;
using OnlineStore.Infrastructure;
using OnlineStore.Infrastructure.Models;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1. Перевірка моделей у пам'яті (Логіка з Common)
        var laptop = new Electronics("LapTop", 28500, "Vivibook", "Asus", "Vivobook 16 pro", 12);
        var jacket = new Clothing("Куртка", 3500, "Повсякденна", "M", "Чорний", "Хлопок");

        Console.WriteLine("=== Перевірка моделей у пам'яті ===");
        Console.WriteLine(laptop.GetInfo());
        Console.WriteLine(jacket.GetInfo());

        // 2. Робота з базою даних SQLite
        Console.WriteLine("\n=== Робота з базою даних SQLite ===");

        using var db = new OnlineStoreContext();

        // Ініціалізація репозиторіїв та сервісів для всіх сутностей
        var customerService = new CrudServiceAsync<CustomerModel>(new Repository<CustomerModel>(db), db);
        var adminService = new CrudServiceAsync<AdminModel>(new Repository<AdminModel>(db), db);
        var orderService = new CrudServiceAsync<OrderModel>(new Repository<OrderModel>(db), db);

        // --- ЗАПОВНЕННЯ ТАБЛИЦІ ADMINS ---
        var newAdmin = new AdminModel
        {
            Username = "Admin_Petrov",
            Email = "admin.petrov@gmail.com",
            Department = "IT-Відділ",
            HasFullAccess = true
        };
        await adminService.CreateAsync(newAdmin);
        Console.WriteLine("Адміністратора збережено.");

        // --- ЗАПОВНЕННЯ ТАБЛИЦІ CUSTOMERS ---
        var newCustomer = new CustomerModel
        {
            Username = "Nikita Petrov",
            Email = "nikita.petrov1005@gmail.com",
            Address = "Kyiv",
            PhoneNumber = "0958034234"
        };

        Console.WriteLine("Додавання клієнта в базу...");
        bool isCreated = await customerService.CreateAsync(newCustomer);

        if (isCreated)
        {
            Console.WriteLine("Клієнта успішно збережено в OnlineStore.db!");

            // --- ЗАПОВНЕННЯ ТАБЛИЦІ ORDERS ---
            // Прив'язуємо замовлення до Id щойно створеного клієнта
            var newOrder = new OrderModel
            {
                CreatedAt = DateTime.Now,
                CustomerId = newCustomer.Id // EF автоматично заповнює Id після створення
            };
            await orderService.CreateAsync(newOrder);
            Console.WriteLine("Замовлення для клієнта створено.");
        }

        // --- ЧИТАННЯ ТА ВИВІД ВСІХ ДАНИХ (READ) ---
        Console.WriteLine("\n=== СПИСОК УСІХ ЗАПИСІВ ІЗ БАЗИ ===");

        // Вивід Покупців
        var allCustomers = await customerService.ReadAllAsync();
        foreach (var c in allCustomers)
        {
            Console.WriteLine($"[Клієнт] ID: {c.Id} | Ім'я: {c.Username} | Email: {c.Email}");
        }

        // Вивід Адміністраторів
        var allAdmins = await adminService.ReadAllAsync();
        foreach (var a in allAdmins)
        {
            Console.WriteLine($"[Адмін] ID: {a.Id} | Ім'я: {a.Username} | Відділ: {a.Department}");
        }

        // Вивід Замовлень
        var allOrders = await orderService.ReadAllAsync();
        foreach (var o in allOrders)
        {
            Console.WriteLine($"[Замовлення] ID: {o.Id} | Дата: {o.CreatedAt} | ID Клієнта: {o.CustomerId}");
        }

        Console.WriteLine("\nПрограма завершена. Натисніть будь-яку клавішу...");
        Console.ReadKey();
    }
}