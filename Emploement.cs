using System;
using System.Collections.Generic;
using System.Globalization;

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public string Email { get; set; }

    public Employee(string fullName, string position, decimal salary, string email)
    {
        FullName = fullName;
        Position = position;
        Salary = salary;
        Email = email;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Name: {FullName}");
        Console.WriteLine($"Position: {Position}");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine("--------------------------------");
    }
}

class Program
{
    static List<Employee> employees = new List<Employee>()
    {
        new Employee("John Smith", "Manager", 3500, "john@gmail.com"),
        new Employee("Alice Brown", "Developer", 4200, "alice@gmail.com"),
        new Employee("Michael Wilson", "Designer", 2800, "michael@gmail.com"),
        new Employee("Emily Davis", "Accountant", 3100, "emily@gmail.com"),
        new Employee("James Miller", "Developer", 4500, "james@gmail.com"),
        new Employee("Sarah Taylor", "HR Manager", 3300, "sarah@gmail.com"),
        new Employee("David Anderson", "Tester", 2900, "david@gmail.com"),
        new Employee("Olivia Thomas", "Designer", 3000, "olivia@gmail.com"),
        new Employee("Daniel White", "Administrator", 2700, "daniel@gmail.com"),
        new Employee("Sophia Martin", "Manager", 3800, "sophia@gmail.com")
    };

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n========== EMPLOYEE MANAGEMENT ==========");
            Console.WriteLine("1. Show all employees");
            Console.WriteLine("2. Add employee");
            Console.WriteLine("3. Delete employee");
            Console.WriteLine("4. Edit employee");
            Console.WriteLine("5. Search employees");
            Console.WriteLine("6. Sort employees");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllEmployees();
                    break;

                case "2":
                    AddEmployee();
                    break;

                case "3":
                    DeleteEmployee();
                    break;

                case "4":
                    EditEmployee();
                    break;

                case "5":
                    SearchEmployees();
                    break;

                case "6":
                    SortEmployees();
                    break;

