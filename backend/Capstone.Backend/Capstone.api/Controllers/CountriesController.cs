using Capstone.api.Data;
using Capstone.api.Dtos;
using Capstone.api.Models;
using Capstone.api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CountriesController : ControllerBase
    {
        private readonly CountryService _service;

        public CountriesController(CountryService service)
        {
            _service = service;
        }

        // GET: /api/countries
        [HttpGet]
        public async Task<ActionResult<List<Country>>> GetAll()
        {
            var countries = await _service.GetAllAsync();
            return Ok(countries);
        }

        // GET: /api/countries/US
        [HttpGet("{code}")]
        public async Task<ActionResult<Country>> GetByCode(string code)
        {
            var country = await _service.GetByCodeAsync(code);

            if (country == null)
                return NotFound();

            return Ok(country);
        }
        // PUT: /api/countres
        [HttpPut("{code}")]
        public async Task<ActionResult<Country>> Update(string code, [FromBody] UpdateCountryRequest request)
        {
            var result = await _service.UpdateAsync(code, request);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(result.Country);
        }
        // DELETE: 
        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            var result = await _service.DeleteAsync(code);

            if (!result.Success)
                return NotFound(result.Error);

            return NoContent();
        }
    }


}

