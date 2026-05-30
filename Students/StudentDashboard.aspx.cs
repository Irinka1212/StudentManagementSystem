using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Student
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        private int studentId;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireStudent(this);

            if (!IsPostBack)
            {
                LoadStudentInformation();
                LoadCourses();
                LoadGrades();
            }
        }

        private void LoadStudentInformation()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Students
                    WHERE Email = @Email";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Email",
                    Session["UserEmail"].ToString());

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    studentId =
                        Convert.ToInt32(
                            reader["StudentId"]);

                    ViewState["StudentId"] =
                        studentId;

                    LblStudentName.Text =
                        reader["FirstName"] + " " +
                        reader["LastName"];

                    LblFacultyNumber.Text =
                        reader["FacultyNumber"].ToString();

                    LblEmail.Text =
                        reader["Email"].ToString();

                    LblPhone.Text =
                        reader["PhoneNumber"].ToString();
                }
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        c.CourseName,
                        c.CourseDurationWeeks

                    FROM Enrollments e

                    INNER JOIN Courses c
                        ON e.CourseId = c.CourseId

                    WHERE e.StudentId = @StudentId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@StudentId",
                    ViewState["StudentId"]);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                adapter.Fill(dt);

                GridCourses.DataSource = dt;
                GridCourses.DataBind();
            }
        }

        private void LoadGrades()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        c.CourseName,
                        g.GradeValue,
                        g.GradeDate

                    FROM Grades g

                    INNER JOIN Courses c
                        ON g.CourseId = c.CourseId

                    WHERE g.StudentId = @StudentId

                    ORDER BY g.GradeDate DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@StudentId",
                    ViewState["StudentId"]);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                adapter.Fill(dt);

                GridGrades.DataSource = dt;
                GridGrades.DataBind();
            }
        }
    }
}