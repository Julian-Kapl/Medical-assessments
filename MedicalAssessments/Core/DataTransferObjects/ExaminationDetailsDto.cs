using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataTransferObjects
{
    public class ExaminationDetailsDto
    {
        public DateTime ExaminationDate { get; set; }

        public DateTime? FindingsDate { get; set; }

        public string? Findings { get; set; }
        public required string Ssid { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public int? DoctorId { get; set; }
        public List<DataStreamDto> DataStreams { get; set; } = [];
    }
}
