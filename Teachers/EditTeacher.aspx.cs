using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Teachers
{
    public partial class EditTeacher : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);

            if (!IsPostBack)
            {
                LoadTeacher();
            }
        }

        private void LoadTeacher()
        {
            using (SqlConnection con =
                DbConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Teachers
                    WHERE TeacherId = @TeacherId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@TeacherId",
                    Request.QueryString["id"]);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    TxtFirstName.Text =
                        reader["FirstName"].ToString();

                    TxtLastName.Text =
                        reader["LastName"].ToString();

                    TxtEmail.Text =
                        reader["Email"].ToString();

                    TxtPhoneNumber.Text =
                        reader["PhoneNumber"].ToString();

                    TxtQualification.Text =
                        reader["Qualification"].ToString();

                    ViewState["OldEmail"] =
                        reader["Email"].ToString();
                }
            }
        }

        protected void BtnUpdateTeacher_Click(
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

                    string oldEmail =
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

                    int exists =
                        (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Email already exists.";

                        return;
                    }

                    string updateTeacherQuery = @"
                        UPDATE Teachers
                        SET
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            PhoneNumber = @PhoneNumber,
                            Qualification = @Qualification
                        WHERE TeacherId = @TeacherId";

                    SqlCommand teacherCmd =
                        new SqlCommand(
                            updateTeacherQuery,
                            con);

                    teacherCmd.Parameters.AddWithValue(
                        "@FirstName",
                        TxtFirstName.Text.Trim());

                    teacherCmd.Parameters.AddWithValue(
                        "@LastName",
                        TxtLastName.Text.Trim());

                    teacherCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    teacherCmd.Parameters.AddWithValue(
                        "@PhoneNumber",
                        TxtPhoneNumber.Text.Trim());

                    teacherCmd.Parameters.AddWithValue(
                        "@Qualification",
                        TxtQualification.Text.Trim());

                    teacherCmd.Parameters.AddWithValue(
                        "@TeacherId",
                        Request.QueryString["id"]);

                    teacherCmd.ExecuteNonQuery();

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
                        "Teacher updated successfully.";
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