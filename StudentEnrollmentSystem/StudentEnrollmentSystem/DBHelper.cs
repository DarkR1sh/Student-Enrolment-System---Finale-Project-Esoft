using System.Configuration;
using System.Data.SqlClient;

namespace StudentEnrollmentSystem
{
    /// <summary>
    /// Central place for the database connection so every form
    /// pulls from the same connection string instead of repeating
    /// the hard-coded path in every button click handler.
    /// </summary>
    public static class DBHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["SkillsInternationalDB"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}
