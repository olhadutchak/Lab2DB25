namespace Lab.DAL;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; }

    public ICollection<Course> Courses { get; set; }
}
