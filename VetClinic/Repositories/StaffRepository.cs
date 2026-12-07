using Microsoft.Data.SqlClient;
using VetClinic.Common;
using VetClinic.Models;

namespace VetClinic.Repositories
{
    public class StaffRepository
    {
        private const string InsertSql =
            @"INSERT INTO Staff (StaffName, StaffRole, StaffUsername, StaffPassword)
              VALUES (@Name, @Role, @Username, @Password)";

        public StaffRepository()
        {
        }

        private static void AddParams(SqlCommand cmd, Staff s)
        {
            cmd.Parameters.AddWithValue("@Name", s.GetStaffName() ?? "");
            cmd.Parameters.AddWithValue("@Role", s.GetStaffRole() ?? "");
            cmd.Parameters.AddWithValue("@Username", s.GetStaffUsername() ?? "");
            cmd.Parameters.AddWithValue("@Password", s.GetStaffPassword() ?? "");
        }

        public void SaveInFile(Staff staff)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(InsertSql, conn);
            AddParams(cmd, staff);
            cmd.ExecuteNonQuery();
        }

        public void SaveAll(List<Staff> staff)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            using (SqlCommand del = new SqlCommand("DELETE FROM Staff", conn, tx))
            {
                del.ExecuteNonQuery();
            }
            foreach (Staff s in staff)
            {
                using SqlCommand cmd = new SqlCommand(InsertSql, conn, tx);
                AddParams(cmd, s);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        public List<Staff> sLoadAll()
        {
            List<Staff> list = new List<Staff>();
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(
                "SELECT StaffName, StaffRole, StaffUsername, StaffPassword FROM Staff ORDER BY StaffId", conn);
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Staff(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3)));
            }
            return list;

        }
    }
}
