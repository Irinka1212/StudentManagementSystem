using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Students
{
    public partial class StudentList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdminOrTeacher(this);

            if (!IsPostBack)
            {
                LoadStudents();
            }
        }

        private void LoadStudents(
            string search = "")
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        s.StudentId,
                        s.FacultyNumber,
                        s.FirstName,
                        s.LastName,
                        s.Email,
                        s.PhoneNumber,
                        s.EGN,

                        STUFF
                        (
                            (
                                SELECT
                                    ', ' + c2.CourseName

                                FROM Enrollments e2

                                INNER JOIN Courses c2
                                    ON e2.CourseId = c2.CourseId

                                WHERE e2.StudentId = s.StudentId

                                FOR XML PATH('')
                            ),
                            1,
                            2,
                            ''
                        ) AS Courses

                    FROM Students s

                    LEFT JOIN Enrollments e
                        ON s.StudentId = e.StudentId

                    LEFT JOIN Courses c
                        ON e.CourseId = c.CourseId

                    WHERE
                    (
                        s.FacultyNumber LIKE @Search
                        OR s.FirstName LIKE @Search
                        OR s.LastName LIKE @Search
                    )";

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    query += @"
                        AND c.TeacherId =
                        (
                            SELECT TeacherId
                            FROM Teachers
                            WHERE Email = @TeacherEmail
                        )";
                }

                query += @"

                    GROUP BY
                        s.StudentId,
                        s.FacultyNumber,
                        s.FirstName,
                        s.LastName,
                        s.Email,
                        s.PhoneNumber,
                        s.EGN

                    ORDER BY
                        s.FirstName,
                        s.LastName";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search",
                    "%" + search + "%");

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    cmd.Parameters.AddWithValue(
                        "@TeacherEmail",
                        Session["UserEmail"].ToString());
                }

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                adapter.Fill(dt);

                GridStudents.DataSource = dt;
                GridStudents.DataBind();
            }
        }

        protected void BtnSearch_Click(
            object sender,
            EventArgs e)
        {
            LoadStudents(
                TxtSearch.Text.Trim());
        }

        protected void GridStudents_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                return;
            }

            if (e.CommandName == "DeleteStudent")
            {
                DeleteStudent(
                    e.CommandArgument.ToString());
            }
        }

        private void DeleteStudent(
            string studentId)
        {
            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    string getEmailQuery = @"
                        SELECT Email
                        FROM Students
                        WHERE StudentId = @StudentId";

                    SqlCommand emailCmd =
                        new SqlCommand(
                            getEmailQuery,
                            con);

                    emailCmd.Parameters.AddWithValue(
                        "@StudentId",
                        studentId);

                    object result =
                        emailCmd.ExecuteScalar();

                    if (result == null)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Student not found.";

                        return;
                    }

                    string email =
                        result.ToString();

                    string deleteEnrollmentsQuery = @"
                        DELETE FROM Enrollments
                        WHERE StudentId = @StudentId";

                    SqlCommand enrollmentCmd =
                        new SqlCommand(
                            deleteEnrollmentsQuery,
                            con);

                    enrollmentCmd.Parameters.AddWithValue(
                        "@StudentId",
                        studentId);

                    enrollmentCmd.ExecuteNonQuery();

                    string deleteGradesQuery = @"
                        DELETE FROM Grades
                        WHERE StudentId = @StudentId";

                    SqlCommand gradesCmd =
                        new SqlCommand(
                            deleteGradesQuery,
                            con);

                    gradesCmd.Parameters.AddWithValue(
                        "@StudentId",
                        studentId);

                    gradesCmd.ExecuteNonQuery();

                    string deleteStudentQuery = @"
                        DELETE FROM Students
                        WHERE StudentId = @StudentId";

                    SqlCommand studentCmd =
                        new SqlCommand(
                            deleteStudentQuery,
                            con);

                    studentCmd.Parameters.AddWithValue(
                        "@StudentId",
                        studentId);

                    studentCmd.ExecuteNonQuery();

                    string deleteUserQuery = @"
                        DELETE FROM Users
                        WHERE Email = @Email";

                    SqlCommand userCmd =
                        new SqlCommand(
                            deleteUserQuery,
                            con);

                    userCmd.Parameters.AddWithValue(
                        "@Email",
                        email);

                    userCmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Student deleted successfully.";

                    LoadStudents();
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to delete student.";
            }
        }
    }
}