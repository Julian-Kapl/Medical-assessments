using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataTransferObjects
{
    public class PatientDetailsDto
    {
        public required string SVN { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<ExaminationDto> Examinations { get; set; } = new List<ExaminationDto>();
    }
}
