using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace WPFRegisterStudent
{
    /// <remarks>
    /// Used Google Gemini to assist in creating the sqlite database since I have never created a SQLite database before
    /// I wrote all the code myself with assistance from Gemini.
    /// </remarks>

    public class CourseDatabase
    {
        private readonly string connectionString;

        // Defaults to CourseRegistration.db in the app folder
        // while letting MSTest pass to a custom test database path
        public CourseDatabase(string databasePath = "CourseRegistration.db")
        {
            connectionString = $"Data Source={databasePath}";
        }

        public void InitializeDatabase()
        { // Sets up and opens the connection the database file
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                // Sets up the commands for creating the database
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Registrations (
                            CourseID TEXT PRIMARY KEY,
                            Credits INTEGER NOT NULL
                        );";
                    command.ExecuteNonQuery();
                }
            }
        }
        
        // Saves the registration list to the database
        public void SaveRegistration(string courseID, int credits)
        { // Sets up and opens the connection the database file
            using (var connection = new SqliteConnection(connectionString)) 
            {
                connection.Open();
                // Sets up the commands for inserting data into the database
                using (var command = connection.CreateCommand())
                { // Inserts the course id, course name, and credits to the database
                    command.CommandText = @"
                        INSERT INTO Registrations (CourseID, Credits)
                        VALUES (@CourseID, @Credits);";
                    command.Parameters.AddWithValue("@CourseID", courseID);
                    command.Parameters.AddWithValue("@Credits", credits);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves the saved course list from the database
        public List<string> GetRegisteredCourseIDs()
        { // Creates a empty new list
            var registeredCourses = new List<string>();
            // Sets up and opens the connection the database file
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                // Sets up the commands for retrieving data from the database
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT CourseID FROM Registrations;";
                    // Reads the saved data from the database
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            registeredCourses.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return registeredCourses; // Returns the found registered courses
        }
    }
}
