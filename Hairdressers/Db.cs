using System.Configuration;
using System.Configuration;

namespace Hairdressers
{
    public static class Db
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["HairdressersDB"].ConnectionString;
    }
}