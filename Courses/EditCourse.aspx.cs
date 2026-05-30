using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Courses
{
    public partial class EditCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadTeachers();
                LoadCourse();
            }
        }

        private void LoadTeachers()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        TeacherId,
                        FirstName + ' ' +
                        LastName AS FullName
                    FROM Teachers";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                DdlTeachers.DataSource = reader;
                DdlTeachers.DataTextField = "FullName";
                DdlTeachers.DataValueField = "TeacherId";
                DdlTeachers.DataBind();
            }
        }

        private void LoadCourse()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Courses
                    WHERE CourseId = @CourseId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CourseId",
                    Request.QueryString["id"]);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    TxtCourseName.Text =
                        reader["CourseName"].ToString();

                    TxtDescription.Text =
                        reader["CourseDescription"].ToString();

                    TxtDuration.Text =
                        reader["CourseDurationWeeks"].ToString();

                    DdlTeachers.SelectedValue =
                        reader["TeacherId"].ToString();

                    ViewState["OldCourseName"] =
                        reader["CourseName"].ToString();
                }
            }
        }

        protected void BtnUpdateCourse_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        UPDATE Courses
                        SET
                            CourseName = @CourseName,
                            CourseDescription = @CourseDescription,
                            CourseDurationWeeks = @CourseDurationWeeks,
                            TeacherId = @TeacherId
                        WHERE CourseId = @CourseId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@CourseName",
                        TxtCourseName.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@CourseDescription",
                        TxtDescription.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@CourseDurationWeeks",
                        TxtDuration.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@TeacherId",
                        DdlTeachers.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@CourseId",
                        Request.QueryString["id"]);

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Course updated successfully.";
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to update course.";
            }
        }
    }
}