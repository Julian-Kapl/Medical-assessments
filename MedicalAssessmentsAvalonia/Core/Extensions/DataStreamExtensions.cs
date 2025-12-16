using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Extensions
{
    public static  class DataStreamExtensions
    {
        public static List<decimal> ParseToDecimalList(this string values, params char[] separators)
        {
            throw new NotImplementedException();
        }

        public static string ToValuesString(this IEnumerable<decimal> values, char separator = ';')
        {
            throw new NotImplementedException();
        }
    }
}
