using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetAdopt.BLL.Services.Interfaces;
using System.Security.Claims;

namespace PetAdopt.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET api/favorites
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyFavorites()
        {
            var userId = GetUserId(); 

            var result = await _favoriteService.GetUserFavoritesAsync(userId);
            return Ok(result);
        }

        // POST api/favorites/5
        [HttpPost("{petId}")]
        [Authorize]
        public async Task<IActionResult> Add(int petId)
        {
            var userId = GetUserId(); 

            var result = await _favoriteService.AddAsync(userId, petId);

            if (result == null)
                return BadRequest(new { message = "Already in favorites or pet not found." });

            return Ok(result);
        }

        // DELETE api/favorites/5
        [HttpDelete("{petId}")]
        [Authorize]
        public async Task<IActionResult> Remove(int petId)
        {
            var userId = GetUserId(); 

            var success = await _favoriteService.RemoveAsync(userId, petId);

            if (!success)
                return NotFound(new { message = "Favorite not found." });

            return NoContent();
        }
    }
}
