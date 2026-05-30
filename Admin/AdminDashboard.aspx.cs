using System;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Admin
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireAdmin(this);
        }
    }
}