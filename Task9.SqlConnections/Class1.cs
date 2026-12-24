using System;
using System.Collections.Generic;
using System.Text;

namespace les9
{
    internal class Customers
    {
        public short Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? PersonalID { get; set; }
        public string? Phone { get; set; }
        public string? Mail { get; set; }
        public string? Address { get; set; }
    }
}
