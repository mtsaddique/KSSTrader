using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class PurchaseController : Controller
    {
        private readonly string _connectionString;

        public PurchaseController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public IActionResult Purchase() => View();

        // ================= GET ALL PURCHASES =================
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Purchase> list = new();
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_Purchase", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetAll");

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Purchase
                {
                    Id = (int)reader["Id"],
                    PartyId = (int)reader["PartyId"],
                    Supplier = reader["SupplierName"].ToString(),
                    PurchaseInvoiceNo = reader["PurchaseInvoiceNo"].ToString(),
                    TotalAmount = (decimal)reader["TotalAmount"],
                    DiscountAmount = (decimal)reader["DiscountAmount"],
                    NetAmount = (decimal)reader["NetAmount"],
                    PaymentType = reader["PaymentType"].ToString(),
                    PurchaseDate = (DateTime)reader["PurchaseDate"]
                });
            }
            return Json(list);
        }

        // ================= GET PURCHASE BY ID =================
        [HttpGet]
        public IActionResult GetById(int id)
        {
            Purchase purchase = null;
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_Purchase", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetById");
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                purchase = new Purchase
                {
                    Id = (int)reader["Id"],
                    PartyId = (int)reader["PartyId"],
                    PurchaseInvoiceNo = reader["PurchaseInvoiceNo"].ToString(),
                    TotalAmount = (decimal)reader["TotalAmount"],
                    DiscountAmount = (decimal)reader["DiscountAmount"],
                    NetAmount = (decimal)reader["NetAmount"],
                    PaymentType = reader["PaymentType"].ToString(),
                    PurchaseDate = (DateTime)reader["PurchaseDate"]
                };
            }
            return Json(purchase);
        }

        // ================= SAVE PURCHASE =================
        [HttpPost]
        public IActionResult Save([FromBody] Purchase model)
        {
            if (model == null) return BadRequest("Invalid data");

            using SqlConnection con = new(_connectionString);
            con.Open();
            using SqlTransaction tran = con.BeginTransaction();

            try
            {
                int purchaseId = model.Id;

                // ---------- INSERT/UPDATE PURCHASE ----------
                using (SqlCommand cmd = new("sp_Purchase", con, tran))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    string action = purchaseId == 0 ? "Insert" : "Update";
                    cmd.Parameters.AddWithValue("@Action", action);
                    if (purchaseId != 0)
                        cmd.Parameters.AddWithValue("@Id", purchaseId);

                    cmd.Parameters.AddWithValue("@PartyId", model.PartyId);
                    cmd.Parameters.AddWithValue("@PurchaseDate", model.PurchaseDate);
                    cmd.Parameters.AddWithValue("@PurchaseInvoiceNo", model.PurchaseInvoiceNo);
                    cmd.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                    cmd.Parameters.AddWithValue("@DiscountAmount", model.DiscountAmount);
                    cmd.Parameters.AddWithValue("@NetAmount", model.NetAmount);
                    cmd.Parameters.AddWithValue("@PaymentType", model.PaymentType);

                    // OUTPUT parameter to get new Purchase ID
                    SqlParameter idParam = new("@Id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(idParam);

                    cmd.ExecuteNonQuery();

                    if (purchaseId == 0)
                        purchaseId = Convert.ToInt32(idParam.Value); // Correct PurchaseId
                }

                // ---------- SAVE PURCHASE DETAILS & UPDATE INVENTORY ----------
                foreach (var d in model.Details)
                {
                    // Insert PurchaseDetail
                    using SqlCommand cmdDetail = new("sp_PurchaseDetail", con, tran);
                    cmdDetail.CommandType = CommandType.StoredProcedure;
                    cmdDetail.Parameters.AddWithValue("@Action", "Insert");
                    cmdDetail.Parameters.AddWithValue("@PurchaseId", purchaseId);
                    cmdDetail.Parameters.AddWithValue("@ProductId", d.ProductId);
                    cmdDetail.Parameters.AddWithValue("@Quantity", d.Quantity);
                    cmdDetail.Parameters.AddWithValue("@PurchasePrice", d.PurchasePrice);
                    cmdDetail.Parameters.AddWithValue("@Total", d.Total);
                    cmdDetail.ExecuteNonQuery();

                    // Update Inventory

                    using SqlCommand cmdInv = new("sp_Inventory", con, tran);
                    cmdInv.CommandType = CommandType.StoredProcedure;
                    cmdInv.Parameters.AddWithValue("@Action", "Upsert");
                    cmdInv.Parameters.AddWithValue("@ProductId", d.ProductId);
                    cmdInv.Parameters.AddWithValue("@CurrentQuantity", d.Quantity);
                    cmdInv.ExecuteNonQuery();

                }

                tran.Commit();
                return Json(new { success = true, message = "Purchase saved successfully" });
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= DELETE PURCHASE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_Purchase", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Delete");
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            return Json(new { success = true, message = "Purchase deleted" });
        }
    }
}
