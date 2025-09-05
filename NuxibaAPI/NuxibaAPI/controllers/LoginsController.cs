using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuxibaAPI.Data;
using NuxibaAPI.Models;

namespace NuxibaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginsController : ControllerBase
    {
        private readonly NuxibaContext _db;
        public LoginsController(NuxibaContext db)
        {
            _db = db;
        }

        // GET: api/logins
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _db.Logins
                                .OrderByDescending(x => x.Fecha)
                                .ToListAsync();
            return Ok(items);
        }

        // POST: api/logins
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Login dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // validar usuario existe
var userExists = await _db.Users.AnyAsync(u => u.User_id == dto.User_id);
            if (!userExists) return BadRequest(new { message = "User_id no existe en ccUsers" });

            // validar fecha
            if (dto.Fecha == default) return BadRequest(new { message = "Fecha inválida" });

            // regla: si es login (1) y ya existe un login sin logout anterior -> bloquear
            if (dto.TipoMov == 1)
            {
                var last = await _db.Logins
                    .Where(l => l.User_id == dto.User_id)
                    .OrderByDescending(l => l.Fecha)
                    .FirstOrDefaultAsync();

                if (last != null && last.TipoMov == 1)
                {
                    return BadRequest(new { message = "Ya existe un login anterior sin logout" });
                }
            }

            _db.Logins.Add(dto);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
        }

        // PUT: api/logins/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Login updated)
        {
            var item = await _db.Logins.FindAsync(id);
            if (item == null) return NotFound();

            item.Extension = updated.Extension;
            item.TipoMov = updated.TipoMov;
            item.Fecha = updated.Fecha;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/logins/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Logins.FindAsync(id);
            if (item == null) return NotFound();

            _db.Logins.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}