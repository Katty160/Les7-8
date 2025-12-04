using Les7_8.Models;

namespace Les7_8.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student? GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
        double CalculateAverageGrade(List<int> grades);
    }
}
