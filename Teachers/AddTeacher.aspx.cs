using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Teachers
{
    public partial class AddTeacher : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);
        }

        protected void BtnAddTeacher_Click(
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
                        FROM Users
                        WHERE Email = @Email";

                    SqlCommand checkCmd =
                        new SqlCommand(
                            checkQuery,
                            con);

                    checkCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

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

                    string passwordHash =
                        PasswordHelper.HashPassword(
                            TxtPassword.Text.Trim());

                    string insertTeacherQuery = @"
                        INSERT INTO Teachers
                        (
                            FirstName,
                            LastName,
                            Email,
                            PhoneNumber,
                            Qualification
                        )
                        VALUES
                        (
                            @FirstName,
                            @LastName,
                            @Email,
                            @PhoneNumber,
                            @Qualification
                        )";

                    SqlCommand teacherCmd =
                        new SqlCommand(
                            insertTeacherQuery,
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

                    teacherCmd.ExecuteNonQuery();

                    string insertUserQuery = @"
                        INSERT INTO Users
                        (
                            FullName,
                            Email,
                            PasswordHash,
                            Role
                        )
                        VALUES
                        (
                            @FullName,
                            @Email,
                            @PasswordHash,
                            'Teacher'
                        )";

                    SqlCommand userCmd =
                        new SqlCommand(
                            insertUserQuery,
                            con);

                    userCmd.Parameters.AddWithValue(
                        "@FullName",
                        TxtFirstName.Text.Trim() + " " +
                        TxtLastName.Text.Trim());

                    userCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    userCmd.Parameters.AddWithValue(
                        "@PasswordHash",
                        passwordHash);

                    userCmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Teacher added successfully.";

                    ClearForm();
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

        private void ClearForm()
        {
            TxtFirstName.Text = "";
            TxtLastName.Text = "";
            TxtEmail.Text = "";
            TxtPhoneNumber.Text = "";
            TxtQualification.Text = "";
            TxtPassword.Text = "";
        }
    }
}