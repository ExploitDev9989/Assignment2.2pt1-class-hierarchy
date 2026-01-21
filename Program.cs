namespace Assignment2._2pt1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a regular employee for normal employees but this also feeds CEO and Manager
            Employee emp = new Employee();
            emp.EmployeeId = 101;
            emp.FirstName = "Meatball";
            emp.LastName = "O'plenty";
            emp.Salary = 50000;

            // These are my dogs haha
            // Create a manager that inharits from employee
            Manager mgr = new Manager();
            mgr.EmployeeId = 201;
            mgr.FirstName = "Noodle";
            mgr.LastName = "O'plenty";
            mgr.Salary = 80000;
            mgr.Department = "IT";
            mgr.TeamSize = 6;

            // Create the CEO inharits from employee
            CEO ceo = new CEO();
            ceo.EmployeeId = 1;
            ceo.FirstName = "Sauce";
            ceo.LastName = "O'plenty";
            ceo.Salary = 1500000;
            ceo.Department = "Executive";
            ceo.TeamSize = 50;
            ceo.CompanyName = "Microsoft";
            ceo.YearlyBonus = 50000;

            // Display info
            DisplayEmployee(emp);
            DisplayEmployee(mgr);
            DisplayEmployee(ceo);

            Console.ReadLine(); // Keeps console open
        }

        // Polymorphism in action
        static void DisplayEmployee(Employee person)
        {
            // here is where i will output the information for each employee type 
            Console.WriteLine("=================================");
            Console.WriteLine($"Name: {person.FullName}");
            Console.WriteLine($"Role: {person.GetRole()}");
            Console.WriteLine($"Salary: {person.Salary:C}");

            // checks for extra info
            if (person is Manager manager)
            {
                Console.WriteLine($"Department: {manager.Department}");
                Console.WriteLine($"Team Size: {manager.TeamSize}");
            }

            if (person is CEO chief)
            {
                Console.WriteLine($"Company: {chief.CompanyName}");
                Console.WriteLine($"Yearly Bonus: {chief.YearlyBonus:C}");
            }
        }
    }
}