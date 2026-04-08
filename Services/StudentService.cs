using Day19Api.Models;
using Day19Api.Repositories;
namespace Day19Api.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }
        public List<Student> GetAll()
        {
            return _repo.GetAll();
        }
        public Student Add(Student student)
        {
            return _repo.Add(student);
        }
        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }
    }
}