using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyAPI.Models.DTOs
{
    internal class LoginDto
    {
        public string Username { get; internal set; }
        public object Password { get; internal set; }
    }
}
