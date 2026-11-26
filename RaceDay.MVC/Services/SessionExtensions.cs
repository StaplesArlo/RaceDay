namespace RaceDay.MVC.Services
{
    public static class SessionExtensions
    {
        public static int? GetUserID(this HttpContext context) => context.Session.GetInt32("UserID");
        public static int? GetRole(this HttpContext context) => context.Session.GetInt32("Role");
        public static string? GetEmail(this HttpContext context) => context.Session.GetString("Email");

        public static bool IsAuthenticated(this HttpContext context) => context.GetUserID() != null;
        public static bool IsOrganiser(this HttpContext context) => context.GetRole() == 1;
        public static bool IsParticipant(this HttpContext context) => context.GetRole() == 2;
    }
}