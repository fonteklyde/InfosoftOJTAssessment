using System;
using System.Collections.Generic;
using System.Text;

namespace InfosoftOJTAssessment.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }

        public ICollection<Rental> Rentals { get; set; }
    }
}
