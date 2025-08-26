using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Users
    {
        [Key]
        public int? userId { get; set; }
        public string email { get; set; }
        public string passwordHash { get; set; }
        public ICollection<Transactions>? Transactions { get; set; }
    }
}