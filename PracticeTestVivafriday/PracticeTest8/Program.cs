using System;
using System.Collections.Generic;
using System.Linq;

public class InvalidEnrollmentException : Exception
{
    public InvalidEnrollmentException(string message):base(message){}
}
class Course
{
    public string	CourseId{get; set;}
    public string	CourseName{get; set;}
    public double	Fee{get; set;}
    public int	EnrolledStudents{get; set;}

    public double Revenue => Fee * EnrolledStudents;
}

class CourseUtility
{
    private List<Course> _courses;

    public CourseUtility(List<Course> courses)
    {
        _courses = courses;
    }

    public Course GetHighestRevenueCourse()
    {
        return _courses.OrderByDescending(c => c.Revenue).FirstOrDefault();
    }
    public double GetTotalRevenue()
    {
        return _courses.Sum(c => c.Revenue);
    }
    public List<Course> GetCoursesWithLowEnrollment(int threshold)
    {
        return _courses.Where(c => c.EnrolledStudents < threshold).ToList();
    }


}