abstract class Employee
{
    public string	EmployeeId{get; set;}
    public string	Name{get; set;}
    public string	Department{get; set;}
    public double	Salary{get; set;}

    public abstract double CalculateSalary();
}


class FullTimeEmployee : Employee
{
    public override double CalculateSalary()
    {
        throw new NotImplementedException();
    }
}
class PartTimeEmployee : Employee
{
    public override double CalculateSalary()
    {
        throw new NotImplementedException();
    }
}

public class InvalidSalaryException : Exception
{
    public InvalidSalaryException(string Message) : base (Message){}
}

class EmployeeUtility
{
    private List<Employee> _employees;
    public EmployeeUtility(List<Employee> employees)
    {
        _employees = employees;
    }
    public Employee GetHighestPaidEmployee()
    {
        if(_employees.Count == 0)
        {
            return null;
        }

        Employee highestPaid = _employees[0];
        foreach(var emp in _employees)
        {
            if(emp.Salary > highestPaid.Salary)
            {
                highestPaid.Salary = emp.Salary;
            }
        }
        return highestPaid;

    }

    public double GetAverageSalary()
    {
        double avgSal = 0;
        double SumSal = 0;

        foreach(var emp in _employees)
        {
            SumSal += emp.Salary;
        }

        avgSal = SumSal / _employees.Count;
        return avgSal;
    }

    public Dictionary<string, int> GetDepartmentWiseCount()
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        foreach (var e in _employees)
        {
            if (counts.ContainsKey(e.Department))
                counts[e.Department]++;
            else
                counts[e.Department] = 1;
        }
        return counts;
    }

}

class Program
{
    public static List<Employee> employeeDetails = new List<Employee>();
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter the number of Employes: ");
            int NoOfEmp = int.Parse(Console.ReadLine());

            for(int i = 0; i<NoOfEmp; i++)
            {
                Console.WriteLine("Enter EmployeeId: ");
                string EmpId = Console.ReadLine();
                            
                Console.WriteLine("Enter EmployeeName: ");
                string EmpName = Console.ReadLine();

                Console.WriteLine("Enter the Department which the employee belong ");
                string EmpDep = Console.ReadLine();

                Console.WriteLine("Enter teh employee's salary: ");
                double EmpSal = Double.Parse(Console.ReadLine());

                if(EmpSal < 0) throw new InvalidSalaryException("Invelid Salary");

                employeeDetails.Add(new FullTimeEmployee{EmployeeId = EmpId, Name = EmpName, Department = EmpDep, Salary = EmpSal});
                
            }

            EmployeeUtility utility = new EmployeeUtility(employeeDetails);

            var highest = utility.GetHighestPaidEmployee();
            Console.WriteLine($"\nHighest Paid Employee: {highest?.Name} {highest?.Salary}");

            Console.WriteLine($"Average Salary: {utility.GetAverageSalary()}");

            Console.WriteLine("Department Wise Count:");
            foreach (var entry in utility.GetDepartmentWiseCount())
            {
                Console.WriteLine($"{entry.Key} {entry.Value}");
            }

        }
        catch(InvalidSalaryException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }   
        }
    

}