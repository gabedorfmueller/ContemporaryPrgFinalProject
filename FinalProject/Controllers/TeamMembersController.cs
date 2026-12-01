using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

[Route("api/[controller]")]
[ApiController]
public class TeamMembersController : ControllerBase
{
    private readonly AppDbContext _context;
    public TeamMembersController(AppDbContext context)
    {
        _context = context;
    }

    

    // GET: api/TeamMember/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int? id)
    {

        if (id == null || id == 0)
            return Ok(await _context.TeamMembers.Take(5).ToListAsync());

        var item = await _context.TeamMembers.FindAsync(id);
        return item == null ? NotFound() : Ok(item);

    }

    // PUT: api/TeamMember/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTeamMember(int? id, TeamMember teammember)
    {
        if (id != teammember.Id)
        {
            return BadRequest();
        }

        _context.Entry(teammember).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TeamMemberExists(id))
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

    // POST: api/TeamMember
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<TeamMember>> PostTeamMember(TeamMember teammember)
    {
        _context.TeamMembers.Add(teammember);
        await _context.SaveChangesAsync();

        return Ok(teammember);
    }

    // DELETE: api/TeamMember/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeamMember(int? id)
    {
        var teammember = await _context.TeamMembers.FindAsync(id);
        if (teammember == null)
        {
            return NotFound();
        }

        _context.TeamMembers.Remove(teammember);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TeamMemberExists(int? id)
    {
        return _context.TeamMembers.Any(e => e.Id == id);
    }
}
