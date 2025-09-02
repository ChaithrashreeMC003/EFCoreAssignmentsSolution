using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment3_BookNew.Models
{
    public class Book
    {
        [Key] // Primary key
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        public string Author { get; set; }

        [Range(1, 10000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }
}
