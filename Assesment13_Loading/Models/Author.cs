using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment13_Loading.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Virtual for Lazy Loading
        public virtual List<Book> Books { get; set; } = new List<Book>();
    }
}
