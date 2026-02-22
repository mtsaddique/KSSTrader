using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class PurchaseDetailController : Controller
    {
        private readonly string _connectionString;

        public PurchaseDetailController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        // ================= GET ALL =================
        [HttpGet]
        public IActionResult GetAll()
        {
            List<PurchaseDetail> list = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_PurchaseDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetAll");

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new PurchaseDetail
                {
                    Id = (int)reader["Id"],
                    PurchaseId = (int)reader["PurchaseId"],
                    ProductId = (int)reader["ProductId"],
                    Product = new Product
                    {
                        Name = reader["ProductName"].ToString(),
                        BatchNo = reader["BatchNo"]?.ToString(),
                        Unit = reader["Unit"]?.ToString(),
                        Size = reader["Size"]?.ToString()
                    },
                    Quantity = (decimal)reader["Quantity"],
                    PurchasePrice = (decimal)reader["PurchasePrice"],
                    Total = (decimal)reader["Total"],
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return Json(list);
        }
        [HttpGet]
        public IActionResult GetById(int id)
        {
            PurchaseDetail model = null;

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_PurchaseDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Action", "GetById");

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                model = new PurchaseDetail
                {
                    Id = (int)reader["Id"],
                    PurchaseId = (int)reader["PurchaseId"],
                    ProductId = (int)reader["ProductId"],
                    Quantity = (decimal)reader["Quantity"],
                    PurchasePrice = (decimal)reader["PurchasePrice"],
                    Total = (decimal)reader["Total"]
                };
            }

            return Json(model);
        }

        [HttpPost]
        public IActionResult Create([FromBody] PurchaseDetail model)
        {
            if (model == null)
                return BadRequest("Invalid payload");

            // Calculate total on server
            model.Total = model.Quantity * model.PurchasePrice;

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_PurchaseDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PurchaseId", model.PurchaseId);
            cmd.Parameters.AddWithValue("@ProductId", model.ProductId);
            cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
            cmd.Parameters.AddWithValue("@PurchasePrice", model.PurchasePrice);
            cmd.Parameters.AddWithValue("@Total", model.Total); // now it's calculated
            cmd.Parameters.AddWithValue("@Action", "Insert");

            con.Open();
            cmd.ExecuteScalar();

            return Json(new { success = true, message = "Purchase detail saved successfully" });
        }




        [HttpPost]
        public IActionResult Update([FromBody] PurchaseDetail model)
        {
            if (model == null || model.Id <= 0)
                return BadRequest("Invalid payload");

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_PurchaseDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", model.Id);
            cmd.Parameters.AddWithValue("@ProductId", model.ProductId);
            cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
            cmd.Parameters.AddWithValue("@PurchasePrice", model.PurchasePrice);
            cmd.Parameters.AddWithValue("@Total", model.Total);
            cmd.Parameters.AddWithValue("@Action", "Update");

            con.Open();
            cmd.ExecuteNonQuery();

            return Json(new { success = true });
        }

        // ================= DELETE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                using SqlConnection con = new(_connectionString);
                using SqlCommand cmd = new("sp_PurchaseDetail", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "Delete");
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();

                return Json(new
                {
                    success = true,
                    message = "Purchase detail deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }




        public IActionResult Index()
        {
            return View();
        }
    }
}
