using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Courses
{
    public partial class AddCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadTeachers();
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
                    FROM Teachers
                    ORDER BY FirstName, LastName";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                DdlTeachers.Items.Clear();

                DdlTeachers.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Teacher --",
                        ""));

                DdlTeachers.DataSource = reader;

                DdlTeachers.DataTextField = "FullName";
                DdlTeachers.DataValueField = "TeacherId";

                DdlTeachers.DataBind();
            }
        }

        protected void BtnAddCourse_Click(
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
                        FROM Courses
                        WHERE CourseName = @CourseName";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@CourseName",
                        TxtCourseName.Text.Trim());

                    int existingCourses =
                        (int)checkCmd.ExecuteScalar();

                    if (existingCourses > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Course already exists.";

                        return;
                    }

                    string insertQuery = @"
                        INSERT INTO Courses
                        (
                            CourseName,
                            CourseDescription,
                            CourseDurationWeeks,
                            TeacherId
                        )
                        VALUES
                        (
                            @CourseName,
                            @CourseDescription,
                            @CourseDurationWeeks,
                            @TeacherId
                        )";

                    SqlCommand cmd =
                        new SqlCommand(insertQuery, con);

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

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Course added successfully.";

                    ClearForm();
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to create course.";
            }
        }

        private void ClearForm()
        {
            TxtCourseName.Text = "";
            TxtDescription.Text = "";
            TxtDuration.Text = "";

            DdlTeachers.SelectedIndex = 0;
        }
    }
}