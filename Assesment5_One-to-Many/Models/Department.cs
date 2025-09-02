using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment5_One_to_Many.Models
{
   

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property for One-to-Many
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }

}
