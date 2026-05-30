using System;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Authentication
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SessionHelper.Logout();

            Response.Redirect("~/Authentication/Login.aspx");
        }
    }
}