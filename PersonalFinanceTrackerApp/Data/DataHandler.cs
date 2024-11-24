using Newtonsoft.Json;
using PersonalFinanceTrackerApp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace PersonalFinanceTrackerApp.Data
{
    public static class DataHandler
    {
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
                throw; // Re-throw to be handled by caller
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
                throw; // Re-throw to be handled by caller
            }
        }
    }
}
