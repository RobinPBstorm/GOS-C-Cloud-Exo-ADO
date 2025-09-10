// See https://aka.ms/new-console-template for more information
using EXO_ADO.Models;
using Microsoft.Data.SqlClient;
using System;

string connectionString = "Data Source=DESKTOP-HK4B100\\DATAVIZ;Integrated Security=True;Connect Timeout=60;Encrypt=True;Trust Server Certificate=True;Initial Catalog=ExoADO;";
SqlConnection connection = new(connectionString);

//Console.WriteLine(DeleteSection(connection, 1014) ? "delete ok" : "Suppression impossible");
//List<Section> collections = GetSections(connection);
//foreach (Section s in collections)
//{
//    Console.WriteLine(s);
//}

//int id = InsertSection(connection, 1014, "Data Analyse");
//Console.WriteLine(GetOneSectionById(connection, id)?.ToString() ?? "Il n'y a pas section");
//Console.WriteLine(UpdateSection(connection,id,"Data"));
//Console.WriteLine(GetOneSectionById(connection, id)?.ToString() ?? "Il n'y a pas section");

int id = InsertStudent(connection, "Robin", "Pêcheur", new DateTime(1992, 12, 5), 10, 1010, true);
GetOneStudentById2(connection, id);

List<Section> GetSections(SqlConnection connection)
{
    List<Section> sections = new List<Section>();

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = "SELECT * FROM Section";

        connection.Open();

        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                sections.Add(new Section(reader));
            }
        }

        connection.Close();
    }

    return sections;
}
List<Student> GetStudents(SqlConnection connection)
{
    List<Student> students = new List<Student>();

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = "SELECT * FROM Student";

        connection.Open();

        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                students.Add(new Student(reader));
            }
        }

        connection.Close();
    }

    return students;
}

Section? GetOneSectionById (SqlConnection connection, int id)
{
    Section section = null;

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = "SELECT * FROM Section WHERE Id = @id";

        command.Parameters.AddWithValue("id", id);

        connection.Open();

        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                section = new Section(reader);
            }
        }

        connection.Close();
    }

    return section;
}
Student? GetOneStudentById(SqlConnection connection, int id)
{
    Student student = null;

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = "SELECT * FROM Student WHERE Id = @id";

        command.Parameters.AddWithValue("id", id);

        connection.Open();

        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                student = new Student(reader);
            }
        }

        connection.Close();
    }

    return student;
}
void GetOneStudentById2(SqlConnection connection, int id)
{
    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = 
            "SELECT st.Id, FirstName, LastName, SectionName AS sn " +
            "FROM Student AS st " +
            "JOIN Section AS s ON st.SectionId = s.Id " +
            "WHERE st.Id = @id";

        command.Parameters.AddWithValue("id", id);

        connection.Open();

        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                Console.WriteLine($"{reader["Id"]} {reader["FirstName"]} {reader["LastName"]} {reader["sn"]}");
            }
        }

        connection.Close();
    }
}
int InsertSection(SqlConnection connection, int id, string sectionName)
{
    int idCreated = -1;

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText = 
            "INSERT INTO Section (Id, sectionName) " +
            "OUTPUT inserted.Id " +
            "VALUES (@id, @sectionName)";

        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("sectionName", sectionName);

        connection.Open();

        idCreated = (int)command.ExecuteScalar();

        connection.Close();
    }

    return idCreated;
}
int InsertStudent(SqlConnection connection, string firstName, string lastName, DateTime birthDate, int yearResult, int sectionId, bool active)
{
 //   [FirstName] VARCHAR(50) NOT NULL,

 //   [LastName] VARCHAR(500) NOT NULL,

 //   [BirthDate] DATETIME2 NOT NULL,
	//[YearResult] INT NOT NULL,
	//[SectionId] INT NOT NULL,
	//[Active]
    int idCreated = -1;

    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText =
            "INSERT INTO Student (FirstName, LastName, BirthDate, YearResult, SectionId, Active) " +
            "OUTPUT inserted.Id " +
            "VALUES (@firstName, @lastName, @birthDate, @yearResult, @sectionId, @active)";

        command.Parameters.AddWithValue("firstName", firstName);
        command.Parameters.AddWithValue("lastName", lastName);
        command.Parameters.AddWithValue("birthDate", birthDate);
        command.Parameters.AddWithValue("yearResult", yearResult);
        command.Parameters.AddWithValue("sectionId", sectionId);
        command.Parameters.AddWithValue("active", active);

        connection.Open();

        idCreated = (int)command.ExecuteScalar();

        connection.Close();
    }

    return idCreated;
}
bool DeleteSection(SqlConnection connection, int id)
{
    int nbLigne = 0;
    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText =
            "DELETE FROM Section " +
            "WHERE Id = @id";

        command.Parameters.AddWithValue("id", id);

        connection.Open();

        nbLigne = command.ExecuteNonQuery();

        connection.Close();
    }

    return nbLigne > 0;
}

bool UpdateSection(SqlConnection connection, int id, string sectionName)
{
    int nbLigne = 0;
    using (SqlCommand command = connection.CreateCommand())
    {
        command.CommandText =
            "UPDATE Section " +
            "SET sectionName = @sectionName " +
            "WHERE Id = @id";

        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("sectionName", sectionName);

        connection.Open();

        nbLigne = command.ExecuteNonQuery();

        connection.Close();
    }

    return nbLigne > 0;
}