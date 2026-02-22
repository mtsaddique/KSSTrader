using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class SaleController : Controller
    {
        private readonly IConfiguration _config;
        private readonly string _connection;

        public SaleController(IConfiguration config)
        {
            _config = config;
            _connection = _config.GetConnectionString("DefaultConnection");
        }

        // GET: Sale Entry Page
        public IActionResult Sale()
        {
            return View();
        }

        // POST: Save Sale
        [HttpPost]
        public IActionResult Create([FromBody] Sale sale)
        {
            if (sale == null || sale.Details == null || !sale.Details.Any())
                return Json(new { success = false, message = "Invalid sale data or no items" });

            string connString = _config.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // ────────────────────────────────────────────────
                        // Step 1: PRE-CHECK all stock BEFORE any insert
                        // ────────────────────────────────────────────────
                        foreach (var item in sale.Details)
                        {
                            using (SqlCommand cmdCheck = new SqlCommand(
                                @"SELECT ISNULL(CurrentQuantity, 0) 
                          FROM Inventory 
                          WHERE ProductId = @ProductId AND IsActive = 1", con, transaction))
                            {
                                cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                                object result = cmdCheck.ExecuteScalar();

                                int currentStock = result != null ? Convert.ToInt32(result) : 0;

                                if (currentStock < item.Quantity)
                                {
                                    throw new Exception(
                                        $"Insufficient stock for product '{item.Product.Name ?? "ID: " + item.ProductId}'. " +
                                        $"Available: {currentStock}, Required: {item.Quantity}");
                                }
                            }
                        }

                        // ────────────────────────────────────────────────
                        // Step 2: Sale Header Insert
                        // ────────────────────────────────────────────────
                        int saleId;
                        using (SqlCommand cmdHeader = new SqlCommand("SalesSp", con, transaction))
                        {
                            cmdHeader.CommandType = CommandType.StoredProcedure;
                            cmdHeader.Parameters.AddWithValue("@Action", "Insert");
                            // ... باقی تمام parameters جیسا پہلے تھے
                            cmdHeader.Parameters.AddWithValue("@PartyId", sale.PartyId);
                            cmdHeader.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
                            cmdHeader.Parameters.AddWithValue("@SaleInvoiceNo", sale.SaleInvoiceNo);
                            cmdHeader.Parameters.AddWithValue("@TotalAmount", sale.TotalAmount);
                            cmdHeader.Parameters.AddWithValue("@DiscountPercentage", sale.DiscountPercentage);
                            cmdHeader.Parameters.AddWithValue("@DiscountAmount", sale.DiscountAmount);
                            cmdHeader.Parameters.AddWithValue("@NetAmount", sale.NetAmount);
                            cmdHeader.Parameters.AddWithValue("@PaymentType", sale.PaymentType);
                            cmdHeader.Parameters.AddWithValue("@Remarks", sale.Remarks ?? "");
                            cmdHeader.Parameters.AddWithValue("@CreatedBy", 1); // ← session/user سے لے لو

                            saleId = Convert.ToInt32(cmdHeader.ExecuteScalar());
                        }

                        // ────────────────────────────────────────────────
                        // Step 3: Details + Inventory Deduct
                        // ────────────────────────────────────────────────
                        foreach (var item in sale.Details)
                        {
                            // Sale Details Insert
                            using (SqlCommand cmdDetail = new SqlCommand("SaleDetailsSp", con, transaction))
                            {
                                cmdDetail.CommandType = CommandType.StoredProcedure;
                                cmdDetail.Parameters.AddWithValue("@Action", "Insert");
                                cmdDetail.Parameters.AddWithValue("@SaleId", saleId);
                                cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdDetail.Parameters.AddWithValue("@SalePrice", item.SalePrice);
                                cmdDetail.Parameters.AddWithValue("@Total", item.Total);
                                cmdDetail.Parameters.AddWithValue("@CreatedBy", 1);
                                cmdDetail.ExecuteNonQuery();
                            }

                            // Inventory Deduct (اب یہ fail نہیں کرے گا کیونکہ pre-check ہو چکا)
                            using (SqlCommand cmdInv = new SqlCommand("sp_Inventory", con, transaction))
                            {
                                cmdInv.CommandType = CommandType.StoredProcedure;
                                cmdInv.Parameters.AddWithValue("@Action", "Upsert");
                                cmdInv.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdInv.Parameters.AddWithValue("@CurrentQuantity", -item.Quantity);
                                cmdInv.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return Json(new { success = true, message = "Sale saved successfully", saleId = saleId });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }
        }

        // GET: Sale by Id
        [HttpGet]
        public IActionResult GetById(int id)
        {
            Sale sale = null;
            List<SaleDetail> details = new List<SaleDetail>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                con.Open();

                // ================= SALE HEADER =================
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Sales WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            sale = new Sale
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PartyId = Convert.ToInt32(reader["PartyId"]),
                                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                                SaleInvoiceNo = reader["SaleInvoiceNo"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                DiscountPercentage = Convert.ToDecimal(reader["DiscountPercentage"]),
                                DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]),
                                NetAmount = Convert.ToDecimal(reader["NetAmount"]),
                                PaymentType = reader["PaymentType"].ToString(),
                                Remarks = reader["Remarks"].ToString()
                            };
                        }
                    }
                }

                // ================= SALE DETAILS =================
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT SD.*, P.Name AS ProductName 
                    FROM SaleDetails SD
                    LEFT JOIN Products P ON P.Id = SD.ProductId
                    WHERE SD.SaleId=@SaleId AND SD.IsActive=1
                ", con))
                {
                    cmd.Parameters.AddWithValue("@SaleId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new SaleDetail
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                SaleId = Convert.ToInt32(reader["SaleId"]),
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                                Total = Convert.ToDecimal(reader["Total"]),
                                Product = new Product { Name = reader["ProductName"].ToString() }
                            });
                        }
                    }
                }

                sale.Details = details;
                return Json(sale);
            }
        }

        // GET: Print Bill
        public IActionResult PrintBill(int id)
        {
            Sale sale = null;
            using (SqlConnection con = new SqlConnection(_connection))
            {
                con.Open();

                // Sale Header + Party Info
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT s.*, p.Name AS PartyName, p.Address AS PartyAddress
            FROM Sales s
            LEFT JOIN Parties p ON s.PartyId = p.Id
            WHERE s.Id=@Id
        ", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            sale = new Sale
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PartyId = Convert.ToInt32(reader["PartyId"]),
                                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                                SaleInvoiceNo = reader["SaleInvoiceNo"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                DiscountPercentage = Convert.ToDecimal(reader["DiscountPercentage"]),
                                DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]),
                                NetAmount = Convert.ToDecimal(reader["NetAmount"]),
                                PaymentType = reader["PaymentType"].ToString(),
                                Remarks = reader["Remarks"].ToString(),
                                Party = new Party   // ⭐ Fill Party object here
                                {
                                    Id = Convert.ToInt32(reader["PartyId"]),
                                    Name = reader["PartyName"].ToString(),
                                    Address = reader["PartyAddress"].ToString()
                                }
                            };
                        }
                    }
                }

                // Sale Details with Product Name
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT sd.*, p.Name AS ProductName 
            FROM SaleDetails sd 
            LEFT JOIN Products p ON sd.ProductId=p.Id 
            WHERE SaleId=@SaleId
        ", con))
                {
                    cmd.Parameters.AddWithValue("@SaleId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        sale.Details = new List<SaleDetail>();
                        while (reader.Read())
                        {
                            sale.Details.Add(new SaleDetail
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                SaleId = Convert.ToInt32(reader["SaleId"]),
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                                Total = Convert.ToDecimal(reader["Total"]),
                                Product = new Product { Name = reader["ProductName"].ToString() }
                            });
                        }
                    }
                }
            }

            return View(sale); // Strongly typed model
        }




        // Get All Of Sales Changes

        public IActionResult SalesTable()
        {
            return View();
        }

        // GET: All Sales
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Sale> sales = new List<Sale>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(@"
            SELECT 
                s.Id,
                s.PartyId,
                p.Name AS PartyName,
                s.SaleDate,
                s.SaleInvoiceNo,
                s.TotalAmount,
                s.DiscountPercentage,
                s.DiscountAmount,
                s.NetAmount,
                s.PaymentType,
                s.Remarks
            FROM Sales s
            LEFT JOIN Parties p ON p.Id = s.PartyId
            WHERE s.IsActive = 1
            ORDER BY s.Id DESC
        ", con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PartyId = Convert.ToInt32(reader["PartyId"]),
                                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                                SaleInvoiceNo = reader["SaleInvoiceNo"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                DiscountPercentage = Convert.ToDecimal(reader["DiscountPercentage"]),
                                DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]),
                                NetAmount = Convert.ToDecimal(reader["NetAmount"]),
                                PaymentType = reader["PaymentType"].ToString(),
                                Remarks = reader["Remarks"]?.ToString(),

                                Party = new Party
                                {
                                    Id = Convert.ToInt32(reader["PartyId"]),
                                    Name = reader["PartyName"].ToString()
                                }
                            });
                        }
                    }
                }
            }

            return Json(sales);
        }



    }
}
