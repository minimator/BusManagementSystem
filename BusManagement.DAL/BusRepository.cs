using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using BusManagement.Entity;
using BusManagement.DAL;
using MySql.Data.MySqlClient;

namespace BusManagement.DAL
{
    public class BusRepository
    {
        // CREATE
        public void AddBus(Bus bus)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("sp_add_bus", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_bus_number", bus.BusNumber);
                    cmd.Parameters.AddWithValue("@p_capacity", bus.Capacity);
                    cmd.Parameters.AddWithValue("@p_bus_type", bus.BusType);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Insert Error: " + ex.Message);
            }
        }

        // READ
        public DataTable GetAllBuses()
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("sp_get_buses", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Read Error: " + ex.Message);
            }
        }

        // UPDATE
        public void UpdateBus(Bus bus)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("sp_update_bus", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_id", bus.BusId);
                    cmd.Parameters.AddWithValue("@p_capacity", bus.Capacity);
                    cmd.Parameters.AddWithValue("@p_bus_type", bus.BusType);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Update Error: " + ex.Message);
            }
        }

        // DELETE
        public void DeleteBus(int id)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("sp_delete_bus", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Delete Error: " + ex.Message);
            }
        }
    }
}
