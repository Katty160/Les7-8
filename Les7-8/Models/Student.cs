namespace Les7_8.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<int> Grades { get; set; } = new();
        
    }
}
