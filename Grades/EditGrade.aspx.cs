using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Grades
{
    public partial class EditGrade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdminOrTeacher(this);

            if (!IsPostBack)
            {
                LoadGrade();
            }
        }

        private void LoadGrade()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Grades
                    WHERE GradeId = @GradeId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@GradeId",
                    Request.QueryString["id"]);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    TxtGrade.Text =
                        reader["GradeValue"].ToString();
                }
            }
        }

        protected void BtnUpdateGrade_Click(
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

                    string query = @"
                        UPDATE Grades
                        SET
                            GradeValue = @GradeValue
                        WHERE GradeId = @GradeId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@GradeValue",
                        TxtGrade.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@GradeId",
                        Request.QueryString["id"]);

                    cmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Grade updated successfully.";
                }
            }
            catch
            {
                LblMessage.ForeColor =
                    System.Drawing.Color.Red;

                LblMessage.Text =
                    "An unexpected error occurred.";
            }
        }
    }
}