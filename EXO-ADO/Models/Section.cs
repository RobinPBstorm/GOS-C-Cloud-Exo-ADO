using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXO_ADO.Models
{
    public class Section
    {
        public int Id { get; set; }
        public string SectionName { get; set; }

        public Section(int id, string sectionName)
        {
            Id = id;
            SectionName = sectionName;
        }
        public Section(IDataRecord record)
        {
            Id = (int)record["Id"];                
            SectionName = (string)record["SectionName"];
        }

        public override string ToString()
        {
            return $"section {Id}: {SectionName}";
        }
    }
}
