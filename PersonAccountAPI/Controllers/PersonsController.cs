using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonAccountAPI.Data;
using PersonAccountAPI.Models;

namespace PersonAccountAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Person>>> GetPersons()
        {
            return await _context.Persons
                .Include(p => p.Accounts)
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Person>> GetPerson(int id)
        {
#pragma warning disable CS8620 
            var person = await _context.Persons
                .Include(p => p.Accounts)
                .ThenInclude(a => a.Status)
                .FirstOrDefaultAsync(p => p.PersonId == id);
#pragma warning restore CS8620 

            if (person == null)
            {
                return NotFound();
            }

            return person;
        }

        
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Person>>> SearchPersons(
            [FromQuery] string? idNumber,
            [FromQuery] string? surname,
            [FromQuery] string? accountNumber)
        {
            var query = _context.Persons
                .Include(p => p.Accounts)
                .AsQueryable();

            if (!string.IsNullOrEmpty(idNumber))
            {
                query = query.Where(p => p.IDNumber.Contains(idNumber));
            }

            if (!string.IsNullOrEmpty(surname))
            {
                query = query.Where(p => p.Surname.Contains(surname));
            }

            if (!string.IsNullOrEmpty(accountNumber))
            {
                query = query.Where(p => p.Accounts!.Any(a => a.AccountNumber.Contains(accountNumber)));
            }

            return await query.ToListAsync();
        }

        
        [HttpPost]
        public async Task<ActionResult<Person>> CreatePerson(Person person)
        {
            
            if (await _context.Persons.AnyAsync(p => p.IDNumber == person.IDNumber))
            {
                return BadRequest("A person with this ID Number already exists.");
            }

            person.CreatedDate = DateTime.Now;
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPerson), new { id = person.PersonId }, person);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePerson(int id, Person person)
        {
            if (id != person.PersonId)
            {
                return BadRequest();
            }

            _context.Entry(person).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await PersonExists(id))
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
        public async Task<IActionResult> DeletePerson(int id)
        {
            var person = await _context.Persons
                .Include(p => p.Accounts)
                .FirstOrDefaultAsync(p => p.PersonId == id);

            if (person == null)
            {
                return NotFound();
            }

            
            if (person.Accounts != null && person.Accounts.Any(a => a.StatusId == 1))
            {
                return BadRequest("Cannot delete person with open accounts. Close all accounts first.");
            }

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> PersonExists(int id)
        {
            return await _context.Persons.AnyAsync(e => e.PersonId == id);
        }
    }
}