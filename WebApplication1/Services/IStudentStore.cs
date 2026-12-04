using WebApplication1.Models;

namespace WebApplication1.Services;

public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
