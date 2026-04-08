using System.ComponentModel.DataAnnotations;
namespace Day19Api.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Range(1, 100)]
        public int Age { get; set; }
    }
}