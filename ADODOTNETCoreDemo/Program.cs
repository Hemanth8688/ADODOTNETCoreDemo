using Microsoft.Data.SqlClient;
namespace ADODOTNETCoreDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string connectionString = "Server=LAPTOP-V20J9OHR;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    //Create a Table in SQL Server using ADO.NET Core
                    string createTableCommandText = @"
                        CREATE TABLE Students (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            FirstName NVARCHAR(50),
                            LastName NVARCHAR(50),
                            Email NVARCHAR(50)
                        );";

                    // Use another 'using' statement for the SqlCommand object to ensure proper disposal.
                    using (SqlCommand command = new SqlCommand(createTableCommandText, connection))
                    {
                        // ExecuteNonQuery is used for creating, inserting, updating, or deleting data without returning rows.
                        command.ExecuteNonQuery();
                        Console.WriteLine("Table 'Students' created successfully.");
                    }
                    // Connection will be closed automatically at the end of the using block
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong: {ex.Message}");
            }

            //Inserting Record using ADO.NET Core to SQL Server Database
            //try
            //{
            //    string connectionString = "Server=LAPTOP-V20J9OHR;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";
            //    // Example student data to insert.
            //    string studentFirstName = "Pranaya";
            //    string studentLastName = "Rout";
            //    string studentEmail = "Pranaya@Example.com";

            //    // Parameterized INSERT statement to prevent SQL injection.
            //    string insertSql = @"
            //        INSERT INTO Students (FirstName, LastName, Email)
            //        VALUES (@FirstName, @LastName, @Email);";

            //    using (SqlConnection connection =new SqlConnection(connectionString))
            //    {
            //        connection.Open();
            //        using (SqlCommand command=new SqlCommand(insertSql, connection))
            //        {
            //            command.Parameters.AddWithValue("@FirstName", studentFirstName);
            //            command.Parameters.AddWithValue("@LastName", studentLastName);
            //            command.Parameters.AddWithValue("@Email", studentEmail);

            //            int rowsAffected = command.ExecuteNonQuery();
            //            // Provide user feedback based on rowsAffected.
            //            if (rowsAffected > 0)
            //                Console.WriteLine("Data inserted successfully!");
            //            else
            //                Console.WriteLine("No rows were inserted into the database.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Something went wrong: {ex.Message}");
            //}

            //Retrieve All Records using ADO.NET Core from SQL Server Database.
            //try
            //{
            //    string connectionString = "Server=LAPTOP-V20J9OHR;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";
            //    string selectAllQuery = "SELECT * FROM Students;";

            //    using (SqlConnection connection = new SqlConnection(connectionString))
            //    {
            //        connection.Open();
            //        using(SqlCommand command=new SqlCommand(selectAllQuery, connection))
            //        {
            //            using (SqlDataReader reader=command.ExecuteReader())
            //            {
            //                // Read each row from the SqlDataReader.
            //                while (reader.Read())
            //                {
            //                    Console.WriteLine(
            //                        $"Id : {reader["Id"]} \n"+
            //                        $"First Name: {reader["FirstName"]}, \n" +
            //                        $"Last Name: {reader["LastName"]}, \n" +
            //                        $"Email: {reader["Email"]}"
            //                        );
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Something went wrong: {ex.Message}");
            //}
            //UPDATE Record in SQL Server Database using ADO.NET Core
            //try {
            //    string connectionString = "Server=LAPTOP-V20J9OHR;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

            //    string updateSql = @"
            //        UPDATE Students
            //        SET LastName = @LastName,
            //            Email = @Email
            //        WHERE Id = @Id;
            //    ";

            //    int studentIdToUpdate = 1;
            //    string newLastName = "UpdatedLastName";
            //    string newEmail = "UpdatedEmail@Example.com";

            //    using (SqlConnection connection = new SqlConnection(connectionString))
            //    {
            //        // Open the connection.
            //        connection.Open();
            //        // Create a SqlCommand object with the parameterized UPDATE query.
            //        using (SqlCommand command = new SqlCommand(updateSql, connection))
            //        {
            //            // Add parameter values to the SqlCommand to avoid SQL injection.
            //            command.Parameters.AddWithValue("@LastName", newLastName);
            //            command.Parameters.AddWithValue("@Email", newEmail);
            //            command.Parameters.AddWithValue("@Id", studentIdToUpdate);

            //            // ExecuteNonQuery will return the number of rows updated.
            //            int rowsAffected = command.ExecuteNonQuery();
            //            // Provide user feedback.
            //            if (rowsAffected > 0)
            //                Console.WriteLine("Record updated successfully.");
            //            else
            //                Console.WriteLine("No record found with the specified Id or no changes made.");
            //        }
            //    }
            //}
            //catch (SqlException sqlEx)
            //{
            //    // Handle SQL-specific exceptions.
            //    Console.WriteLine($"SQL Exception: {sqlEx.Message}");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Something went wrong: {ex.Message}");
            //}

            //Deleting a Record from SQL Server Database using ADO.NET Core
            //try
            //{
            //    string connectionString = "Server=LAPTOP-V20J9OHR;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";
            //    string deleteSql = "DELETE FROM Students WHERE Id = @Id;";
            //    int studentIdToDelete = 1;

            //    using (SqlConnection connection = new SqlConnection(connectionString))
            //    {
            //        // Open the connection.
            //        connection.Open();
            //        // Create a SqlCommand with the DELETE statement.
            //        using (SqlCommand command = new SqlCommand(deleteSql, connection))
            //        {
            //            // Pass the parameter value for the 'Id' placeholder.
            //            command.Parameters.AddWithValue("@Id", studentIdToDelete);

            //            // ExecuteNonQuery and check the number of rows affected.
            //            int rowsAffected = command.ExecuteNonQuery();
            //            // Provide feedback.
            //            if (rowsAffected > 0)
            //                Console.WriteLine("Record deleted successfully.");
            //            else
            //                Console.WriteLine("No record found with the specified Id.");
            //        }
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Something went wrong: {ex.Message}");
            //}

        }
    }
}
