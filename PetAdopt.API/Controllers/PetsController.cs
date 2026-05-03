using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetAdopt.BLL.DTOs.Pet;
using PetAdopt.BLL.Services.Interfaces;
using System.Security.Claims;

namespace PetAdopt.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetsController : ControllerBase
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET api/pets
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pets = await _petService.GetAllAvailableAsync();
            return Ok(pets);
        }

        // GET api/pets/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pet = await _petService.GetByIdAsync(id);

            if (pet == null)
                return NotFound(new { message = "Pet not found." });

            return Ok(pet);
        }

        // POST api/pets
        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> Create([FromBody] CreatePetDto dto)
        {
            var ownerId = GetUserId();

            var result = await _petService.CreateAsync(dto, ownerId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT api/pets/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePetDto dto)
        {
            var requestingUserId = GetUserId();

            var result = await _petService.UpdateAsync(id, dto, requestingUserId);

            if (result == null)
                return NotFound(new { message = "Pet not found or unauthorized." });

            return Ok(result);
        }

        // DELETE api/pets/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var requestingUserId = GetUserId();

            var success = await _petService.DeleteAsync(id, requestingUserId);

            if (!success)
                return NotFound(new { message = "Pet not found or unauthorized." });

            return NoContent();
        }
    }
}
