using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Enrollments
{
    public partial class AddEnrollment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadStudents();
                LoadCourses();
            }
        }

        private void LoadStudents()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                        SELECT
                            StudentId,

                            FacultyNumber +
                            ' - ' +
                            FirstName +
                            ' ' +
                            LastName
                                AS StudentInfo

                        FROM Students

                        ORDER BY FacultyNumber";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                DdlStudents.Items.Clear();

                DdlStudents.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Student --",""));
                DdlStudents.DataSource = reader;
                DdlStudents.DataTextField = "StudentInfo";
                DdlStudents.DataValueField = "StudentId";

                DdlStudents.DataBind();
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        CourseId,
                        CourseName
                    FROM Courses
                    ORDER BY CourseName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                DdlCourses.DataSource = reader;
                DdlCourses.DataTextField = "CourseName";
                DdlCourses.DataValueField = "CourseId";
                DdlCourses.DataBind();

                DdlCourses.Items.Insert(0, "-- Select Course --");
            }
        }

        protected void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Enrollments
                        WHERE StudentId = @StudentId
                        AND CourseId = @CourseId";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue("@StudentId", DdlStudents.SelectedValue);
                    checkCmd.Parameters.AddWithValue("@CourseId", DdlCourses.SelectedValue);

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        LblMessage.ForeColor = System.Drawing.Color.Red;
                        LblMessage.Text = "Student is already enrolled.";
                        return;
                    }

                    string insertQuery = @"
                        INSERT INTO Enrollments
                        (
                            StudentId,
                            CourseId
                        )
                        VALUES
                        (
                            @StudentId,
                            @CourseId
                        )";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);

                    cmd.Parameters.AddWithValue("@StudentId", DdlStudents.SelectedValue);
                    cmd.Parameters.AddWithValue("@CourseId", DdlCourses.SelectedValue);

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor = System.Drawing.Color.Green;
                    LblMessage.Text = "Student enrolled successfully.";
                }
            }
            catch
            {
                LblMessage.ForeColor = System.Drawing.Color.Red;
                LblMessage.Text = "An unexpected error occurred.";
            }
        }
    }
}