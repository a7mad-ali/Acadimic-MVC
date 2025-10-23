using ModelLayer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test.Models
{
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]

        public int DepId { get; set; }
        public string DepName { get; set; }
        public int? capacity { get; set; }
        public bool Status { get; set; } = true;
        public List<Student> students { get; set; } = new List<Student>();
        public List<Course> courses { get; set; }
        public override string ToString()
        {
            return $"{DepId}:{DepName}";
        }
    }
}
