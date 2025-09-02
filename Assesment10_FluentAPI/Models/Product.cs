using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment10_FluentAPI.Models
{
    public class Product
    {
        public int Id { get; set; }          // Primary key
        public string Name { get; set; }     // Required, indexed
        public decimal Price { get; set; }
    }
}
