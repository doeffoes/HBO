using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ITM.Dtos
{
    public class ReviewsDto
    {
        [Required]
        public string firstname { get; set; } = string.Empty;

        [Required]
        public int rating { get; set; }

        [Required]
        public string? message { get; set; }

        [Required]
        public DateTime date { get; set; }
    }
}