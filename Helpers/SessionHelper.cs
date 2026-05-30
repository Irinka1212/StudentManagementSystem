using System.Web;

namespace StudentManagementSystem.Helpers
{
    public static class SessionHelper
    {
        public static bool IsLoggedIn()
        {
            return HttpContext.Current.Session["UserId"] != null;
        }

        public static string UserRole()
        {
            if (HttpContext.Current.Session["UserRole"] == null)
            {
                return "";
            }

            return HttpContext.Current
                .Session["UserRole"]
                .ToString();
        }

        public static void Logout()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }
    }
}