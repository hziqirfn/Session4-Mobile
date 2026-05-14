using System;
using System.Collections.Generic;
using System.Text;

namespace Session4_Maui.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public double Cost { get; set; }
        public string Description { get; set; }
        public bool Seasonal { get; set; }
        public bool Active { get; set; }
        public DateTime IntroducedDate { get; set; }
        public string Ingredients { get; set; }
    }
}
