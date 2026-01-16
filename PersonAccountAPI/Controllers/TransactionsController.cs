using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonAccountAPI.Data;
using PersonAccountAPI.Models;

namespace PersonAccountAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return transaction;
        }

        
        [HttpGet("Account/{accountId}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsByAccount(int accountId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            return transactions;
        }

        
        [HttpPost]
        public async Task<ActionResult<Transaction>> CreateTransaction(Transaction transaction)
        {
        
            var account = await _context.Accounts
                .Include(a => a.Status)
                .FirstOrDefaultAsync(a => a.AccountId == transaction.AccountId);

            if (account == null)
            {
                return BadRequest("Account does not exist.");
            }

        
            if (account.StatusId == 2) 
            {
                return BadRequest("Cannot post transactions to closed accounts.");
            }

            
            if (transaction.TransactionDate > DateTime.Now.Date)
            {
                return BadRequest("Transaction date cannot be in the future.");
            }

            
            if (transaction.Amount == 0)
            {
                return BadRequest("Transaction amount cannot be zero.");
            }

            
            transaction.CaptureDate = DateTime.Now;

            
            _context.Transactions.Add(transaction);

            
            if (transaction.TransactionType == "Credit")
            {
                account.OutstandingBalance += transaction.Amount;
            }
            else if (transaction.TransactionType == "Debit")
            {
                account.OutstandingBalance -= Math.Abs(transaction.Amount);
            }

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.TransactionId }, transaction);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, Transaction transaction)
        {
            if (id != transaction.TransactionId)
            {
                return BadRequest();
            }

        
            var existingTransaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (existingTransaction == null)
            {
                return NotFound();
            }

        
            if (existingTransaction.Account!.StatusId == 2)
            {
                return BadRequest("Cannot modify transactions for closed accounts.");
            }

            
            if (transaction.TransactionDate > DateTime.Now.Date)
            {
                return BadRequest("Transaction date cannot be in the future.");
            }

            
            if (transaction.Amount == 0)
            {
                return BadRequest("Transaction amount cannot be zero.");
            }

            
            if (existingTransaction.TransactionType == "Credit")
            {
                existingTransaction.Account.OutstandingBalance -= existingTransaction.Amount;
            }
            else if (existingTransaction.TransactionType == "Debit")
            {
                existingTransaction.Account.OutstandingBalance += Math.Abs(existingTransaction.Amount);
            }

            
            existingTransaction.TransactionDate = transaction.TransactionDate;
            existingTransaction.Amount = transaction.Amount;
            existingTransaction.TransactionType = transaction.TransactionType;
            existingTransaction.Description = transaction.Description;

            
            if (existingTransaction.TransactionType == "Credit")
            {
                existingTransaction.Account.OutstandingBalance += existingTransaction.Amount;
            }
            else if (existingTransaction.TransactionType == "Debit")
            {
                existingTransaction.Account.OutstandingBalance -= Math.Abs(existingTransaction.Amount);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await TransactionExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
            {
                return NotFound();
            }

            
            if (transaction.TransactionType == "Credit")
            {
                transaction.Account!.OutstandingBalance -= transaction.Amount;
            }
            else if (transaction.TransactionType == "Debit")
            {
                transaction.Account!.OutstandingBalance += Math.Abs(transaction.Amount);
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> TransactionExists(int id)
        {
            return await _context.Transactions.AnyAsync(e => e.TransactionId == id);
        }
    }
}