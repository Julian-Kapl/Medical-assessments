using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataTransferObjects
{
    public record class ExaminationDto
    {
        public DateTime ExaminationDate { get; set; }

        public DateTime? MedicalFindingsDate { get; set; }

        public string? MedicalFindings { get; set; }

        public IList<DataStream> DataStreams { get; set; } = [];
    }
}
