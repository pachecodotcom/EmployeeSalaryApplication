using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{

    namespace EmployeeNamespace
    {
        public class PartTimeEmployee : IEmployee
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Department { get; set; }
            public string JobTitle { get; set; }
            public double BasicSalary { get; set; }

            public PartTimeEmployee(string fname, string lname, string dept, string job)
            {
                FirstName = fname;
                LastName = lname;
                Department = dept;
                JobTitle = job;
            }

            public void computeSalary(int hoursWorked, double ratePerHour)
            {
                BasicSalary = hoursWorked * ratePerHour;
            }
        }
    }
}
