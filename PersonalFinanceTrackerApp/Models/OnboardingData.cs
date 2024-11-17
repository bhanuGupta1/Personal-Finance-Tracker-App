using System;
using System.IO;
using Newtonsoft.Json; // Ensure you have the Newtonsoft.Json NuGet package installed

namespace PersonalFinanceTrackerApp.Models
{
    public class OnboardingData
    {
        public string Name { get; set; }
        public string FinancialGoal { get; set; }

        // File path for saving the onboarding data locally
        private static string filePath = "onboarding_data.json";

        // Method to save onboarding data to a JSON file
        public void SaveData()
        {
            string jsonData = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(filePath, jsonData);
        }

        // Method to load onboarding data from a JSON file
        public static OnboardingData LoadData()
        {
            if (File.Exists(filePath))
            {
                string jsonData = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<OnboardingData>(jsonData);
            }
            return new OnboardingData(); // Return a new object if no file exists
        }
    }
}
