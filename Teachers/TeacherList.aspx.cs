using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Teachers
{
    public partial class TeacherList : System.Web.UI.Page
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
                        FirstName,
                        LastName,
                        Email,
                        PhoneNumber,
                        Qualification
                    FROM Teachers
                    ORDER BY FirstName, LastName";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable dt =
                    new DataTable();

                adapter.Fill(dt);

                GridTeachers.DataSource = dt;
                GridTeachers.DataBind();
            }
        }

        protected void GridTeachers_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTeacher")
            {
                DeleteTeacher(
                    e.CommandArgument.ToString());
            }
        }

        private void DeleteTeacher(
            string teacherId)
        {
            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    string getEmailQuery = @"
                SELECT Email
                FROM Teachers
                WHERE TeacherId = @TeacherId";

                    SqlCommand emailCmd =
                        new SqlCommand(
                            getEmailQuery,
                            con);

                    emailCmd.Parameters.AddWithValue(
                        "@TeacherId",
                        teacherId);

                    string email =
                        emailCmd.ExecuteScalar().ToString();

                    string deleteTeacherQuery = @"
                        DELETE FROM Teachers
                        WHERE TeacherId = @TeacherId";

                    SqlCommand teacherCmd =
                        new SqlCommand(
                            deleteTeacherQuery,
                            con);

                    teacherCmd.Parameters.AddWithValue(
                        "@TeacherId",
                        teacherId);

                    teacherCmd.ExecuteNonQuery();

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
                        "Teacher deleted successfully.";

                    LoadTeachers();
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to delete teacher.";
            }
        }
    }
}