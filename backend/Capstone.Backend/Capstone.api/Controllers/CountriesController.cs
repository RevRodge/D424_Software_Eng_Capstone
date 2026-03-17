using Capstone.api.Data;
using Capstone.api.Dtos;
using Capstone.api.Models;
using Capstone.api.Services;
using Microsoft.AspNetCore.Authorization;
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

        // Returns full list of countries stored in db
        [HttpGet]
        public async Task<ActionResult<List<Country>>> GetAll()
        {
            var countries = await _service.GetAllAsync();
            return Ok(countries);
        }

        // Returns single country record based on its ISO country code
        [HttpGet("{code}")]
        public async Task<ActionResult<Country>> GetByCode(string code)
        {
            var country = await _service.GetByCodeAsync(code);

            if (country == null)
                return NotFound();

            return Ok(country);
        }
        // updates the readiness score, risk level, status, and notes for an existing country
        //SECURITY:Requires authentication
        [Authorize]
        [HttpPut("{code}")]
        public async Task<ActionResult<Country>> Update(string code, [FromBody] UpdateCountryRequest request)
        {
            var result = await _service.UpdateAsync(code, request);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(result.Country);
        }
        // Deletes a country record from the db if it exists
        //SECURITY:Requires authentication
        [Authorize]
        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            var result = await _service.DeleteAsync(code);

            if (!result.Success)
                return NotFound(result.Error);

            return NoContent();
        }
        // creates a new country record in db after validating input
        //SECURITY:Requires authentication
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Country>> Create([FromBody] CreateCountryRequest request)
        {
            var result = await _service.CreateAsync(request);

            if (!result.Success)
                return BadRequest(result.Error);

            return CreatedAtAction(
                nameof(GetByCode),
                new { code = result.Country!.Code },
                result.Country
            );
        }
    }


}

