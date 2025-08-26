namespace ExpenseTracker.Models
{
    public class Transactions
    {
        public int transactionsId { get; set; }
        public int userId { get; set; }
        public int categoryId { get; set; }
        public string? type { get; set; } // "income" or "expense"
        public decimal amount { get; set; }
        public DateTime date { get; set; }
        public string? description { get; set; }
        public Category? Categories { get; set; } // Navigation property to Categories
        public Users? User { get; set; } // Navigation property to Users 
    }
}
