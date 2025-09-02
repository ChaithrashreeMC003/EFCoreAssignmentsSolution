using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment14_Many_to_Many_Payload.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
