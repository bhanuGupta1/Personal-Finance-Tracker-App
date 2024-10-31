using System;

namespace PersonalFinanceTrackerApp.Models
{
    public class Expense
    {
        public Guid Id { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
