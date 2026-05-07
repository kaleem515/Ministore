using System;
using System.Collections.Generic;
using System.Text;

namespace App.Core.Models
{
    public class Customer
    {
        public String Id { get; set; }

        public String Name { get; set; }

        public String Phone { get; set; }

        public String Email { get; set; }

        public String Address { get; set; }


        public Customer ()
        {
            // sample: 123e4657-e89b-12d3-a456-426614174000
            Id = "C-" + Guid.NewGuid(). ToString("N").Substring(0, 9);
        }




        

    }

}