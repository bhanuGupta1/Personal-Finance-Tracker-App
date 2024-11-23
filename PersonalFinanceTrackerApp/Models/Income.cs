using System;

namespace PersonalFinanceTrackerApp.Models
{
    public class Income
    {
        public Income()
        {
            Id = Guid.NewGuid();  // Generate new GUID on creation
        }

        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Source { get; set; }
    }
}