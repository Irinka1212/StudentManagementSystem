using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Courses
{
    public partial class CourseList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdminOrTeacher(this);

            if (!IsPostBack)
            {
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        c.CourseId,
                        c.CourseName,
                        c.CourseDescription,
                        c.CourseDurationWeeks,

                        t.FirstName + ' ' +
                        t.LastName
                            AS TeacherName

                    FROM Courses c

                    LEFT JOIN Teachers t
                        ON c.TeacherId = t.TeacherId";

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    query += @"
                        WHERE t.Email = @TeacherEmail";
                }

                query += @"
                    ORDER BY c.CourseName";

                SqlCommand cmd =
                    new SqlCommand(query, con);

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

                GridCourses.DataSource = dt;
                GridCourses.DataBind();
            }
        }

        protected void GridCourses_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                return;
            }

            if (e.CommandName == "DeleteCourse")
            {
                DeleteCourse(
                    e.CommandArgument.ToString());
            }
        }

        private void DeleteCourse(
            string courseId)
        {
            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Enrollments
                        WHERE CourseId = @CourseId";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@CourseId",
                        courseId);

                    int enrollments =
                        (int)checkCmd.ExecuteScalar();

                    if (enrollments > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Cannot delete course with enrollments.";

                        return;
                    }

                    string deleteQuery = @"
                        DELETE FROM Courses
                        WHERE CourseId = @CourseId";

                    SqlCommand cmd =
                        new SqlCommand(deleteQuery, con);

                    cmd.Parameters.AddWithValue(
                        "@CourseId",
                        courseId);

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Course deleted successfully.";

                    LoadCourses();
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to delete course.";
            }
        }
    }
}