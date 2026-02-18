using System;
using System.Collections.Generic;

class Program
{
    public static List<Patient> patientDetails = new List<Patient>();

    static void Main()
    {
        try
        {
            Console.WriteLine("Enter the number patients");
            int NOOFPat = int.Parse(Console.ReadLine());

            for(int i =0; i<NOOFPat; i++)
            {
                
            }
        }
        catch
        {
            
        }
    }


}
class Patient
{
    public string	PatientId{get;set;}                 
    public string	Name{get;set;}
    public int	Age{get;set;}
    public string	Disease{get;set;}
    public double	TreatmentCost{get;set;}
    public bool	IsCritical{get;set;}
}

public class InvalidTreatmentCostException : Exception
{
    public InvalidTreatmentCostException(string message): base(message){}
}

class HospitalUtility
{
    private List<Patient> _patient;

    public HospitalUtility(List<Patient> patient)
    {
        _patient = patient;
    }
    public List<Patient> GetCriticalPatients()
    {
        return _patient.Where(e => e.IsCritical == true).ToList();
    }
    public double GetTotalTreatmentCost()
    {
        return _patient.Sum(e => e.TreatmentCost);
    }
    public Dictionary<string, int> GetDiseaseWiseCount()
    {
        return _patient.GroupBy(e => e.Disease)
                        .ToDictionary(g => g.Key, g =>g.Count());
    }


}