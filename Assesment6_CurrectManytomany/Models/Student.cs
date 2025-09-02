using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment6_CurrectManytomany.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property for Many-to-Many
        public List<Course> Courses { get; set; } = new List<Course>();
    }

}
