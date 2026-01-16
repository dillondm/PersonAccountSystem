using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonAccountAPI.Data;
using PersonAccountAPI.Models;

namespace PersonAccountAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AccountsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Account>>> GetAccounts()
        {
            return await _context.Accounts
                .Include(a => a.Person)
                .Include(a => a.Status)
                .Include(a => a.Transactions)
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Account>> GetAccount(int id)
        {
            var account = await _context.Accounts
                .Include(a => a.Person)
                .Include(a => a.Status)
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountId == id);

            if (account == null)
            {
                return NotFound();
            }

            return account;
        }

        
        [HttpGet("Person/{personId}")]
        public async Task<ActionResult<IEnumerable<Account>>> GetAccountsByPerson(int personId)
        {
            var accounts = await _context.Accounts
                .Include(a => a.Status)
                .Include(a => a.Transactions)
                .Where(a => a.PersonId == personId)
                .ToListAsync();

            return accounts;
        }

        
        [HttpPost]
        public async Task<ActionResult<Account>> CreateAccount(Account account)
        {
            
            var personExists = await _context.Persons.AnyAsync(p => p.PersonId == account.PersonId);
            if (!personExists)
            {
                return BadRequest("Person does not exist.");
            }

            
            if (await _context.Accounts.AnyAsync(a => a.AccountNumber == account.AccountNumber))
            {
                return BadRequest("Account number already exists.");
            }

            
            account.CreatedDate = DateTime.Now;
            account.OutstandingBalance = 0;
            account.StatusId = 1; 

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAccount), new { id = account.AccountId }, account);
        }

    
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(int id, Account account)
        {
            if (id != account.AccountId)
            {
                return BadRequest();
            }

            
            var existingAccount = await _context.Accounts.FindAsync(id);
            if (existingAccount == null)
            {
                return NotFound();
            }

            
            existingAccount.AccountNumber = account.AccountNumber;
            existingAccount.StatusId = account.StatusId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await AccountExists(id))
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

        
        [HttpPut("{id}/Close")]
        public async Task<IActionResult> CloseAccount(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }

        
            if (account.OutstandingBalance != 0)
            {
                return BadRequest("Cannot close account with non-zero balance.");
            }

            account.StatusId = 2; 
            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            var account = await _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountId == id);

            if (account == null)
            {
                return NotFound();
            }

            
            if (account.Transactions != null && account.Transactions.Any())
            {
                return BadRequest("Cannot delete account with existing transactions.");
            }

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> AccountExists(int id)
        {
            return await _context.Accounts.AnyAsync(e => e.AccountId == id);
        }
    }
}