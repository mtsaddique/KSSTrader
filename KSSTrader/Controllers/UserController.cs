using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using KSSTrader.Attributes;
using KSSTrader.Models;
using System.Text.Json;
using System.Data;



namespace KSSTrader.Controllers
{
    
    public class UserController : Controller
    {
        private readonly IConfiguration _configuration;

        public UserController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult User()
        {
            ViewData["Title"] = "User Management";
            ViewData["ActivePage"] = "Users";
            return View();
        }
       

        [HttpPost]
        public JsonResult Save([FromBody] User model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Validation failed" });

            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", model.Id == 0 ? "INSERT" : "UPDATE");
                    cmd.Parameters.AddWithValue("@Id", model.Id == 0 ? (object)DBNull.Value : model.Id);
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@PhoneNumber", model.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Address", model.Address);
                    cmd.Parameters.AddWithValue("@Email", model.Email ?? (object)DBNull.Value);

                    // Handle password: only hash if provided (for update, leave blank to keep old)
                   
                    if (!string.IsNullOrEmpty(model.PasswordHash))
                    {
                        string hashed = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashed);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PasswordHash", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@CreatedBy", 1); // Replace with HttpContext.User Id later
                    cmd.Parameters.AddWithValue("@UpdatedBy", 1);
                    cmd.Parameters.AddWithValue("@IsActive", true);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            string msg = model.Id == 0 ? "User created successfully!" : "User updated successfully!";
            return Json(new { success = true, message = msg });
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            List<User> users = new List<User>();
            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "GETALL");
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                PhoneNumber = reader.GetString("PhoneNumber"),
                                Address = reader.GetString("Address"),
                                Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                                IsActive = reader.GetBoolean("IsActive")
                            });
                        }
                    }
                }
            }

            return Json(users);
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            User? user = null;
            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "GETBYID");
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                PhoneNumber = reader.GetString("PhoneNumber"),
                                Address = reader.GetString("Address"),
                                Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                                IsActive = reader.GetBoolean("IsActive")
                            };
                        }
                    }
                }
            }

            return Json(user);
        }

        [HttpDelete]
        public JsonResult Delete(int id)
        {
            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@UpdatedBy", 1); // Current user
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return Json(new { success = true, message = "User deleted successfully" });
        }


        [HttpPost]
        public JsonResult GetLogin([FromBody] Login model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return Json(new { success = false, message = "Email and password are required" });

            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETLOGIN");
                cmd.Parameters.AddWithValue("@Email", model.Email);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedHash = reader["PasswordHash"].ToString();

                        if (BCrypt.Net.BCrypt.Verify(model.Password, storedHash))
                        {
                            // You can store user info in session later
                            var user = new
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Email = reader.GetString("Email")
                            };

                            return Json(new { success = true, message = "Login successful", user });
                        }
                    }
                }
            }

            return Json(new { success = false, message = "Invalid email or password" });
        }

        public IActionResult Profile()
        {
            ViewData["Title"] = "User Profile";
            ViewData["ActivePage"] = "Profile";

            var userJson = HttpContext.Session.GetString("CurrentUser");

            if (!string.IsNullOrEmpty(userJson))
            {
                // Deserialize safely
                var currentUser = JsonSerializer.Deserialize<UserSession>(userJson);

                ViewBag.UserName = currentUser?.Name ?? "Not provided";
                ViewBag.UserEmail = currentUser?.Email ?? "Not provided";
                ViewBag.UserRole = currentUser?.Role ?? "User";
            }
            else
            {
                ViewBag.UserName = "Not provided";
                ViewBag.UserEmail = "Not provided";
                ViewBag.UserRole = "User";
            }

            return View();
        }

        // Register 

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PublicRegister([FromBody] User model)
        {
            // Server-side validation
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data. Please check all required fields." });

            var connStr = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection conn = new SqlConnection(connStr);
            using SqlCommand cmd = new SqlCommand("sp_User_CRUD", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Action", "INSERT");
            cmd.Parameters.AddWithValue("@Id", DBNull.Value);  // auto-increment
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@PhoneNumber", model.PhoneNumber);
            cmd.Parameters.AddWithValue("@Address", model.Address);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(model.Email) ? DBNull.Value : model.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", BCrypt.Net.BCrypt.HashPassword(model.Password));
            cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value); // self-register
            cmd.Parameters.AddWithValue("@IsActive", 1);

            conn.Open();
            int newId = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

            if (newId == 0)
                return Json(new { success = false, message = "Registration failed." });

            // Assign Admin role if first user
            using SqlCommand roleCmd = new SqlCommand(@"
        IF NOT EXISTS(SELECT 1 FROM UserRoles)
        BEGIN
            INSERT INTO UserRoles(UserId, RoleId, IsActive)
            VALUES(@UserId, (SELECT TOP 1 Id FROM Roles WHERE RoleName='Admin'), 1)
        END", conn);

            roleCmd.Parameters.AddWithValue("@UserId", newId);
            roleCmd.ExecuteNonQuery();

            return Json(new { success = true, message = "User registered successfully!", userId = newId });
        }



    }
    // DTO User
    public class UserSession
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }

}