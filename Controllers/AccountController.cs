using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SQL_Injection_Web.Models;

namespace SQL_Injection_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _cs;
        public AccountController(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection");

        [HttpGet]
        public IActionResult Login(string message = null)
        {
            ViewBag.Message = message;
            return View();
        }

        [HttpPost]
        public IActionResult LoginPost(string username, string password)
        {
            using var conn = new SqlConnection(_cs);
            conn.Open();

            var sql = $"SELECT id, username, role FROM dbo.users WHERE username = @username AND password = @password;";

            using var cmd = new SqlCommand(sql, conn);
            // Work with parameterized queries
            cmd.Parameters.Add(new SqlParameter("@username", username));
            cmd.Parameters.Add(new SqlParameter("@password", password));

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                var user = new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Role = reader.IsDBNull(2) ? "user" : reader.GetString(2)
                };

                // Simple "session" through TempData (not safe, only for demo purposes)
                TempData["username"] = user.Username;
                TempData["role"] = user.Role;
                return RedirectToAction("Index", "Instruments");
            }

            return RedirectToAction("Login", new { message = "Login failed" });
        }
    }
}
