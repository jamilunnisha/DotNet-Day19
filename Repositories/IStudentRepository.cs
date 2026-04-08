using Day19Api.Models;
namespace Day19Api.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
        Student Add(Student student);
        bool Delete(int id);
    }
}