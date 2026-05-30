using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Grades
{
    public partial class GradeList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdminOrTeacher(this);

            if (!IsPostBack)
            {
                LoadGrades();
            }
        }

        private void LoadGrades()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        g.GradeId,

                        s.FacultyNumber,

                        s.FirstName + ' ' +
                        s.LastName
                            AS StudentName,

                        c.CourseName,

                        g.GradeValue,

                        g.GradeDate

                    FROM Grades g

                    INNER JOIN Students s
                        ON g.StudentId = s.StudentId

                    INNER JOIN Courses c
                        ON g.CourseId = c.CourseId";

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

                    ORDER BY
                        g.GradeDate DESC";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                if (Session["UserRole"] != null &&
                    Session["UserRole"].ToString() == "Teacher")
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@TeacherEmail",
                        Session["UserEmail"].ToString());
                }

                DataTable dt =
                    new DataTable();

                adapter.Fill(dt);

                GridGrades.DataSource = dt;
                GridGrades.DataBind();
            }
        }

        protected void GridGrades_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (Session["UserRole"] == null)
            {
                return;
            }

            string role =
                Session["UserRole"].ToString();

            if (role != "Admin" &&
                role != "Teacher")
            {
                return;
            }

            if (e.CommandName == "DeleteGrade")
            {
                DeleteGrade(
                    e.CommandArgument.ToString());
            }
        }

        private void DeleteGrade(
            string gradeId)
        {
            try
            {
                using (SqlConnection con =
                    DbConnection.GetConnection())
                {
                    con.Open();

                    if (Session["UserRole"] != null &&
                        Session["UserRole"].ToString() == "Teacher")
                    {
                        string ownershipQuery = @"
                            SELECT COUNT(*)

                            FROM Grades g

                            INNER JOIN Courses c
                                ON g.CourseId = c.CourseId

                            INNER JOIN Teachers t
                                ON c.TeacherId = t.TeacherId

                            WHERE
                                g.GradeId = @GradeId
                                AND t.Email = @TeacherEmail";

                        SqlCommand ownershipCmd =
                            new SqlCommand(
                                ownershipQuery,
                                con);

                        ownershipCmd.Parameters.AddWithValue(
                            "@GradeId",
                            gradeId);

                        ownershipCmd.Parameters.AddWithValue(
                            "@TeacherEmail",
                            Session["UserEmail"].ToString());

                        int allowed =
                            (int)ownershipCmd.ExecuteScalar();

                        if (allowed == 0)
                        {
                            LblMessage.ForeColor =
                                System.Drawing.Color.Red;

                            LblMessage.Text =
                                "You are not allowed to delete this grade.";

                            return;
                        }
                    }

                    string deleteQuery = @"
                        DELETE FROM Grades
                        WHERE GradeId = @GradeId";

                    SqlCommand cmd =
                        new SqlCommand(deleteQuery, con);

                    cmd.Parameters.AddWithValue(
                        "@GradeId",
                        gradeId);

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Grade deleted successfully.";

                    LoadGrades();
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "Unable to delete grade.";
            }
        }
    }
}