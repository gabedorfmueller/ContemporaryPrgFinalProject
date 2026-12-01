using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

[Route("api/[controller]")]
[ApiController]
public class HobbiesController : ControllerBase
{
    private readonly AppDbContext _context;
    public HobbiesController(AppDbContext context)
    {
        _context = context;
    }

   

    // GET: api/Hobby/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int? id)
    {

        if (id == null || id == 0)
            return Ok(await _context.Hobbies.Take(5).ToListAsync());

        var item = await _context.Hobbies.FindAsync(id);
        return item == null ? NotFound() : Ok(item);

    }

    // PUT: api/Hobby/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutHobby(int? id, Hobby hobby)
    {
        if (id != hobby.Id)
        {
            return BadRequest();
        }

        _context.Entry(hobby).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!HobbyExists(id))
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

    // POST: api/Hobby
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Hobby>> PostHobby(Hobby hobby)
    {
        _context.Hobbies.Add(hobby);
        await _context.SaveChangesAsync();

        return Ok(hobby);
    }

    // DELETE: api/Hobby/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHobby(int? id)
    {
        var hobby = await _context.Hobbies.FindAsync(id);
        if (hobby == null)
        {
            return NotFound();
        }

        _context.Hobbies.Remove(hobby);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool HobbyExists(int? id)
    {
        return _context.Hobbies.Any(e => e.Id == id);
    }
}
