using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyAPI.Models.DTOs
{
    internal class RegisterDto
    {
        public string Username { get; internal set; }
        public object Password { get; internal set; }
        public string Email { get; internal set; }
        public string FullName { get; internal set; }
    }
}
