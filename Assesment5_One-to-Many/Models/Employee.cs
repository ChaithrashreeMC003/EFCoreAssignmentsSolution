using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment5_One_to_Many.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Foreign key
        public int DepartmentId { get; set; }

        // Navigation property
        public Department Department { get; set; }
    }

}
