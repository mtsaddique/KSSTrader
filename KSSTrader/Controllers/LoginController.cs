using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using KSSTrader.Models;
using System.Data;
using System.Text.Json;

namespace KSSTrader.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;

        public LoginController(IConfiguration config)
        {
            _config = config;
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("CurrentUser") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GetLogin(Login model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Email and password required." });

            using SqlConnection conn = new(_config.GetConnectionString("DefaultConnection"));
            conn.Open();

            using SqlCommand cmd = new("sp_User_CRUD", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GETLOGIN");
            cmd.Parameters.AddWithValue("@Email", model.Email.Trim());

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return Json(new { success = false, message = "Invalid email or password." });

            string passwordHash = reader["PasswordHash"].ToString()!;

            if (!BCrypt.Net.BCrypt.Verify(model.Password, passwordHash))
                return Json(new { success = false, message = "Invalid email or password." });

            var sessionUser = new
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Email = reader.GetString("Email"),
                Role = reader["Rol"].ToString()
            };

            HttpContext.Session.SetString(
                "CurrentUser",
                JsonSerializer.Serialize(sessionUser)
            );

            return Json(new { success = true });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ================= REGISTRATION =================

        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
