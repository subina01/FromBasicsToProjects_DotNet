using static ProjectOops.EmployeeIO;
using static ProjectOops.InputValidator;
using ProjectOops.Services;
using ProjectOops.Interfaces;

IEmployeeService EmployeeService = new EmployeeService();
try
{
    while (true)
    {
        Console.WriteLine("\n*===== Employee Management System =====* " +
            "\n1. Add Full-time Employee " +
            "\n2. Add Part-time Employee" +
            "\n3. Add Contract Employee" +
            "\n4. Show All Employees" +
            "\n5. Exit");
        int choice = ReadInt("Choose an option: ");

        Action action = choice switch
        {
            1 => () =>
            {
                EmployeeService.AddEmployee(CreateFullTimeEmployee());
                Console.WriteLine("Full-time employee added successfully!");
            }
            ,
            2 => () =>
            {
                EmployeeService.AddEmployee(CreatePartTimeEmployee());
                Console.WriteLine("Part-time employee added successfully!");
            }
            ,
            3 => () =>
            {
                EmployeeService.AddEmployee(CreateContractEmployee());
                Console.WriteLine("Contract employee added successfully!");
            }
            ,
            4 => () => ShowAllEmployees(EmployeeService.GetAllEmployees()),
            5 => () => { Console.WriteLine("Exiting Employee Management System. Goodbye!"); Environment.Exit(0); }
            ,
            _ => () => Console.WriteLine("Invalid choice! Please select between 1-5.")
        };

        action();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}