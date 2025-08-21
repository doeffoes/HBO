using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ITM.Dtos
{
    public class PatientDto
    {
        public int BSN { get; set; } = 0;
        public string Allergies { get; set; } = string.Empty;
        public int Height { get; set; }
        public UserDto? User { get; set; }

    }
}