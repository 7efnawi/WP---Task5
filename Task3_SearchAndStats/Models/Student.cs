namespace Task3_SearchAndStats.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Major { get; set; } = string.Empty;
        public int Age { get; set; }
        public int? CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
    }
}