                case "0":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }
    }

    static void ShowAllEmployees()
    {
        Console.WriteLine("\n========== EMPLOYEE LIST ==========");

        if (employees.Count == 0)
        {
            Console.WriteLine("There are no employees.");
            return;
        }

        for (int i = 0; i < employees.Count; i++)
        {
            Console.WriteLine($"\nEmployee #{i + 1}");
            employees[i].ShowInfo();
        }

        Console.WriteLine($"Total employees: {employees.Count}");
    }

    static void AddEmployee()
    {
        Console.WriteLine("\n========== ADD EMPLOYEE ==========");

        Console.Write("Enter full name: ");
        string name = Console.ReadLine();

        Console.Write("Enter position: ");
        string position = Console.ReadLine();

        Console.Write("Enter salary: ");
        decimal salary;

        if (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'),
            NumberStyles.Number, CultureInfo.InvariantCulture, out salary)
            || salary < 0)
        {
            Console.WriteLine("Invalid salary!");
            return;
        }

        Console.Write("Enter email: ");
        string email = Console.ReadLine();

        employees.Add(new Employee(name, position, salary, email));

        Console.WriteLine("Employee added successfully!");
    }

    // Delete employee
    static void DeleteEmployee()
    {
        ShowAllEmployees();

        if (employees.Count == 0)
            return;

        Console.Write("Enter employee number to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int index) ||
            index < 1 || index > employees.Count)
        {
            Console.WriteLine("Invalid employee number!");
            return;
        }

        employees.RemoveAt(index - 1);

        Console.WriteLine("Employee deleted successfully!");
    }

    // Edit employee
    static void EditEmployee()
    {
        ShowAllEmployees();

        if (employees.Count == 0)
            return;

        Console.Write("Enter employee number to edit: ");

        if (!int.TryParse(Console.ReadLine(), out int index) ||
            index < 1 || index > employees.Count)
        {
            Console.WriteLine("Invalid employee number!");
            return;
        }

        Employee employee = employees[index - 1];

        Console.WriteLine("\nPress Enter to keep the current value.");

        Console.Write($"Full name ({employee.FullName}): ");
        string name = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
            employee.FullName = name;

        Console.Write($"Position ({employee.Position}): ");
        string position = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(position))
            employee.Position = position;

        Console.Write($"Salary ({employee.Salary}): ");
        string salaryInput = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(salaryInput))
        {
            if (decimal.TryParse(salaryInput.Replace(',', '.'),
                NumberStyles.Number, CultureInfo.InvariantCulture,
                out decimal salary) && salary >= 0)
            {
                employee.Salary = salary;
            }
            else
            {
                Console.WriteLine("Invalid salary. Previous value kept");
            }
        }

        Console.Write($"Email ({employee.Email}): ");
        string email = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(email))
            employee.Email = email;

        Console.WriteLine("Employee information updated!");
    }

    // Search employees
    static void SearchEmployees()
    {
        Console.WriteLine("\n========== SEARCH EMPLOYEES ==========");
        Console.WriteLine("1. Search by name");
        Console.WriteLine("2. Search by position");
        Console.WriteLine("3. Search by salary");
        Console.WriteLine("4. Search by email");
        Console.Write("Choose a search parameter: ");

        string choice = Console.ReadLine();

        List<Employee> results = new List<Employee>();

        switch (choice)
        {
            case "1":
                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                results = employees.FindAll(e =>
                    e.FullName.Contains(name,
                    StringComparison.OrdinalIgnoreCase));
                break;

            case "2":
                Console.Write("Enter position: ");
                string position = Console.ReadLine();

                results = employees.FindAll(e =>
                    e.Position.Contains(position,
                    StringComparison.OrdinalIgnoreCase));
                break;

            case "3":
                Console.Write("Enter salary: ");

                if (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'),
                    NumberStyles.Number, CultureInfo.InvariantCulture,
                    out decimal salary))
                {
                    Console.WriteLine("Invalid salary!");
                    return;
                }

                results = employees.FindAll(e => e.Salary == salary);
                break;

            case "4":
                Console.Write("Enter email: ");
                string email = Console.ReadLine();

                results = employees.FindAll(e =>
                    e.Email.Contains(email,
                    StringComparison.OrdinalIgnoreCase));
                break;

            default:
                Console.WriteLine("Invalid search option!");
                return;
        }

        Console.WriteLine("\n========== SEARCH RESULTS ==========");

        if (results.Count == 0)
        {
            Console.WriteLine("No employees found");
            return;
        }

        foreach (Employee employee in results)
        {
            employee.ShowInfo();
        }

        Console.WriteLine($"Found employees: {results.Count}");
    }

    // Sort employees
    static void SortEmployees()
    {
        Console.WriteLine("\n========== SORT EMPLOYEES ==========");
        Console.WriteLine("1. Sort by name");
        Console.WriteLine("2. Sort by position");
        Console.WriteLine("3. Sort by salary (ascending)");
        Console.WriteLine("4. Sort by salary (descending)");
        Console.Write("Choose a sorting parameter: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                employees.Sort((a, b) =>
                    string.Compare(a.FullName, b.FullName,
                    StringComparison.OrdinalIgnoreCase));
                break;

            case "2":
                employees.Sort((a, b) =>
                    string.Compare(a.Position, b.Position,
                    StringComparison.OrdinalIgnoreCase));
                break;

            case "3":
                employees.Sort((a, b) =>
                    a.Salary.CompareTo(b.Salary));
                break;

            case "4":
                employees.Sort((a, b) =>
                    b.Salary.CompareTo(a.Salary));
                break;

            default:
                Console.WriteLine("Invalid sorting option!");
                return;
        }

        Console.WriteLine("Employees sorted successfully!");
        ShowAllEmployees();
    }
}
