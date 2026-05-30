using System.Web;
using System.Web.SessionState;
using System.Web.UI;

namespace StudentManagementSystem.Helpers
{
    public static class AuthorizationHelper
    {
        public static void RequireLogin(
            Page page)
        {
            if (page.Session["UserEmail"] == null)
            {
                page.Response.Redirect(
                    "~/Authentication/Login.aspx");
            }
        }

        public static void RequireAdmin(
            Page page)
        {
            if (page.Session["UserRole"] == null ||
                page.Session["UserRole"].ToString() != "Admin")
            {
                page.Response.Redirect(
                    "~/Authentication/Login.aspx");
            }
        }

        public static void RequireTeacher(
            Page page)
        {
            if (page.Session["UserRole"] == null ||
                page.Session["UserRole"].ToString() != "Teacher")
            {
                page.Response.Redirect(
                    "~/Authentication/Login.aspx");
            }
        }

        public static void RequireStudent(
            Page page)
        {
            if (page.Session["UserRole"] == null ||
                page.Session["UserRole"].ToString() != "Student")
            {
                page.Response.Redirect(
                    "~/Authentication/Login.aspx");
            }
        }

        public static bool IsAdmin(
            HttpSessionState session)
        {
            return session["UserRole"] != null &&
                   session["UserRole"].ToString() == "Admin";
        }

        public static bool IsTeacher(
            HttpSessionState session)
        {
            return session["UserRole"] != null &&
                   session["UserRole"].ToString() == "Teacher";
        }

        public static bool IsStudent(
            HttpSessionState session)
        {
            return session["UserRole"] != null &&
                   session["UserRole"].ToString() == "Student";
        }

        public static void RequireAdminOrTeacher(Page page)
        {
            if (page.Session["UserRole"] == null)
            {
                page.Response.Redirect("~/Authentication/Login.aspx");
                return;
            }

            string role = page.Session["UserRole"].ToString();

            if (role != "Admin" && role != "Teacher")
            {
                page.Response.Redirect("~/Authentication/Login.aspx");
            }
        }
    }
}