using ExpenseTracker.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using ExpenseTracker.Models;
using System.Transactions;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionController(AppDbContext context)
        {
            _context = context;
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTransaction()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("No se encontró el identificador de usuario en el token.");

            var userId = int.Parse(userIdClaim);
            var transactions = await _context.Transactions
                .Where(t => t.userId == userId)
                .Include(t => t.User)
                .ToListAsync();

            return Ok(transactions);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] PostTransaction transaction)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("No se encontró el identificador de usuario en el token.");

            var userId = int.Parse(userIdClaim);

            var newTransaction = new Transactions
            {
                userId = userId,
                categoryId = transaction.categoryId,
                type = transaction.type,
                amount = transaction.amount,
                date = DateTime.UtcNow,
                description = transaction.description
            };

            _context.Transactions.Add(newTransaction);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Transaction created successfully." });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("No se encontró el identificador de usuario en el token.");
            var userId = int.Parse(userIdClaim);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.transactionsId == id && t.userId == userId);
            if (transaction == null)
                return NotFound("Transaction not found or you do not have permission to delete it.");
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Transaction deleted successfully." });
        }
        [Authorize]
        [HttpGet("piechart")]
        public async Task<IActionResult> GetPieChartByCategory()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("No se encontró el identificador de usuario en el token.");

            var userId = int.Parse(userIdClaim);

            var data = await _context.Transactions
                .Where(t => t.userId == userId && t.type == "expense")
                .Include(t => t.Categories)
                .GroupBy(t => new { t.categoryId, t.Categories.categoryName })
                .Select(g => new
                {
                    CategoryId = g.Key.categoryId,
                    CategoryName = g.Key.categoryName,
                    Total = g.Sum(t => t.amount)
                })
                .ToListAsync();

            return Ok(data);
        }

    }
}
