using Microsoft.Data.SqlClient;

namespace CinemaBookingSystem
{
    public static class DbHelper
    {
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=CinemaBookingDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string CurrentUserFullName = "";
        public static string CurrentUserRole = "";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
