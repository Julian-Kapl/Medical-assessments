using Base.Core.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class DataStream : EntityObject
    {
        public required string SensorName { get; set; }
        public required string Values { get; set; }
        public int ExaminationId { get; set; }
        public Examination? Examination { get; set; }
    }
}
