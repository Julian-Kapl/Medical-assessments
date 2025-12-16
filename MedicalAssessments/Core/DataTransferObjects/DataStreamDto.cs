using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataTransferObjects
{
    public class DataStreamDto
    {
        public required string Name { get; set; }
        public required string Values { get; set; }
        public decimal Top { get; set; }
        public decimal Bottom { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
    }
}
