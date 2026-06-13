using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChessOpeningAPI.Data;
using ChessOpeningAPI.models;
using System.Reflection.PortableExecutable;

namespace ChessOpeningAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProfilPemainController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfilPemainController ( ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProfilPemain>>> GetPemains()
        {
            return await _context.Pemains.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<ProfilPemain>> PostPemain(ProfilPemain pemains)
        {
            pemains.Id = Guid.NewGuid();

            await _context.Pemains.AddAsync(pemains);
            await _context.SaveChangesAsync();

            return Ok(new {message = "Data berhasil ditambah"});
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProfilPemain>> GetPemainId(Guid id)
        {
            var dataPemain = _context.Pemains.FirstOrDefaultAsync(p => p.Id == id);

            if (dataPemain == null)
            {
                return NotFound("Data tidak ditemukan");
            }

            return Ok(dataPemain);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ProfilPemain>> HapusPemain(Guid id)
        {
            var dataPemain = await _context.Pemains.FirstOrDefaultAsync(p => p.Id == id);

            if(dataPemain == null)
            {
                return NotFound("Data tidak ada");
            }

            _context.Pemains.Remove(dataPemain);
            await _context.SaveChangesAsync();

            return Ok(new {message ="Data berhasil dihapus"});
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProfilPemain>> EditPemain(Guid id, [FromBody] UpdatePemain Dto)
        {
            var dataPemain = await _context.Pemains.FirstOrDefaultAsync(p => p.Id == id);

            if (dataPemain == null)
            {
                return NotFound("Data tidak ditemukan");
            }

            dataPemain.NamaPemain = Dto.NamaPemain;
            dataPemain.PembukaanPutih = Dto.PembukaanPutih;
            dataPemain.PembukaanHitam = Dto.PembukaanHitam;
            dataPemain.GayaBermain = Dto.GayaBermain;
            dataPemain.FotoPemainURL = Dto.FotoPemainURL;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Data berhasil diubah" });

        }
        
    }
}
