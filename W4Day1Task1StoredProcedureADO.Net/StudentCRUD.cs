using System;
using Microsoft.Data.SqlClient;

class StudentCRUD
{
    private string cs =
    "Server=localhost;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // INSERT
    public void InsertStudent(string FirstName, string LastName, int Age)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Students (FirstName, LastName, Age) " +
                "VALUES (@FirstName, @LastName, @Age)", con);

            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Age", Age);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Student Inserted");
        }
    }

    // VIEW
    public void ViewStudents()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Students", con);
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Console.WriteLine(
                        $"ID:{dr["StudentId"]}, " +
                        $"Name:{dr["FirstName"]} {dr["LastName"]}, " +
                        $"Age:{dr["Age"]}");
                }
            }
        }
    }

    // UPDATE
    public void UpdateStudent(int id, string FirstName, int Age)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Students SET FirstName=@FirstName, Age=@Age " +
                "WHERE StudentId=@StudentId", con);

            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@Age", Age);
            cmd.Parameters.AddWithValue("@StudentId", id);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Student Updated");
        }
    }

    // DELETE
    public void DeleteStudent(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Students WHERE StudentId=@StudentId", con);

            cmd.Parameters.AddWithValue("@StudentId", id);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Student Deleted");
        }
    }
}
