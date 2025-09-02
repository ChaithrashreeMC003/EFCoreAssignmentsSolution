using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment8_Notracking.Models
{
    public class Product
    {
        public int Id { get; set; }           // Primary Key
        public string Name { get; set; }      // Required
        public decimal Price { get; set; }    // Price
    }
}
