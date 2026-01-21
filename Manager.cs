using Assignment2._2pt1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2._2pt1
{
    internal class Manager : Employee
    {
        // Extra manager-only info
        private string department;
        private int teamSize;

        public string Department
        {
            get { return department; }
            set { department = value; }
        }

        public int TeamSize
        {
            get { return teamSize; }
            set
            {
                if (value >= 0)
                    teamSize = value;
            }
        }

        // Override: Manager has a different role than a base Employee
        public override string GetRole()
        {
            return "Manager";
        }
    }
}
