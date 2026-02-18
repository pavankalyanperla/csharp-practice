using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    public static List<Student> studentDetails = new List<Student>();


}
class Student
{ 
    public string	Name{get; set;}
    public List<int>	Marks{get; set;} = new List<int>();
    public double CalcAvg()
    {
        if (Marks == null || Marks.Count == 0)
            throw new InvalidMarksException("Marks list cannot be empty for " + Name);
        
        return Marks.Average();
    }
}
public class InvalidMarksException : Exception
{
    public InvalidMarksException(string message):base(message){}
}

class StudentUtility
{
    private List<Student> _students;
    public StudentUtility(List<Student> students)
    {
        _students = students;
    }
    public Dictionary<string, double> GetAveragePerStudent()
    {
        return _students.ToDictionary(e => e.Name, a => a.CalcAvg());
    }
    public Student GetTopPerformer()
    {
        return _students.OrderByDescending(s => s.CalcAvg())
                        .FirstOrDefault();
    }
    public List<Student> GetFailingStudents(double passMark)
    {
        return _students.Where(s => s.CalcAvg() < passMark).ToList();
    }
    public double GetOverallAverage()
    {
        return _students.SelectMany(s => s.Marks).Average();
    }

}