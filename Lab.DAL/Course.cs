using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Lab.DAL;

public class Course
{
    public int Id { get; set; }

    public string Name { get; set; }
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; }
}
