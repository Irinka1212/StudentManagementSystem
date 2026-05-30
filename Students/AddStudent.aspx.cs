using System;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Students
{
    public partial class AddStudent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);
        }

        protected void BtnAddStudent_Click(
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

                    string checkEmailQuery = @"
                        SELECT COUNT(*)
                        FROM Users
                        WHERE Email = @Email";

                    SqlCommand emailCmd =
                        new SqlCommand(
                            checkEmailQuery,
                            con);

                    emailCmd.Parameters.AddWithValue(
                        "@Email",
                        TxtEmail.Text.Trim());

                    int existingEmail =
                        (int)emailCmd.ExecuteScalar();

                    if (existingEmail > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Email already exists.";

                        return;
                    }

                    string duplicateStudentQuery = @"
                        SELECT COUNT(*)
                        FROM Students
                        WHERE FacultyNumber = @FacultyNumber
                           OR EGN = @EGN";

                    SqlCommand duplicateCmd =
                        new SqlCommand(
                            duplicateStudentQuery,
                            con);

                    duplicateCmd.Parameters.AddWithValue(
                        "@FacultyNumber",
                        TxtFacultyNumber.Text.Trim());

                    duplicateCmd.Parameters.AddWithValue(
                        "@EGN",
                        TxtEGN.Text.Trim());

                    int existingStudent =
                        (int)duplicateCmd.ExecuteScalar();

                    if (existingStudent > 0)
                    {
                        LblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        LblMessage.Text =
                            "Faculty Number or EGN already exists.";

                        return;
                    }

                    string hashedPassword =
                        PasswordHelper.HashPassword(
                            TxtPassword.Text.Trim());

                    string insertStudentQuery = @"
                        INSERT INTO Students
                        (
                            FacultyNumber,
                            FirstName,
                            LastName,
                            Email,
                            PhoneNumber,
                            EGN
                        )
                        VALUES
                        (
                            @FacultyNumber,
                            @FirstName,
                            @LastName,
                            @Email,
                            @PhoneNumber,
                            @EGN
                        )";

                    SqlCommand studentCmd =
                        new SqlCommand(
                            insertStudentQuery,
                            con);

                    studentCmd.Parameters.AddWithValue(
                        "@FacultyNumber",
                        TxtFacultyNumber.Text.Trim());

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

                    studentCmd.ExecuteNonQuery();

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
                            'Student'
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
                        hashedPassword);

                    userCmd.ExecuteNonQuery();

                    LblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LblMessage.Text =
                        "Student added successfully.";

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
            TxtFacultyNumber.Text = "";
            TxtFirstName.Text = "";
            TxtLastName.Text = "";
            TxtEmail.Text = "";
            TxtPhoneNumber.Text = "";
            TxtEGN.Text = "";
            TxtPassword.Text = "";
        }
    }
}