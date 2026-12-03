using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee 
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Fulll Name")]
        public string FullName { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(1,10000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnual()
        {
            if (Salary < 0)
            {
                throw new ArgumentException ("Salary cannot be negative");
            }
            return Salary * 0.10m;
        }

    }

}