using Les7_8.Interfaces;
using Les7_8.Models;

namespace Les7_8.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly List<Student> _students = new()
        {
            new Student { Id = 1, FirstName = "John", LastName = "Doe", Grades = new List<int> { 85, 90, 78 } },
            new Student { Id = 2, FirstName = "Jane", LastName = "Smith", Grades = new List<int> { 92, 88, 95 } },
        };

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public void Add(Student student)
        {
            student.Id = _students.Max(s => s.Id) + 1;
            _students.Add(student);
        }
        public void Update(Student updated)
        {
            var student = GetById(updated.Id);
            if (student == null) return;

            student.FirstName = updated.FirstName;
            student.LastName = updated.LastName;
            student.Grades = updated.Grades;
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if (student != null)
            {
                _students.Remove(student);
            }
        }

    }
}
