using System;
using System.Collections.Generic;
using System.Text;

namespace InfosoftOJTAssessment.Models
{
    public class Rental
    {
        public int RentalID { get; set; }

        public int CustomerID { get; set; }
        public Customer Customer { get; set; }

        public int VideoID { get; set; }
        public Video Video { get; set; }

        public DateTime DateRented { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? DateReturned { get; set; }

        public string Status { get; set; } // RENTED / RETURNED
    }
}
