namespace ExpenseTracker.Models
{
    public class PostTransaction
    {
        public int categoryId { get; set; }
        public string? type { get; set; } // "income" or "expense"
        public decimal amount { get; set; }
        public string? description { get; set; }
    }
}
