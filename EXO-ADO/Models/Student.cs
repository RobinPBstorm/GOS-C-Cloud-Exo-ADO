using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXO_ADO.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public int YearResult { get; set; }
        public int SectionId { get; set; }
        public bool Active { get; set; }

        public Student(int id, string firstName, string lastName, DateTime birthDate, int yearResult, int sectionId, bool active = true)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            BirthDate = birthDate;
            YearResult = yearResult;
            SectionId = sectionId;
            Active = active;
        }
        public Student(SqlDataReader record)
        {
            Id = (int)record["Id"];
            FirstName = (string)record["FirstName"];
            LastName = (string)record["LastName"];
            BirthDate = (DateTime)record["BirthDate"];
            YearResult = (int)record["YearResult"];
            SectionId = (int)record["SectionId"];
            Active = (bool)record["Active"];
        }


        public override string ToString()
        {
            return $"Étudiant {Id}: {FirstName} {LastName} {(Active? "est active": "n'est pas active")}, née le {BirthDate}, section {SectionId} et avec un résultat annuel de {YearResult}";
        }
    }
}
