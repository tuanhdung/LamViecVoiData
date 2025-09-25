using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LamViecVoiData.Models
{
    public enum Gender { Male = 0, Female = 1, Other = 2 }
    public enum EmployeeStatus { Inactive = 0, Active = 1 }

    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        public Gender Gender { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        public EmployeeStatus Status { get; set; }
    }
}
