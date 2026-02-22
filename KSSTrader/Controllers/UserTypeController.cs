using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using KSSTrader.Attributes;
using KSSTrader.Models;
using System.Data;
namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class UserTypeController : Controller
    {
        private readonly IConfiguration _congifuration;

        public UserTypeController(IConfiguration congifuration)
        {
            _congifuration = congifuration;
        }

        [HttpPost]
        public JsonResult AddType([FromBody] List<UserType> ut)
        {
            var connectionString = _congifuration.GetConnectionString("DefaultConnection");
            using SqlConnection conn = new SqlConnection(connectionString);

            foreach (var item in ut)
            {
                using SqlCommand cmd = new SqlCommand("UserTypeSp", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Name", item.TypeName);
                cmd.Parameters.AddWithValue("@Description", item.Description ?? (object)DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            return Json(new { message = "Added successfully" });
        }

        public IActionResult UserType()
        {
            return View();
        }
    }
}
