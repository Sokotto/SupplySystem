using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyAPI.Models.DTOs
{
    internal class AuthResponseDto
    {
        public string Token { get; internal set; }
        public string Username { get; internal set; }
        public string Role { get; internal set; }
        public string FullName { get; internal set; }
    }
}
