using System;
using System.Collections.Generic;
using System.Text;

namespace Session4_Maui.Models
{
    public class Address
    {
        public int Id { get; set; }

        public string Label { get; set; } = null!;

        public string Address1 { get; set; } = null!;

        public int UserId { get; set; }

        public bool Preffered { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
