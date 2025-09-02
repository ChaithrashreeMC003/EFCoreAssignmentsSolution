using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment6_CurrectManytomany.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        // Navigation property for Many-to-Many
        public List<Student> Students { get; set; } = new List<Student>();
    }

}
