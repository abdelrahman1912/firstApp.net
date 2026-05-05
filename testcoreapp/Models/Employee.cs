using System.ComponentModel.DataAnnotations;

namespace testcoreapp.Models
{
    public class Employee
    {
        [Key]
        public int empId { get; set; }

        [Required]
        public string empName { get; set; }

        [Required]
        public string empphone { get; set; }

        public string empEmail { get; set; }

        public string empsalary { get; set; }

        public string empage { get; set; }
    }
}