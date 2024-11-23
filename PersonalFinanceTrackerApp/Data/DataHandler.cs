using Newtonsoft.Json;
using PersonalFinanceTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace PersonalFinanceTrackerApp.Data
{
    public static class DataHandler
    {
        private static readonly string DefaultDirectory = AppDomain.CurrentDomain.BaseDirectory;

        /// <summary>
        /// Loads the list of users from a JSON file.
        /// </summary>
        /// <param name="fileName">The name of the JSON file (default: users.json).</param>
        /// <returns>A list of users.</returns>
        public static List<User> LoadUsers(string fileName = "users.json")
        {
            return LoadData<User>(fileName);
        }

        /// <summary>
        /// Saves the list of users to a JSON file.
        /// </summary>
        /// <param name="users">The list of users to save.</param>
        /// <param name="fileName">The name of the JSON file (default: users.json).</param>
        public static void SaveUsers(List<User> users, string fileName = "users.json")
        {
            SaveData(users, fileName);
        }

        /// <summary>
        /// Loads a generic list of data from a JSON file.
        /// </summary>
        /// <typeparam name="T">The type of data to load.</typeparam>
        /// <param name="fileName">The name of the JSON file.</param>
        /// <returns>A list of the specified data type.</returns>
        public static List<T> LoadData<T>(string fileName)
        {
            string filePath = Path.Combine(DefaultDirectory, fileName);

            if (!File.Exists(filePath))
                return new List<T>();

            try
            {
                string jsonData = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<List<T>>(jsonData) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file {filePath}: {ex.Message}");
                return new List<T>();
            }
        }

        /// <summary>
        /// Saves a generic list of data to a JSON file.
        /// </summary>
        /// <typeparam name="T">The type of data to save.</typeparam>
        /// <param name="data">The list of data to save.</param>
        /// <param name="fileName">The name of the JSON file.</param>
        public static void SaveData<T>(List<T> data, string fileName)
        {
            string filePath = Path.Combine(DefaultDirectory, fileName);

            try
            {
                string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(filePath, jsonData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file {filePath}: {ex.Message}");
                throw;
            }
        }
    }
}
