using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

[Route("api/[controller]")]
[ApiController]
public class BreakfastFoodsController : ControllerBase
{
    private readonly AppDbContext _context;
    public BreakfastFoodsController(AppDbContext context)
    {
        _context = context;
    }

    
    // GET: api/BreakfastFood/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int? id) 
    {
       
        if (id == null || id ==0)
            return Ok(await _context.BreakfastFoods.Take(5).ToListAsync());

        var item = await _context.BreakfastFoods.FindAsync(id);
        return item == null ? NotFound() : Ok(item);

    }

    // PUT: api/BreakfastFood/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBreakfastFood(int? id, BreakfastFood breakfastfood)
    {
        if (id != breakfastfood.Id)
        {
            return BadRequest();
        }

        _context.Entry(breakfastfood).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BreakfastFoodExists(id))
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

    // POST: api/BreakfastFood
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<BreakfastFood>> PostBreakfastFood(BreakfastFood breakfastfood)
    {
        _context.BreakfastFoods.Add(breakfastfood);
        await _context.SaveChangesAsync();

        return Ok(breakfastfood);
    }

    // DELETE: api/BreakfastFood/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBreakfastFood(int? id)
    {
        var breakfastfood = await _context.BreakfastFoods.FindAsync(id);
        if (breakfastfood == null)
        {
            return NotFound();
        }

        _context.BreakfastFoods.Remove(breakfastfood);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BreakfastFoodExists(int? id)
    {
        return _context.BreakfastFoods.Any(e => e.Id == id);
    }
}
