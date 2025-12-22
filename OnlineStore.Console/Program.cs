using OnlineStore.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

internal class Program
{
    private static AutoResetEvent _waitHandle = new AutoResetEvent(false);

    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        //Console.WriteLine("lb1");

        // 1. Створення об'єктів та використання методів
        var laptop = new Electronics("LapTop", 28500, "Vivibook", "Asus", "Vivobook 16 pro", 12);
        Console.WriteLine(laptop.GetInfo());
        var phone = new Electronics("Phone", 60000, "Iphone", "Apple", "Iphone 15 pro max", 12);
        Console.WriteLine(phone.GetInfo());

        decimal discountedPrice = phone.GetDiscountPrice(0);

        Console.WriteLine("");

        var jacket = new Clothing("Куртка", 3500, "Повсякденна", "M", "Чорний", "Хлопок");
        Console.WriteLine(jacket.GetInfo());
        var trousers = new Clothing("Штани", 1600, "ОверСайз", "M", "Синiй", "Джинс");
        Console.WriteLine(trousers.GetInfo());
        Console.WriteLine("");

        var customer1 = new Customer("Nikita", "nikita.petrov1005@gmail.com", "Kyiv", "0958034234");
        var admin = new Admin("Admin", "admin@mail.com", "IT", "Manager", true);

        // 2. Події та Делегати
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

        // 3. Синхронний CrudService
        var productService = new CrudService<Product>();
        productService.Create(laptop);
        productService.Create(phone);

        Console.WriteLine("\n=== Список всех товаров в CRUD (Синхронний) ===");
        foreach (var p in productService.ReadAll())
        {
            Console.WriteLine(p.GetInfo());
        }

        string syncFilePath = "products.json";
        productService.Save(syncFilePath);
        Console.WriteLine($"\nТовари збережено у файл {syncFilePath}");

        var newProductService = new CrudService<Product>();
        newProductService.Load(syncFilePath);
        Console.WriteLine("\n=== Товари після завантаження з файлу (Синхронний) ===");

     
        foreach (var p in newProductService.ReadAll())
        {
            Console.WriteLine(p.GetInfo());
        }

        //Console.WriteLine("lb2");

        // Використовуємо логічний для магазину клас WarehouseItem
        string asyncFilePath = "warehouse_inventory.json";
        ICrudServiceAsync<WarehouseItem> asyncService = new CrudServiceAsync<WarehouseItem>(asyncFilePath);

        Console.WriteLine("\n[1] Починаємо паралельне створення 1000 складських позицій...");
        int numberOfObjects = 1000;

        // 1. Паралельне створення об'єктів 
        Parallel.For(0, numberOfObjects, i =>
        {
            var item = WarehouseItem.CreateNew(); // Використовує lock
            // Чекаємо завершення асинхронного методу у синхронному циклі Parallel.For
            asyncService.CreateAsync(item).GetAwaiter().GetResult();
        });

        Console.WriteLine($"Успішно створено {numberOfObjects} об'єктів.");

        // 2. Розрахунок статистики
        var allItems = await asyncService.ReadAllAsync();

        if (allItems.Any())
        {
            Console.WriteLine("\n[2] --- Статистика складських запасів ---");

            var minQty = allItems.Min(i => i.Quantity);
            var maxQty = allItems.Max(i => i.Quantity);
            var avgQty = allItems.Average(i => i.Quantity);

            var minVol = allItems.Min(i => i.VolumeCubicMeters);
            var maxVol = allItems.Max(i => i.VolumeCubicMeters);
            var avgVol = allItems.Average(i => i.VolumeCubicMeters);

            Console.WriteLine($"Кількість одиниць -> Min: {minQty}, Max: {maxQty}, Середня: {avgQty:F0}");
            Console.WriteLine($"Займаний об'єм (м³) -> Min: {minVol:F2}, Max: {maxVol:F2}, Середній: {avgVol:F2}");
        }

        // 3. Асинхронне збереження у файл
        Console.WriteLine("\n[3] Асинхронне збереження колекції у файл...");
        await asyncService.SaveAsync(); // Використовує SemaphoreSlim
        Console.WriteLine($"Дані збережено у файл '{asyncFilePath}'.");

        // 4. Демонстрація пагінації
        Console.WriteLine("\n[4] Пагінація: Сторінка 3, 2 елементи:");
        var page = await asyncService.ReadAllAsync(3, 2);
        foreach (var item in page)
        {
            Console.WriteLine($" - {item}");
        }

        // 5. Демонстрація примітивів синхронізації (AutoResetEvent)
        Console.WriteLine("\n[5] Демонстрація AutoResetEvent...");

        Thread workerThread = new Thread(Worker);
        workerThread.Start();

        Console.WriteLine("[Main] Головний потік чекає сигналу від робочого потоку...");
        _waitHandle.WaitOne();
        Console.WriteLine("[Main] Сигнал отримано. Робота завершена.");

        Console.WriteLine("\nУсі лабораторні роботи об'єднано та виконано. Натисніть Enter.");
        Console.ReadLine();
    }

    // Метод для демонстрації роботи в окремому потоці (AutoResetEvent)
    static void Worker()
    {
        Console.WriteLine("   [Worker] Робочий потік почав виконання (імітація I/O)...");
        Thread.Sleep(1500);
        Console.WriteLine("   [Worker] Роботу завершено. Відправляю сигнал.");
        _waitHandle.Set();
    }
}

