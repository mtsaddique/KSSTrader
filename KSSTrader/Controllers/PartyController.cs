using KSSTrader.Attributes;
using KSSTrader.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;

namespace KSSTrader.Controllers
{
    [Route("[controller]")]
    [RoleAuthorize("Admin")]
    public class PartyController : Controller
    {
        private readonly string _connectionString;

        public PartyController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // View
        [HttpGet("")]
        public IActionResult Party()
        {
            return View();
        }

        // GET ALL PARTIES BY TYPE
        [HttpGet("GetAllParties/{TypeName}")]
        public IActionResult GetAllParties(string TypeName)
        {
            List<Party> list = new();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Parties", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetAll");
            cmd.Parameters.AddWithValue("@Type", TypeName);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Party
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    PartyType = reader["PartyType"].ToString(),
                    ContactNumber = reader["ContactNumber"]?.ToString(),
                    CreatedAt = reader["CreatedAt"] as DateTime?,
                    Address= reader["Address"].ToString(),
                });
            }

            return Json(list);
        }

        // GET PARTY BY ID
        [HttpGet("GetPartyById/{id}")]
        public IActionResult GetPartyById(int id)
        {
            Party party = null;

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_Parties", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetById");
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                party = new Party
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    PartyType = reader["PartyType"].ToString(),
                    ContactNumber = reader["ContactNumber"]?.ToString(),
                    Address = reader["Address"].ToString(),

                };
            }

            if (party == null)
                return NotFound();

            return Json(party);
        }

        // INSERT / UPDATE / DELETE
        [HttpPost("ManageParty")]
        public IActionResult ManageParty([FromBody] Party model, [FromQuery] string action)
        {
            try
            {
                using SqlConnection conn = new(_connectionString);
                using SqlCommand cmd = new("sp_Parties", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", action);

                if (action != "Insert")
                    cmd.Parameters.AddWithValue("@Id", model.Id);

                if (action != "Delete")
                {
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@Type", model.PartyType);
                    cmd.Parameters.AddWithValue("@Contact", model.ContactNumber);
                    cmd.Parameters.AddWithValue("@Address", model.Address);
                }

                conn.Open();

                if (action == "Insert")
                {
                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    return Json(new { success = true, id = newId, message = "Party added" });
                }

                cmd.ExecuteNonQuery();
                return Json(new { success = true, message = $"{action} successful" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}


// Full change