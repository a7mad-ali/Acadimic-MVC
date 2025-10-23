using ModelLayer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test.Models
{
    public class Student
    {
        public int id { get; set; }
        [Required(ErrorMessage ="*")]
        public string name { get; set; }
        [Range(16,35,ErrorMessage ="Invalid value for age")]
        public int? age { get; set; }

        [ForeignKey("department")]
        public int? DepId { get; set; }

        public Department department { get; set; }
       // public List<Course> courses { get; set; }

        public override string ToString()
        {
            return$"{id}:{name}:{age}";
        }
    }
}
