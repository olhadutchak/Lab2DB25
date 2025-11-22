using System.Transactions;
using Lab.DAL;
using Lab.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class UpdateService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public UpdateService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var mongoService = scope.ServiceProvider.GetRequiredService<StudentService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<LabDbContext>();

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        try
        {
            // Очистка
            await mongoService.ClearStudentsAsync();
            await mongoService.ClearCoursesAsync();
            await mongoService.ClearTeachersAsync();

            // Вчителі
            var teachers = dbContext.Teachers.ToList();
            foreach (var teacher in teachers)
                await mongoService.CreateTeacherAsync(teacher);

            // Курси
            var courses = dbContext.Courses.ToList();
            foreach (var course in courses)
                await mongoService.CreateCourseAsync(course);

            // Студенти з їх курсами
            var students = dbContext.Students.ToList();
            foreach (var student in students)
            {
                var studentCourses = dbContext.StudentCourses
                                              .Where(sc => sc.StudentId == student.StudentId)
                                              .Select(sc => new StudentCourse { CourseId = sc.CourseId })
                                              .ToList();
                student.StudentCourses = studentCourses;
                await mongoService.CreateAsync(student);
            }

            transaction.Complete();
        }
        catch
        {
            throw;
        }
    }


    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
