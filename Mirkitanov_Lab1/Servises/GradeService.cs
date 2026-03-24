using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mirkitanov_Lab1.Models;

namespace Mirkitanov_Lab1.Servises
{
    public static class GradeService
    {
        /// <summary>
        /// Получение оценок для конкретного студента (по его UserId)
        /// </summary>
        public static DataTable GetGrades(int studentUserId)
        {
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                string query = @"
                SELECT 
                    d.Name AS Discipline,
                    g.GradeType,
                    g.Value,
                    g.LessonDate,
                    g.LastModified
                FROM Grades g
                JOIN Disciplines d ON g.DisciplineId = d.Id
                WHERE g.StudentId = @studentId
                ORDER BY g.LessonDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@studentId", studentUserId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            
        }

        public static DataTable GetAllGrades()
        {
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                string query = @"
                SELECT
	                u.FullName,
                    d.Name AS Discipline,
                    g.GradeType,
                    g.Value,
                    g.LessonDate,
                    g.LastModified
                FROM Grades g
                JOIN Disciplines d ON g.DisciplineId = d.Id
                join Students s on g.StudentId = s.Id
                join Users u on s.Id = u.Id 
                ORDER BY g.LessonDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }

        }

        /// <summary>
        /// Добавление оценки (доступно только учителю)
        /// </summary>
        public static void AddGrade(int studentId, int disciplineId, string gradeType, int value, DateTime lessonDate)
        {
            if (AuthService.CurrentUser.Role == UserRole.Student)
                throw new Exception("Только учитель может добавлять оценки");

            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                string query = @"
                INSERT INTO Grades
                    (StudentId, DisciplineId, GradeType, Value, LessonDate, LastModified, ModifiedByUserId)
                VALUES 
                    (@studentId, @disciplineId, @gradeType, @value, @lessonDate, @lastModified, @modifiedBy)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.Parameters.AddWithValue("@disciplineId", disciplineId);
                cmd.Parameters.AddWithValue("@gradeType", gradeType);
                cmd.Parameters.AddWithValue("@value", value);
                cmd.Parameters.AddWithValue("@lessonDate", lessonDate);
                cmd.Parameters.AddWithValue("@lastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@modifiedBy", AuthService.CurrentUser.Id);

                cmd.ExecuteNonQuery();
            }
            
        }

        /// <summary>
        /// Получение списка всех студентов для выбора (UserId, FullName)
        /// </summary>
        public static DataTable GetAllStudents()
        {
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                string query = @"
                SELECT u.Id, u.FullName
                FROM Users u
                WHERE u.Role = 'Student'";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>
        /// Получение списка дисциплин, которые вёл текущий учитель (или всех для учителя)
        /// </summary>
        public static DataTable GetDisciplinesForTeacher(int teacherUserId)
        {
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();

                // Получаем TeacherId по UserId
                string query = @"
                SELECT d.Id, d.Name
                FROM Disciplines d
                JOIN Teachers t ON d.TeacherId = t.Id
                WHERE t.UserId = @userId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", teacherUserId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        //public static DataTable GetAllDisciplines()
        //{
        //    using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
        //    {
        //        conn.Open();

        //        // Получаем TeacherId по UserId
        //        string query = @"
        //        SELECT d.Id, d.Name
        //        FROM Disciplines";

        //        SqlCommand cmd = new SqlCommand(query, conn);
        //        //cmd.Parameters.AddWithValue("@userId", teacherUserId);

        //        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        //        DataTable table = new DataTable();
        //        adapter.Fill(table);
        //        return table;
        //    }
        //}

        public static DataTable GetAllDisciplines()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(DB.ConnectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name FROM Disciplines";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
    }
}