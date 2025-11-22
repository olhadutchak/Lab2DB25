using MongoDB.Driver;
using Lab.DAL;
using Lab.DAL.Settings;
using Microsoft.Extensions.Options;

namespace Lab.Services;

public class StudentService
{
    private readonly IMongoCollection<Student> _studentsCollection;
    private readonly IMongoCollection<Course> _coursesCollection;
    private readonly IMongoCollection<Teacher> _teachersCollection;

    public StudentService(IOptions<MongoDBSettings> mongoSettings, IMongoClient client)
    {
        var db = client.GetDatabase(mongoSettings.Value.DatabaseName);
        _studentsCollection = db.GetCollection<Student>("Students");
        _coursesCollection = db.GetCollection<Course>("Courses");
        _teachersCollection = db.GetCollection<Teacher>("Teachers");
    }

    public async Task<List<Student>> GetAsync() =>
        await _studentsCollection.Find(_ => true).ToListAsync();

    public async Task<Student> GetByIdAsync(int id) =>
        await _studentsCollection.Find(s => s.StudentId == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Student student) =>
        await _studentsCollection.InsertOneAsync(student);

    public async Task UpdateAsync(int id, Student updated) =>
        await _studentsCollection.ReplaceOneAsync(s => s.StudentId == id, updated);

    public async Task RemoveAsync(int id) =>
        await _studentsCollection.DeleteOneAsync(s => s.StudentId == id);

    public async Task ClearStudentsAsync() =>
        await _studentsCollection.DeleteManyAsync(_ => true);

    // Курси
    public async Task CreateCourseAsync(Course course) =>
        await _coursesCollection.InsertOneAsync(course);

    public async Task ClearCoursesAsync() =>
        await _coursesCollection.DeleteManyAsync(_ => true);

    // Вчителі
    public async Task CreateTeacherAsync(Teacher teacher) =>
        await _teachersCollection.InsertOneAsync(teacher);

    public async Task ClearTeachersAsync() =>
        await _teachersCollection.DeleteManyAsync(_ => true);
}
