using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Enrollments
{
    public partial class EnrollmentList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadEnrollments();
            }
        }

        private void LoadEnrollments()
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        e.EnrollmentId,

                        s.FirstName + ' ' +
                        s.LastName
                            AS StudentName,

                        c.CourseName,

                        e.EnrollmentDate

                    FROM Enrollments e

                    INNER JOIN Students s
                        ON e.StudentId = s.StudentId

                    INNER JOIN Courses c
                        ON e.CourseId = c.CourseId

                    ORDER BY e.EnrollmentDate DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                GridEnrollments.DataSource = dt;
                GridEnrollments.DataBind();
            }
        }

        protected void GridEnrollments_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteEnrollment")
            {
                DeleteEnrollment(e.CommandArgument.ToString());
            }
        }

        private void DeleteEnrollment(string enrollmentId)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string checkGradesQuery = @"
                            SELECT COUNT(*)
                            FROM Grades
                            WHERE StudentId IN
                            (
                                SELECT StudentId
                                FROM Enrollments
                                WHERE EnrollmentId = @EnrollmentId
                            )";

                    SqlCommand checkCmd = new SqlCommand(checkGradesQuery, con);

                    checkCmd.Parameters.AddWithValue("@EnrollmentId", enrollmentId);

                    int grades = (int)checkCmd.ExecuteScalar();
                    if (grades > 0)
                    {
                        LblMessage.ForeColor = System.Drawing.Color.Red;
                        LblMessage.Text = "Cannot remove enrollment with grades.";
                        return;
                    }

                    string deleteQuery = @"
                        DELETE FROM Enrollments
                        WHERE EnrollmentId = @EnrollmentId";

                    SqlCommand cmd = new SqlCommand(deleteQuery, con);

                    cmd.Parameters.AddWithValue("@EnrollmentId", enrollmentId);
                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor = System.Drawing.Color.Green;
                    LblMessage.Text ="Enrollment removed successfully.";

                    LoadEnrollments();
                }
            }
            catch
            {
                LblMessage.ForeColor = System.Drawing.Color.Red;
                LblMessage.Text = "Unable to remove enrollment.";
            }
        }
    }
}