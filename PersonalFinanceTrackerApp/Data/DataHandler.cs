using Newtonsoft.Json;
using PersonalFinanceTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace PersonalFinanceTrackerApp.Data
{
    public static class DataHandler
    {
        public static List<User> LoadUsers(string fileName = "users.json")
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, fileName);
                return LoadData<User>(filePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading users: {ex.Message}");
                return new List<User>();
            }
        }

        public static void SaveUsers(List<User> users, string fileName = "users.json")
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, fileName);
                SaveData(users, filePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving users: {ex.Message}");
                throw;
            }
        }

        public static List<T> LoadData<T>(string fileName)
        {
            try
            {
                if (File.Exists(fileName))
                {
                    string jsonData = File.ReadAllText(fileName);
                    var result = JsonConvert.DeserializeObject<List<T>>(jsonData);
                    return result ?? new List<T>();
                }
                Debug.WriteLine($"File not found: {fileName}");
                return new List<T>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading data from {fileName}: {ex.Message}");
                throw;
            }
        }

        public static void SaveData<T>(List<T> data, string fileName)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(fileName, jsonData);
                Debug.WriteLine($"Successfully saved data to {fileName}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving data to {fileName}: {ex.Message}");
                throw;
            }
        }

        // Helper method to ensure all required files exist
        public static void InitializeDataFiles()
        {
            string[] requiredFiles = { "users.json", "expenses.json", "incomes.json" };
            foreach (var file in requiredFiles)
            {
                string filePath = Path.Combine(Application.StartupPath, file);
                if (!File.Exists(filePath))
                {
                    File.WriteAllText(filePath, "[]");
                    Debug.WriteLine($"Created file: {file}");
                }
            }
        }
    }
}