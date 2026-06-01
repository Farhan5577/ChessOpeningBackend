using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ChessOpeningAPI.models;
using System.Security.Cryptography.X509Certificates;

namespace ChessOpeningAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PemainController : ControllerBase
    {
        private static List<ProfilPemain> _daftarpemain = new List<ProfilPemain>
        {
        new ProfilPemain
            {
                Id = Guid.NewGuid(),
                NamaPemain = "Magnus Carlsen",
                PembukaanPutih = "Ruy Lopes",
                PembukaanHitam = "Sicilian Defense",
                GayaBermain = "Posisional / Universal",
                FotoPemainURL = ""
            },
        new ProfilPemain
            {
                Id = Guid.NewGuid(),
                NamaPemain = " Hikaru Namaka",
                PembukaanPutih = "King's Indian Attack",
                PembukaanHitam = "King's Indian Defense",
                GayaBermain = "Very Agresif",
                FotoPemainURL = ""
            }
        };

        [HttpGet]
        public IActionResult AmbilSemuaPemain()
        {
            return Ok(_daftarpemain);
        }

        [HttpPost]
        public IActionResult TambahPemain(TambahPemainDto dataBaru)
        {
            if (dataBaru == null || string.IsNullOrEmpty(dataBaru.NamaPemain))
            {
                return BadRequest("Masukan data");
            }

            ProfilPemain pemainbaru = new ProfilPemain
            {
                Id = Guid.NewGuid(),
                NamaPemain = dataBaru.NamaPemain,
                PembukaanPutih = dataBaru.PembukaanPutih,
                PembukaanHitam = dataBaru.PembukaanHitam,
                GayaBermain = dataBaru.GayaBermain,
                FotoPemainURL = dataBaru.FotoPemainURL
            };

            _daftarpemain.Add(pemainbaru);

            return Ok(pemainbaru);
        }
        [HttpGet("{id}")]
        public IActionResult AmbilPemainById (Guid id)
        {
            var ketemupemian = _daftarpemain.FirstOrDefault(p => p.Id == id);

            if (ketemupemian == null)
            {
                return NotFound("Sorry bro gak ada id itu");
            }

            return Ok(ketemupemian);
        }

        [HttpDelete("{id}")]
        public IActionResult HapusPemain(Guid id)
        {
            var ketemupemian = _daftarpemain.FirstOrDefault(p => p.Id == id);

            if (ketemupemian == null)
            {
                return NotFound("Sorry bro gak ada id itu");
            }

            _daftarpemain.Remove(ketemupemian);

            return Ok(ketemupemian);
        }

        [HttpPut("{id}")]
        public IActionResult UbahPemain(Guid id, UpdatePemain dataUpdate)
        {
            var ketemupemain = _daftarpemain.FirstOrDefault(p => p.Id == id);

            if (ketemupemain == null)
            {
                return NotFound("Data yang anda pilih tidak ada");
            }
            ketemupemain.NamaPemain =  dataUpdate.NamaPemain;
            ketemupemain.PembukaanPutih = dataUpdate.PembukaanPutih;
            ketemupemain.PembukaanHitam =  dataUpdate.PembukaanHitam;
            ketemupemain.GayaBermain = dataUpdate.GayaBermain;
            ketemupemain.FotoPemainURL = dataUpdate.FotoPemainURL;

            return Ok(ketemupemain);
        }
    }
}
