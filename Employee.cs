using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2._2pt1
{
    internal class Employee
    {
        // Private fields (data is protected from direct access)
        private int employeeId;
        private string firstName;
        private string lastName;
        private decimal salary;

        // Public properties (safe access to private fields)
        public int EmployeeId
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value >= 0)
                    salary = value;
            }
        }

        // Full name helper
        public string FullName
        {
            get { return $"{FirstName} {LastName}"; }
        }

        // Base method (can be overridden by child classes)
        public virtual string GetRole()
        {
            return "Employee";
        }
    }
}


