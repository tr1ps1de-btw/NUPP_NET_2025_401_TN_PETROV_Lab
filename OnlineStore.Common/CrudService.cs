using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using System.Xml;
using Newtonsoft.Json; 

namespace OnlineStore.Common
{
    // Це CrudService з Лабораторної №1 (синхронний)
    public class CrudService<T> where T : class
    {
        private List<T> items = new List<T>();

        public void Create(T item)
        {
            items.Add(item);
        }

        public List<T> ReadAll()
        {
            // Повертаємо копію для безпеки
            return new List<T>(items);
        }

        // ... (Update/Delete методи можна залишити без змін) ...

        // =========================================================
        // === МЕТОДИ ЗБЕРЕЖЕННЯ/ЗАВАНТАЖЕННЯ (ФІКС ПОЛІМОРФІЗМУ) ===
        // =========================================================

        public void Save(string filePath)
        {
            // Виправляємо: вказуємо повне ім'я Newtonsoft.Json.Formatting
            var settings = new JsonSerializerSettings
            {
                Formatting = Newtonsoft.Json.Formatting.Indented, // <-- ФІКС ТУТ
                TypeNameHandling = TypeNameHandling.Objects
            };

            string json = JsonConvert.SerializeObject(items, settings);
            File.WriteAllText(filePath, json);
        }

        public void Load(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            // Налаштування для Newtonsoft.Json, яке дозволяє читати інформацію про тип
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Objects // <--- Ключ до поліморфізму
            };

            string json = File.ReadAllText(filePath);

            // Використовуємо JsonConvert замість JsonSerializer
            var loadedItems = JsonConvert.DeserializeObject<List<T>>(json, settings);

            if (loadedItems != null)
            {
                items = loadedItems;
            }
        }
    }
}