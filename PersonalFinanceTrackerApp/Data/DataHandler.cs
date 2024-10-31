using Newtonsoft.Json;
using PersonalFinanceTrackerApp.Models;
using System.Collections.Generic;
using System.IO;

namespace PersonalFinanceTrackerApp.Data
{
    public static class DataHandler
    {
        public static List<User> LoadUsers(string fileName = "users.json")
        {
            return LoadData<User>(fileName);
        }

        public static void SaveUsers(List<User> users, string fileName = "users.json")
        {
            SaveData(users, fileName);
        }

        public static List<T> LoadData<T>(string fileName)
        {
            if (File.Exists(fileName))
            {
                string jsonData = File.ReadAllText(fileName);
                return JsonConvert.DeserializeObject<List<T>>(jsonData);
            }
            return new List<T>();
        }

        public static void SaveData<T>(List<T> data, string fileName)
        {
            string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(fileName, jsonData);
        }
    }
}
