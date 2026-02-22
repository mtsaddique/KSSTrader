using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace KSSTrader.Controllers;

// ✅ Primary Constructor (C# 12)
[RoleAuthorize("Admin")]
public class HomeController(
    ILogger<HomeController> logger,
    IConfiguration configuration
) : Controller
{
    private readonly ILogger<HomeController> _logger = logger;
    private readonly IConfiguration _configuration = configuration;

    public IActionResult Index()
    {
        string connString = _configuration.GetConnectionString("DefaultConnection")!;

        decimal totalSales;
        decimal todaySales;
        decimal thisMonthSales;

        using SqlConnection conn = new(connString);
        conn.Open();

        // Total Sales (All Time)
        using (SqlCommand cmd = new("SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales", conn))
            totalSales = Convert.ToDecimal(cmd.ExecuteScalar());

        // Today Sales
        using (SqlCommand cmd = new("SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales WHERE CONVERT(date, SaleDate) = @Today", conn))
        {
            cmd.Parameters.AddWithValue("@Today", DateTime.Today);
            todaySales = Convert.ToDecimal(cmd.ExecuteScalar());
        }

        // This Month Sales
        using (SqlCommand cmd = new(@"
        SELECT ISNULL(SUM(TotalAmount), 0)
        FROM Sales
        WHERE YEAR(SaleDate) = YEAR(GETDATE())
          AND MONTH(SaleDate) = MONTH(GETDATE())", conn))
            thisMonthSales = Convert.ToDecimal(cmd.ExecuteScalar());

        ViewBag.TotalSales = totalSales;
        ViewBag.TodaySales = todaySales;
        ViewBag.ThisMonthSales = thisMonthSales;

        // 🔹 Monthly sales (Jan → Dec) for current year
        string query = @"
        SELECT 
            MONTH(SaleDate) AS SaleMonth,
            ISNULL(SUM(TotalAmount), 0) AS TotalSales
        FROM Sales
        WHERE YEAR(SaleDate) = YEAR(GETDATE())
        GROUP BY MONTH(SaleDate)
    ";

        var monthlySales = new decimal[12]; // Jan = 0, Feb = 1, ... Dec = 11
        using (SqlCommand cmd = new(query, conn))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                int month = Convert.ToInt32(reader["SaleMonth"]); // 1–12
                decimal sales = Convert.ToDecimal(reader["TotalSales"]);
                monthlySales[month - 1] = sales; // Fill array, Jan=0
            }
        }
        ViewBag.MonthlySalesData = monthlySales;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}