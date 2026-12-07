using Microsoft.Data.SqlClient;
using VetClinic.Common;
using VetClinic.Models;

namespace VetClinic.Repositories
{
    public class PetRepository
    {
        private const string InsertSql =
            @"INSERT INTO Pets (Name, Age, Breed, OwnerName, Disease, AppointmentDate, Treatment, TotalBill, VisitCount, AssignedVet)
              VALUES (@Name, @Age, @Breed, @OwnerName, @Disease, @AppointmentDate, @Treatment, @TotalBill, @VisitCount, @AssignedVet)";

        public PetRepository()
        {
        }

        private static void AddParams(SqlCommand cmd, Pet p)
        {
            cmd.Parameters.AddWithValue("@Name", p.GetName() ?? "");
            cmd.Parameters.AddWithValue("@Age", p.GetAge());
            cmd.Parameters.AddWithValue("@Breed", p.GetBreed() ?? "");
            cmd.Parameters.AddWithValue("@OwnerName", p.GetOwnerName() ?? "");
            cmd.Parameters.AddWithValue("@Disease", p.GetDisease() ?? "");
            cmd.Parameters.AddWithValue("@AppointmentDate", p.GetAppointmentDate() ?? "");
            cmd.Parameters.AddWithValue("@Treatment", p.GetTreatment() ?? "");
            cmd.Parameters.AddWithValue("@TotalBill", (decimal)p.GetTotalBill());
            cmd.Parameters.AddWithValue("@VisitCount", p.GetVisitCount());
            cmd.Parameters.AddWithValue("@AssignedVet", p.GetAssignedVet() ?? "");
        }

        // add one pet
        public void SaveinFile(Pet pet)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(InsertSql, conn);
            AddParams(cmd, pet);
            cmd.ExecuteNonQuery();
        }

        // used by update / delete: replaces the whole table with the given list
        public void SaveAll(List<Pet> pets)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            using (SqlCommand del = new SqlCommand("DELETE FROM Pets", conn, tx))
            {
                del.ExecuteNonQuery();
            }
            foreach (Pet p in pets)
            {
                using SqlCommand cmd = new SqlCommand(InsertSql, conn, tx);
                AddParams(cmd, p);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        public List<Pet> LoadAll()
        {
            List<Pet> pets = new List<Pet>();
            using SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT Name, Age, Breed, OwnerName, Disease, AppointmentDate, Treatment, TotalBill, VisitCount, AssignedVet
                  FROM Pets ORDER BY PetId", conn);
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                Pet p = new Pet(
                    r.GetString(0),
                    r.GetInt32(1),
                    r.GetString(2),
                    r.GetString(3),
                    r.GetString(4),
                    r.GetString(5),
                    r.GetString(6),
                    (float)r.GetDecimal(7),
                    r.GetInt32(8),
                    r.GetString(9));
                pets.Add(p);
            }
            return pets;
        }
    }
}