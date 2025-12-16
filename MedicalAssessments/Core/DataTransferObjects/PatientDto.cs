using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataTransferObjects
{
    public class PatientDto
    {
        public required string SVN { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int MedicalCounts { get; set; }
        public DateTime MedicalDateTime { get; set; }
    }
}
