using System;
using System.Collections;


 public class Employee
{
    public string EmployeeName { get; set; }
    public int EmployeeID { get; set; }
    public double Salary { get; set; }

    public Employee(string name, int id, double salary)
    {
        EmployeeName = name;
        EmployeeID = id;
        Salary = salary;

    }
}

public class EmployeeDAL
{
    private ArrayList employeeList = new ArrayList();

    public bool AddEmployee(Employee e)
    {
        if (e == null)
        {
            return false;
        }
        employeeList.Add(e);
        return true;
    }
    public bool DeleteEmployee(int id)
    {
        foreach (Employee e in employeeList)
        {
            if (e.EmployeeID == id)
            {
                employeeList.Remove(e);
                return true;
            }
        }
        return false;
    }
    public string SearchEmployee(int id)
    {
        foreach (Employee e in employeeList)
        {
            if (e.EmployeeID == id)
            {
                return e.EmployeeName;
            }
        }
        return null;
    }
    public Employee[] GetAllEmployeesListAll()
    {
        Employee[] empArray = new Employee[employeeList.Count];
        employeeList.CopyTo(empArray);
        return empArray;
    }
}



public class Program
{
    public static void Main(string[] args)
    {
        EmployeeDAL dal = new EmployeeDAL();
        dal.AddEmployee(new Employee("Abi", 101, 50000));
        dal.AddEmployee(new Employee("Arun", 102, 60000));
        dal.AddEmployee(new Employee("Asha", 103, 70000));
        dal.AddEmployee(new Employee("Akash", 104, 80000));
        Console.WriteLine("SearchEmployee :"  + dal.SearchEmployee(102));
        Console.WriteLine("DeleteEmployee :" + dal.DeleteEmployee(101));

       


        foreach (Employee e in dal.GetAllEmployeesListAll())
        {
            Console.WriteLine($"{e.EmployeeID} - {e.EmployeeName} - {e.Salary}");
        }

    }
}





