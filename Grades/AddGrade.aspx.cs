using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Grades
{
    public partial class AddGrade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdminOrTeacher(this);

            if (!IsPostBack)
            {
                LoadCourses();
                LoadStudents();
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        CourseId,
                        CourseName
                    FROM Courses";

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    query += @"
                        WHERE TeacherId =
                        (
                            SELECT TeacherId
                            FROM Teachers
                            WHERE Email = @TeacherEmail
                        )";
                }

                query += @"
                    ORDER BY CourseName";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    cmd.Parameters.AddWithValue(
                        "@TeacherEmail",
                        Session["UserEmail"].ToString());
                }

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                DdlCourses.Items.Clear();

                DdlCourses.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Course --",
                        ""));

                DdlCourses.DataSource = reader;

                DdlCourses.DataTextField = "CourseName";
                DdlCourses.DataValueField = "CourseId";

                DdlCourses.DataBind();
            }
        }

        private void LoadStudents()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
            SELECT
                s.StudentId,

                s.FacultyNumber,

                s.FacultyNumber +
                ' - ' +
                s.FirstName +
                ' ' +
                s.LastName
                    AS StudentInfo

            FROM Students s

            INNER JOIN Enrollments e
                ON s.StudentId = e.StudentId

            INNER JOIN Courses c
                ON e.CourseId = c.CourseId";

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    query += @"
                WHERE c.TeacherId =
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
                s.LastName

            ORDER BY
                s.FacultyNumber";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    cmd.Parameters.AddWithValue(
                        "@TeacherEmail",
                        Session["UserEmail"].ToString());
                }

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                DdlStudents.Items.Clear();

                DdlStudents.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Student --",
                        ""));

                DdlStudents.DataSource = reader;

                DdlStudents.DataTextField = "StudentInfo";
                DdlStudents.DataValueField = "StudentId";

                DdlStudents.DataBind();
            }
        }

        protected void BtnAddGrade_Click(
            object sender,
            EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Enrollments
                        WHERE StudentId = @StudentId
                        AND CourseId = @CourseId";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@StudentId",
                        DdlStudents.SelectedValue);

                    checkCmd.Parameters.AddWithValue(
                        "@CourseId",
                        DdlCourses.SelectedValue);

                    int enrolled =
                        (int)checkCmd.ExecuteScalar();

                    if (enrolled == 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Student is not enrolled in this course.";

                        return;
                    }

                    string insertQuery = @"
                        INSERT INTO Grades
                        (
                            StudentId,
                            CourseId,
                            GradeValue
                        )
                        VALUES
                        (
                            @StudentId,
                            @CourseId,
                            @GradeValue
                        )";

                    SqlCommand cmd =
                        new SqlCommand(insertQuery, con);

                    cmd.Parameters.AddWithValue(
                        "@StudentId",
                        DdlStudents.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@CourseId",
                        DdlCourses.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@GradeValue",
                        TxtGrade.Text.Trim());

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Grade added successfully.";

                    TxtGrade.Text = "";
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to add grade.";
            }
        }
    }
}