using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.DTOs.Review
{
    public class CreateReviewDto
    {
        public int PetId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
