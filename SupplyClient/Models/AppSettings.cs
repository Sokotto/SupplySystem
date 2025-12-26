using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplySystemClient.Models
{
    internal class AppSettings
    {
        public static object Token { get; internal set; }
        public static CurrentUser CurrentUser { get; internal set; }
    }
}
