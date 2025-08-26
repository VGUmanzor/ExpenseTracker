namespace ExpenseTracker.Models
{
    public class Category
    {
        public int categoryId { get; set; }
        public string? categoryName { get; set; }
        public ICollection<Transactions> Transaction { get; set; } // Cambiado de Transactions? a ICollection<Transactions>
    }
}
