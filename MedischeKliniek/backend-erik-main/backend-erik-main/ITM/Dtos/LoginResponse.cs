using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using ITM.Dtos;

namespace ITM.Dtos.Response
{
    public class LoginResponse
    {
        public string? Message { get; set; }
        public NewUserDtos? User { get; set; }
    }
}