using System;
using System.Data.SqlClient;
using BCrypt.Net;
using StudentManagementSystem.Database;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Admin
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                string query = @"
                    SELECT UserId,
                           FullName,
                           Email,
                           PasswordHash,
                           Role
                    FROM Users
                    WHERE Email = @Email";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Email", TxtEmail.Text.Trim());

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string storedHash = reader["PasswordHash"].ToString();

                    bool isPasswordValid = PasswordHelper.VerifyPassword(TxtPassword.Text.Trim(), storedHash);

                    if (isPasswordValid)
                    {
                        Session["UserId"] = reader["UserId"].ToString();
                        Session["UserEmail"] = reader["Email"].ToString();
                        Session["UserRole"] = reader["Role"].ToString();

                        string role = reader["Role"].ToString();
                        if (role == "Admin")
                        {
                            Response.Redirect("~/Admin/AdminDashboard.aspx");
                        }
                        else if (role == "Teacher")
                        {
                            Response.Redirect("~/Teachers/TeacherDashboard.aspx");
                        }
                        else if (role == "Student")
                        {
                            Response.Redirect("~/Students/StudentDashboard.aspx");
                        }
                    }
                    else
                    {
                        LblMessage.Text =
                            "Invalid password.";
                    }
                }
                else
                {
                    LblMessage.Text =
                        "User not found.";
                }
            }
        }
    }
}