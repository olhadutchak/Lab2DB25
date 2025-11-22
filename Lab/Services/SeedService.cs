using Lab.DAL;

namespace Lab.Services;

public class SeedService
{
    private readonly LabDbContext _context;

    public SeedService(LabDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
       
        if (!_context.Teachers.Any())
        {
            var teachers = new List<Teacher>
            {
                new Teacher { FullName = "John Smith" },
                new Teacher { FullName = "Mary Johnson" }
            };
            _context.Teachers.AddRange(teachers);
            await _context.SaveChangesAsync(); 
        }
        if (!_context.Courses.Any())
        {
            var courses = new List<Course>
            {
                new Course { Name = "Mathematics", TeacherId = _context.Teachers.First().Id },
                new Course { Name = "Physics", TeacherId = _context.Teachers.Skip(1).First().Id }
            };

            _context.Courses.AddRange(courses);
            await _context.SaveChangesAsync();
        }
        if (!_context.Students.Any())
        {
            var students = new List<Student>
    {
        new Student { FirstName = "Anna", LastName = "Ivanova", Email = "anna.ivanova@example.com" },
        new Student { FirstName = "Oleh", LastName = "Petrenko", Email = "oleh.petrenko@example.com" }
    };
            _context.Students.AddRange(students);
            await _context.SaveChangesAsync();
        }

        if (!_context.StudentCourses.Any())
        {
            var studentCourses = new List<StudentCourse>
            {
                new StudentCourse { StudentId = _context.Students.First().StudentId, CourseId = _context.Courses.First().Id },
                new StudentCourse { StudentId = _context.Students.Skip(1).First().StudentId, CourseId = _context.Courses.Skip(1).First().Id }
            };

            _context.StudentCourses.AddRange(studentCourses);
            await _context.SaveChangesAsync();
        }
    }
}
