using System.Collections.Generic;
using System.IO;
using System.Text.Json; 

namespace HRManagement.DAL
{
    public class FileStorageService<T> where T : class
    {
        public void Save(string filePath, List<T> data)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, jsonString);
        }

        public List<T> Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }
            string jsonString = File.ReadAllText(filePath);
            if (string.IsNullOrEmpty(jsonString))
            {
                return new List<T>();
            }
            var data = JsonSerializer.Deserialize<List<T>>(jsonString);
            return data ?? new List<T>();
        }
    }
}