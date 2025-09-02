using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment12_Gruoping.Models
{
    public class Order
    {
        public int Id { get; set; } // Primary key
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
