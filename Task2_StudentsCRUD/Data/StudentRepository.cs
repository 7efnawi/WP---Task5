using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Task2_StudentsCRUD.Models;

namespace Task2_StudentsCRUD.Data
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(string? connectionString = null)
        {
            _connectionString = connectionString
                ?? @"Server=.\SQLEXPRESS;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public List<Student> GetAll()
        {
            var students = new List<Student>();
            const string sql = "SELECT Id, Name, Major, Age FROM dbo.Students ORDER BY Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new Student
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Major = reader.GetString(2),
                    Age = reader.GetInt32(3)
                });
            }

            return students;
        }

        public int Insert(Student student)
        {
            const string sql = @"
                INSERT INTO dbo.Students (Name, Major, Age)
                VALUES (@Name, @Major, @Age);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Major", student.Major);
            cmd.Parameters.AddWithValue("@Age", student.Age);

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
                    Age = @Age
                WHERE Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", student.Id);
            cmd.Parameters.AddWithValue("@Name", student.Name);
            cmd.Parameters.AddWithValue("@Major", student.Major);
            cmd.Parameters.AddWithValue("@Age", student.Age);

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
