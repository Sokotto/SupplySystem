using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplySystemClient.Models
{
    internal class CurrentUser
    {
        public object Username { get; internal set; }
        public object Role { get; internal set; }
        public object FullName { get; internal set; }
    }
}
