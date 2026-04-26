using System;
using System.Collections.Generic;
using System.Linq;

public class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public string Email { get; set; }

    public override string ToString()
    {
        return $"Name: {FullName}, Position: {Position}, Salary: {Salary}, Email: {Email}";
    }
}

public class EmployeeManager
{
    private List<Employee> employees = new List<Employee>();

    public void Add(Employee emp) => employees.Add(emp);

    public void Remove(string name) => employees.RemoveAll(e => e.FullName == name);

    public void Update(string name, string newPosition, decimal newSalary)
    {
        var emp = employees.FirstOrDefault(e => e.FullName == name);
        if (emp != null)
        {
            emp.Position = newPosition;
            emp.Salary = newSalary;
        }
    }

    public List<Employee> Search(string query)
    {
        return employees.Where(e => e.FullName.Contains(query) || e.Position.Contains(query)).ToList();
    }

    public void SortByName() => employees = employees.OrderBy(e => e.FullName).ToList();

    public void SortBySalary() => employees = employees.OrderBy(e => e.Salary).ToList();

    public void DisplayAll()
    {
        foreach (var emp in employees) Console.WriteLine(emp);
    }
}

class Program
{
    static void Main()
    {
        EmployeeManager manager = new EmployeeManager();

        Console.WriteLine("--- Adding Employees ---");
        manager.Add(new Employee { FullName = "John Doe", Position = "Developer", Salary = 3000, Email = "john@company.com" });
        manager.Add(new Employee { FullName = "Alice Smith", Position = "Designer", Salary = 2500, Email = "alice@company.com" });
        manager.Add(new Employee { FullName = "Bob Brown", Position = "Manager", Salary = 4000, Email = "bob@company.com" });
        manager.DisplayAll();

        Console.WriteLine("\n--- Searching for 'Alice' ---");
        var found = manager.Search("Alice");
        found.ForEach(e => Console.WriteLine(e));

        Console.WriteLine("\n--- Updating John's salary ---");
        manager.Update("John Doe", "Senior Developer", 5000);
        manager.DisplayAll();

        Console.WriteLine("\n--- Sorting by Salary ---");
        manager.SortBySalary();
        manager.DisplayAll();

        Console.WriteLine("\n--- Removing Bob ---");
        manager.Remove("Bob Brown");
        manager.DisplayAll();
    }
}
