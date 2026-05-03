using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.AdoptionRequest
{
    public class CreateAdoptionRequestDto
    {
        public int PetId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
