using System.Collections.Generic; 

namespace HRManagement.BLL
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AccountNumber { get; set; } 
        public decimal Salary { get; set; }
        public Department Department { get; set; } 
        public Position Position { get; set; }
        
        public int WorkExperienceYears { get; set; } 
        public List<Project> Projects { get; set; }

        public Employee()
        {
            Projects = new List<Project>();
        }

        public override string ToString()
        {
            string departmentName = Department?.Name ?? "N/A";
            string positionName = Position?.Name ?? "N/A";
            
            return $"ID: {Id}, ПІБ: {LastName} {FirstName}, Посада: {positionName}, Підрозділ: {departmentName}, З/П: {Salary:C}";
        }
    }
}