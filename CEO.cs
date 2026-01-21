using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2._2pt1
{
    internal class CEO : Manager
    {
        // CEO-only info
        private string companyName;
        private decimal yearlyBonus;

        public string CompanyName
        {
            get { return companyName; }
            set { companyName = value; }
        }

        public decimal YearlyBonus
        {
            get { return yearlyBonus; }
            set
            {
                if (value >= 0)
                    yearlyBonus = value;
            }
        }

        // Override again: CEO is a specific type of Manager
        public override string GetRole()
        {
            return "CEO";
        }
    }
}