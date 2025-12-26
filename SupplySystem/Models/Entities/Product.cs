using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyAPI.Models.Entities
{
    internal class Product
    {
        public object? Name { get; internal set; }
        public object CurrentStock { get; internal set; }
        public object Unit { get; internal set; }
        public object MinStock { get; internal set; }
        public object Id { get; internal set; }
    }
}
