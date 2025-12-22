using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
  // Нова сутність, що реалізує IEntity для CRUD-сервісу
    public class WarehouseItem : IEntity
    {
        public Guid Id { get; set; }
        
        // Кількість одиниць товару на складі
        public int Quantity { get; set; } 
        
        // Номер зони зберігання (для ідентифікації)
        public int ZoneNumber { get; set; } 
        
        // Об'єм, який займає ця позиція на складі (для статистики)
        public double VolumeCubicMeters { get; set; } 

        private static readonly Random _random = new Random();
        private static readonly object _syncLock = new object();

        // Статичний метод генерації (вимога завдання)
        public static WarehouseItem CreateNew()
        {
            // Lock для потокобезпечного використання Random
            lock (_syncLock)
            {
                return new WarehouseItem
                {
                    Id = Guid.NewGuid(),
                    Quantity = _random.Next(1, 1000), // Кількість від 1 до 1000
                    ZoneNumber = _random.Next(1, 50), // Зона складу
                    VolumeCubicMeters = Math.Round(0.1 + (_random.NextDouble() * 5.0), 2) // Об'єм від 0.1 до 5.1 куб. м
                };
            }
        }
        public override string ToString()
        {
            return $"Warehouse Item [Zone: {ZoneNumber}, Qty: {Quantity} units, Volume: {VolumeCubicMeters} m³]";
        }
    }
}
