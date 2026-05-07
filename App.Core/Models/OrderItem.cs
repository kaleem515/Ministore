using System;
using System.Collections.Generic;
using System.Text;

namespace App.Core.Models
{
    public class OrderItem
    {
        public String ProductId { get; set; }
        public String ProductName { get; set; }

        public int Quatity {  get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total()
        {
            return UnitPrice * Quatity;
                
        }


    }

}