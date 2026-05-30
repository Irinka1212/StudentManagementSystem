using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Students
{
    public partial class EditStudent : System.Web.UI.Page
    {
        private string oldEmail = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadStudent();
            }
        }

        private void LoadStudent()
        {
            if (Request.QueryString["id"] == null)
            {
                Response.Redirect(
                    "~/Students/StudentList.aspx");
            }

            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Students
                    WHERE StudentId = @StudentId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@StudentId",
                    Request.QueryString["id"]);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    TxtFacultyNumber.Text =
                        reader["FacultyNumber"].ToString();

                    TxtFirstName.Text =
                        reader["FirstName"].ToString();

                    TxtLastName.Text =
                        reader["LastName"].ToString();

                    TxtEmail.Text =
                        reader["Email"].ToString();

                    TxtPhoneNumber.Text =
                        reader["PhoneNumber"].ToString();

                    TxtEGN.Text =
                        reader["EGN"].ToString();

                    ViewState["OldEmail"] =
                        reader["Email"].ToString();
                }
            }
        }

        protected void BtnUpdateStudent_Click(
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

                    oldEmail =
                        ViewState["OldEmail"].ToString();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Users
                        WHERE Email = @Email
                        AND Email != @OldEmail";

                    SqlCommand checkCmd =
                        new SqlCommand(
                            checkQuery,
                            con);

                    checkCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    checkCmd.Parameters.AddWithValue(
                        "@OldEmail",
                        oldEmail);

                    int existingEmail =
                        (int)checkCmd.ExecuteScalar();

                    if (existingEmail > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Email already exists.";

                        return;
                    }

                    string duplicateQuery = @"
                        SELECT COUNT(*)
                        FROM Students
                        WHERE
                            (
                                FacultyNumber = @FacultyNumber
                                OR EGN = @EGN
                            )
                        AND StudentId != @StudentId";

                    SqlCommand duplicateCmd =
                        new SqlCommand(
                            duplicateQuery,
                            con);

                    duplicateCmd.Parameters.AddWithValue(
                        "@FacultyNumber",
                        TxtFacultyNumber.Text.Trim());

                    duplicateCmd.Parameters.AddWithValue(
                        "@EGN",
                        TxtEGN.Text.Trim());

                    duplicateCmd.Parameters.AddWithValue(
                        "@StudentId",
                        Request.QueryString["id"]);

                    int duplicates =
                        (int)duplicateCmd.ExecuteScalar();

                    if (duplicates > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Faculty Number or EGN already exists.";

                        return;
                    }

                    string updateStudentQuery = @"
                        UPDATE Students
                        SET
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            PhoneNumber = @PhoneNumber,
                            EGN = @EGN
                        WHERE StudentId = @StudentId";

                    SqlCommand studentCmd =
                        new SqlCommand(
                            updateStudentQuery,
                            con);

                    studentCmd.Parameters.AddWithValue(
                        "@FirstName",
                        TxtFirstName.Text.Trim());

                    studentCmd.Parameters.AddWithValue(
                        "@LastName",
                        TxtLastName.Text.Trim());

                    studentCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    studentCmd.Parameters.AddWithValue(
                        "@PhoneNumber",
                        TxtPhoneNumber.Text.Trim());

                    studentCmd.Parameters.AddWithValue(
                        "@EGN",
                        TxtEGN.Text.Trim());

                    studentCmd.Parameters.AddWithValue(
                        "@StudentId",
                        Request.QueryString["id"]);

                    studentCmd.ExecuteNonQuery();

                    string updateUserQuery = @"
                        UPDATE Users
                        SET
                            FullName = @FullName,
                            Email = @Email
                        WHERE Email = @OldEmail";

                    SqlCommand userCmd =
                        new SqlCommand(
                            updateUserQuery,
                            con);

                    userCmd.Parameters.AddWithValue(
                        "@FullName",
                        TxtFirstName.Text.Trim() + " " +
                        TxtLastName.Text.Trim());

                    userCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    userCmd.Parameters.AddWithValue(
                        "@OldEmail",
                        oldEmail);

                    userCmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Student updated successfully.";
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