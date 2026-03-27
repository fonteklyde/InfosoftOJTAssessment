using System;
using System.Collections.Generic;
using System.Text;

namespace InfosoftOJTAssessment.Models
{
    public class Video
    {
        public int VideoID { get; set; }
        public string Title { get; set; }
        public string Category { get; set; } // VCD / DVD
        public decimal RentalPrice { get; set; }
        public int MaxDays { get; set; }
        public int Quantity { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<Rental> Rentals { get; set; }
    }
}
