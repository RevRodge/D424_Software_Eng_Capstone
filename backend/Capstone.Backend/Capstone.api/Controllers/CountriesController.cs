using Capstone.api.Data;
using Capstone.api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CountriesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CountriesController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /api/countries
        [HttpGet]
        public async Task<ActionResult<List<Country>>> GetAll()
        {
            var countries = await _db.Countries
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(countries);
        }

        // GET: /api/countries/US
        [HttpGet("{code}")]
        public async Task<ActionResult<Country>> GetByCode(string code)
        {
            code = code.Trim().ToUpperInvariant();

            var country = await _db.Countries
                .FirstOrDefaultAsync(c => c.Code == code);

            if (country == null)
                return NotFound();

            return Ok(country);
        }
    }


}

