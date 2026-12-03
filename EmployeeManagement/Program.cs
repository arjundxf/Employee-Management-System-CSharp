using System.Collections.Generic;
using System;

interface IEmployeeOperations
{
    bool AddEmployee(Employee employee);

    void DisplayEmployee();
    void RemoveEmployee();
}

class Employee
{
    public int EmployeeID { get; set; }
    public string EmployeeName { get; set; }
    public decimal Salary { get; set; }


    public Employee(int employeeID, string employeeName, decimal salary)
    {
        EmployeeID = employeeID;
        EmployeeName = employeeName;
        Salary = salary;
    }
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }


}

class EmployeeManagement : IEmployeeOperations
{
    private List<Employee> employees = new List<Employee>();

    public bool AddEmployee(Employee employee)
    {
        if (employees.Exists(emp => emp.EmployeeID == employee.EmployeeID))
        {
            return false;
        }
        else
        {
            employees.Add(employee);
            return true;
        }

    }
    public void DisplayEmployee()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
        }
        else
        {
            foreach (Employee emp in employees)
            {
                Console.WriteLine($"ID : {emp.EmployeeID}");
                Console.WriteLine($"Name : {emp.EmployeeName}");
                Console.WriteLine($"Salary : {emp.Salary}");
                if (emp is Manager manager)
                {
                    Console.WriteLine($"Department : {manager.Department}");
                }
                else if (emp is Developer developer)
                {
                    Console.WriteLine($"Programming Language : {developer.ProgrammingLanguage}");
                }
                emp.Work();
                Console.WriteLine("----------------------------");
            }

        }

    }
    public void RemoveEmployee()
    {
        int id;
        Console.WriteLine("Enter EMployee ID to remove :");
        bool isIdValid = int.TryParse(Console.ReadLine(), out id);
        if (!isIdValid)
        {
            Console.WriteLine("Invalid Employee ID");
        }
        else
        {
            Employee employeeToRemove = employees.Find(emp => emp.EmployeeID == id);
            if (employeeToRemove != null)
            {
                employees.Remove(employeeToRemove);
                Console.WriteLine("Employee removed successfully");
            }
            else
            {
                Console.WriteLine("Employee not found");
            }

        }


    }

}
class Manager : Employee
{
    public string Department { get; set; }

    public Manager(int employeeID, string employeeName, decimal salary, string department)
    : base(employeeID, employeeName, salary)
    {

        Department = department;
    }
    public override void Work()
    {
        Console.WriteLine("Manager is managing the team");
    }
}
class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(int employeeID, string employeeName, decimal salary, string programmingLanguage)
    : base(employeeID, employeeName, salary)
    {
        ProgrammingLanguage = programmingLanguage;
    }
    public override void Work()
    {
        Console.WriteLine("Developer is writing code");
    }
}
class Program
{
    static void Main()
    {




        EmployeeManagement empManagement = new EmployeeManagement();


        while (true)
        {
            Console.WriteLine("===== EMPLOYEE MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Display Employees");
            Console.WriteLine("3. Remove Employee");
            Console.WriteLine("4. Exit");
            int choice;
            Console.WriteLine(" Enter your Choice: ");
            bool isChoiceValid = int.TryParse(Console.ReadLine(), out choice);

            if (!isChoiceValid)
            {
                Console.WriteLine("Invalid Input");
            }
            else if (choice == 4)
            {
                Console.WriteLine("Thank you");
                break;
            }
            else
            {

                switch (choice)
                {
                    case 1:

                        Console.WriteLine("Select Employee Type:");
                        Console.WriteLine("1. Regular Employee ");
                        Console.WriteLine("2. Manager ");
                        Console.WriteLine("3. Developer ");
                        int employeeType;
                        bool isTypeValid = int.TryParse(Console.ReadLine(), out employeeType);
                        if (!isTypeValid || employeeType > 3 || employeeType < 1)
                        {
                            Console.WriteLine("Invalid Employee Type");
                        }
                        else
                        {

                            int empID;
                            Console.WriteLine(" Enter the Employee ID : ");
                            bool isempIDValid = int.TryParse(Console.ReadLine(), out empID);


                            Console.WriteLine(" Enter the Employee Name : ");
                            string empName = Console.ReadLine();


                            decimal Esalary;
                            Console.WriteLine(" Enter the Salary : ");
                            bool isSalaryValid = decimal.TryParse(Console.ReadLine(), out Esalary);

                            if (!isSalaryValid || !isempIDValid || string.IsNullOrWhiteSpace(empName) || empID <= 0 || Esalary <= 0)
                            {
                                Console.WriteLine("Invalid employee details. Please try again.");
                            }
                            else
                            {
                                Employee? employee = null;

                                switch (employeeType)
                                {
                                    case 1:
                                        employee = new Employee(empID, empName, Esalary);
                                        break;

                                    case 2:
                                        Console.WriteLine("Enter the Department :");
                                        string department = Console.ReadLine();
                                        if (!string.IsNullOrWhiteSpace(department))
                                        {
                                            employee = new Manager(empID, empName, Esalary, department);
                                        }
                                        else
                                        {
                                            Console.WriteLine("Department cannot be empty");
                                        }
                                        break;

                                    case 3:
                                        Console.WriteLine("Enter the Programing Language :");
                                        string Planguage = Console.ReadLine();
                                        if (!string.IsNullOrWhiteSpace(Planguage))
                                        {
                                            employee = new Developer(empID, empName, Esalary, Planguage);
                                        }
                                        else
                                        {
                                            Console.WriteLine("Programming language cannot be empty");
                                        }
                                        break;
                                }

                                if (employee != null)
                                {
                                    bool isAdded = empManagement.AddEmployee(employee);
                                    if (!isAdded)
                                    {
                                        Console.WriteLine("Employee ID is Already Exist!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Employee Details Created Succussfully");
                                    }

                                }


                            }


                        }
                        break;

                    case 2:
                        empManagement.DisplayEmployee();
                        break;

                    case 3:
                        empManagement.RemoveEmployee();
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;

                }
            }


        }



    }

}

