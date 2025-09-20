using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SQL_Injection_Web.Models;

namespace SQL_Injection_Web.Controllers
{
    public class InstrumentsController : Controller
    {
        private readonly string _cs;
        public InstrumentsController(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection");

        public IActionResult Index(string q = "", string category = "")
        {
            var username = TempData["username"] as string;
            var role = TempData["role"] as string ?? "user";
            ViewBag.Username = username ?? "guest";
            ViewBag.Q = q ?? "";

            var instruments = new List<Instrument>();

            using var conn = new SqlConnection(_cs);
            // Work with a command so we can use parameters
            var cmd = new SqlCommand();
            conn.Open();

            var whereClauses = new List<string>();
            if (!string.IsNullOrEmpty(q))
            {
                whereClauses.Add("name = @name");
                cmd.Parameters.Add(new SqlParameter("@name", q.Trim()));
            }

            // Belangrijk: als de gebruiker géén admin is, filter admin-only items eruit
            if (!string.Equals(role, "admin", System.StringComparison.OrdinalIgnoreCase))
            {
                // Zorg dat niet-admins enkel is_admin_only = 0 zien
                whereClauses.Add("is_admin_only = 0");
            }

            var where = whereClauses.Count > 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";
            var sql = $"SELECT id, name, category, brand, is_admin_only FROM dbo.instruments {where} ORDER BY name;";

            cmd.CommandText = sql;
            cmd.Connection = conn;

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                instruments.Add(new Instrument
                {
                    Id = rdr.GetInt32(0),
                    Name = rdr.GetString(1),
                    Category = rdr.GetString(2),
                    Brand = rdr.IsDBNull(3) ? "" : rdr.GetString(3),
                    IsAdminOnly = rdr.GetBoolean(4)
                });
            }

            // toon raw SQL in view voor onderwijs
            ViewBag.RawSql = sql;

            // TempData bewaren voor volgende request
            TempData["username"] = ViewBag.Username;
            TempData["role"] = role;

            return View(instruments);
        }
    }
}
