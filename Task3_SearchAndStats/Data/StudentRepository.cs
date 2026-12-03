using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Task3_SearchAndStats.Models;

namespace Task3_SearchAndStats.Data
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(string? connectionString = null)
        {
            _connectionString = connectionString
                ?? @"Server=.\SQLEXPRESS;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public List<Student> Search(string keyword = "")
        {
            var students = new List<Student>();
            const string sql = @"
                SELECT s.Id, s.Name, s.Major, s.Age, s.CourseId,
                       ISNULL(c.CourseName, 'Unassigned') AS CourseName
                FROM dbo.Students s
                LEFT JOIN dbo.Courses c ON s.CourseId = c.Id
                WHERE s.Name LIKE @Keyword
                   OR s.Major LIKE @Keyword
                   OR ISNULL(c.CourseName, '') LIKE @Keyword
                ORDER BY s.Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new Student
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Major = reader.GetString(2),
                    Age = reader.GetInt32(3),
                    CourseId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    CourseName = reader.GetString(5)
                });
            }

            return students;
        }

        public int GetStudentCount()
        {
            const string sql = "SELECT COUNT(*) FROM dbo.Students;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result is null or DBNull ? 0 : Convert.ToInt32(result);
        }

        public int GetHighestAge()
        {
            const string sql = "SELECT ISNULL(MAX(Age), 0) FROM dbo.Students;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result is null or DBNull ? 0 : Convert.ToInt32(result);
        }

        public List<Course> GetCourses()
        {
            var courses = new List<Course>();
            const string sql = "SELECT Id, CourseCode, CourseName FROM dbo.Courses ORDER BY Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(new Course
                {
                    Id = reader.GetInt32(0),
                    CourseCode = reader.GetString(1),
                    CourseName = reader.GetString(2)
                });
            }

            return courses;
        }

        public int Insert(Student student)
        {
            const string sql = @"
                INSERT INTO dbo.Students (Name, Major, Age, CourseId)
                VALUES (@Name, @Major, @Age, @CourseId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Major", student.Major);
            cmd.Parameters.AddWithValue("@Age", student.Age);
            cmd.Parameters.AddWithValue("@CourseId", (object?)student.CourseId ?? DBNull.Value);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result is int id ? id : Convert.ToInt32(result);
        }

        public bool Update(Student student)
        {
            const string sql = @"
                UPDATE dbo.Students
                SET Name = @Name,
                    Major = @Major,
                    Age = @Age,
                    CourseId = @CourseId
                WHERE Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", student.Id);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Major", student.Major);
            cmd.Parameters.AddWithValue("@Age", student.Age);
            cmd.Parameters.AddWithValue("@CourseId", (object?)student.CourseId ?? DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM dbo.Students WHERE Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
