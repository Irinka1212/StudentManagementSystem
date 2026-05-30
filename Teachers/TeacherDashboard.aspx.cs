using System;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Teacher
{
    public partial class TeacherDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthorizationHelper.RequireTeacher(this);
        }
    }
}