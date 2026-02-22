using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class ProductController : Controller
    {
        private readonly string _connectionString;

        public ProductController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Product()
        {
            return View();
        }

        // ================= GET ALL =================
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Product> list = new();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Products", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetAll");

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Product
                {
                    Id = (int)r["Id"],
                    Name = r["Name"].ToString(),
                    BatchNo = r["BatchNo"].ToString(),
                    Unit = r["Unit"].ToString(),
                    Size = r["Size"].ToString(),
                    Price = (decimal)r["Price"],
                    Purpose = r["Purpose"].ToString(),
                    Form = r["Form"].ToString(),
                    AnimalType = r["AnimalType"].ToString(),
                    CompanyName = r["CompanyName"]?.ToString(),
                    ExpiryDate = r["ExpiryDate"] as DateTime?,
                    Stock = Convert.ToInt32(r["Stock"])

                });
            }
            return Json(list);
        }

        // ================= GET BY ID =================
        [HttpGet]
        public IActionResult GetById(int id)
        {
            Product p = null;

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Products", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetById");
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                p = new Product
                {
                    Id = (int)r["Id"],
                    Name = r["Name"].ToString(),
                    BatchNo = r["BatchNo"].ToString(),
                    Unit = r["Unit"].ToString(),
                    Size = r["Size"].ToString(),
                    Price = (decimal)r["Price"],
                    Purpose = r["Purpose"].ToString(),
                    Form = r["Form"].ToString(),
                    AnimalType = r["AnimalType"].ToString(),
                    CompanyName = r["CompanyName"]?.ToString(),
                    ExpiryDate = r["ExpiryDate"] as DateTime?
                };
            }
            return Json(p);
        }

        // ================= INSERT / UPDATE =================
        [HttpPost]
        public IActionResult Save([FromBody] Product model)
        {
            string action = model.Id == 0 ? "Insert" : "Update";

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Products", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@Id", model.Id);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@BatchNo", model.BatchNo);
            cmd.Parameters.AddWithValue("@Unit", model.Unit);
            cmd.Parameters.AddWithValue("@Size", model.Size);
            cmd.Parameters.AddWithValue("@Price", model.Price);
            cmd.Parameters.AddWithValue("@Purpose", model.Purpose);
            cmd.Parameters.AddWithValue("@Form", model.Form);
            cmd.Parameters.AddWithValue("@AnimalType", model.AnimalType);
            cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName);
            cmd.Parameters.AddWithValue("@ExpiryDate", model.ExpiryDate ?? (object)DBNull.Value);

            conn.Open();
            if (action == "Insert")
                cmd.ExecuteScalar();
            else
                cmd.ExecuteNonQuery();

            return Json(new { success = true });
        }

        // ================= DELETE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Products", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Delete");
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();

            return Json(new { success = true });
        }
    }
}
