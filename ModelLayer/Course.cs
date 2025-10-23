using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using test.Models;

namespace ModelLayer
{
    public class Course
    {
        public int CourseId { get; set; }
        public String CourseName { get; set; }
        public int CourseHours { get; set; }
        public List<Department> departments { get; set; }
        public List<Student> students { get; set; }
        public override string ToString()
        {
            return $"{CourseId}:{CourseName}:{CourseHours}";
        }
                
    }
}
