using Microsoft.AspNetCore.Mvc;
using PetAdopt.BLL.DTOs.AdoptionRequest;
using PetAdopt.BLL.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace PetAdopt.API.Controllers
{
    [Authorize] // 🔥 مهم
    [ApiController]
    [Route("api/[controller]")]
    public class AdoptionRequestsController : ControllerBase
    {
        private readonly IAdoptionRequestService _adoptionService;

        public AdoptionRequestsController(IAdoptionRequestService adoptionService)
        {
            _adoptionService = adoptionService;
        }

        // helper method
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // POST api/adoptionrequests
        [HttpPost]
        [Authorize(Roles = "Adopter")]
        public async Task<IActionResult> Create([FromBody] CreateAdoptionRequestDto dto)
        {
            var adopterId = GetUserId(); 

            var result = await _adoptionService.CreateAsync(dto, adopterId);

            if (result == null)
                return BadRequest(new { message = "Pet not available or request failed." });

            return Ok(result);
        }

        // GET api/adoptionrequests/my
        [HttpGet("my")]
        [Authorize(Roles = "Adopter")]
        public async Task<IActionResult> GetMyRequests()
        {
            var adopterId = GetUserId(); 

            var result = await _adoptionService.GetByAdopterAsync(adopterId);
            return Ok(result);
        }

        // GET api/adoptionrequests/incoming
        [HttpGet("incoming")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> GetIncoming()
        {
            var ownerId = GetUserId();

            var result = await _adoptionService.GetByPetOwnerAsync(ownerId);
            return Ok(result);
        }

        // PUT api/adoptionrequests/5/respond
        [HttpPut("{id}/respond")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> Respond(int id, [FromQuery] string status)
        {
            if (status != "Approved" && status != "Rejected")
                return BadRequest(new { message = "Status must be 'Approved' or 'Rejected'." });

            var ownerId = GetUserId();

            var success = await _adoptionService.RespondAsync(id, status, ownerId);

            if (!success)
                return NotFound(new { message = "Request not found or unauthorized." });

            return Ok(new { message = $"Request {status} successfully." });
        }
    }
}