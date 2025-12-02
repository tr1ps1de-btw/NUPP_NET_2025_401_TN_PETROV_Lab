using System;
using System.Collections.Generic;
using System.IO;                 // Для File.ReadAllText и File.WriteAllText
using System.Text.Json;          // Для JsonSerializer

namespace OnlineStore.Common
{
    public class CrudService<T> where T : class
    {
        private List<T> items = new List<T>();

        public void Create(T item)
        {
            items.Add(item);
        }

        public List<T> ReadAll()
        {
            return new List<T>(items);
        }

        public void Update(int index, T newItem)
        {
            if (index >= 0 && index < items.Count)
            {
                items[index] = newItem;
            }
        }

        public void Delete(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                items.RemoveAt(index);
            }
        }

        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(filePath, json);
        }
        public void Load(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}
