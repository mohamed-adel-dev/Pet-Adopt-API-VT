using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetAdopt.BLL.DTOs.Review;
using PetAdopt.BLL.Services.Interfaces;
using System.Security.Claims;

namespace PetAdopt.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET api/reviews/pet/5
        [HttpGet("pet/{petId}")]
        public async Task<IActionResult> GetByPet(int petId)
        {
            var result = await _reviewService.GetByPetAsync(petId);
            return Ok(result);
        }

        // POST api/reviews
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            var userId = GetUserId(); 

            var result = await _reviewService.CreateAsync(dto, userId);

            if (result == null)
                return BadRequest(new { message = "Already reviewed this pet." });

            return Ok(result);
        }
    }
}
