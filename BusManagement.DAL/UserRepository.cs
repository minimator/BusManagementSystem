using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusManagement.DAL;
using BusManagement.Entity;
using MySql.Data.MySqlClient;

namespace BusManagement.DAL
{
    public class UserRepository
    {
        // REGISTER USER
        public void Register(string username, string hash, string role)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    string sql = "INSERT INTO users(username, password_hash, role) VALUES(@u,@p,@r)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", hash);
                    cmd.Parameters.AddWithValue("@r", role);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw new Exception("Username already exists");
            }
        }

        // LOGIN
        public (string Hash, string Role) GetUser(string username)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                string sql = "SELECT password_hash, role FROM users WHERE username=@u";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@u", username);

                con.Open();
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return (dr["password_hash"].ToString(), dr["role"].ToString());
                }
                return (null, null);
            }
        }
    }
}
