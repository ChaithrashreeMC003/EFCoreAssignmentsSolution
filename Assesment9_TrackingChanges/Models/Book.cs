using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment9_TrackingChanges.Models
{
    public class Book
    {
        public int Id { get; set; }         // Primary key
        public string Title { get; set; }   // Required
        public string Author { get; set; }  // Optional
        public decimal Price { get; set; }  // Decimal
    }
}
