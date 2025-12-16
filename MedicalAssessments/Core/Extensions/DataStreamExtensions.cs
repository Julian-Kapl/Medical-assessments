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
        //[new ParseTestRecord("1;1",[';'], [1, 1])],
        //    [new ParseTestRecord("5 10", [' '], [5, 10])],
        //    [new ParseTestRecord("5 10;3", [' ', ';'], [5, 10, 3])],
        //    [new ParseTestRecord("5 10.3;7", [' ', ';'], [5, 10.3m, 7])],
        //    [new ParseTestRecord("5.4 10,3;7", [' ', ',', ';'], [5.4m, 10, 3, 7])],
        public static List<decimal> ParseToDecimalList(this string values, params char[] separators)
        {
            List<decimal> result = new List<decimal>();
            var splittedValues = values.Split(separators);
            foreach(var value in splittedValues)
            {
                result.Add(decimal.Parse(value, CultureInfo.InvariantCulture));
            }
            return result;

        }

        public static string ToValuesString(this IEnumerable<decimal> values, char separator = ';')
        {
            var str = string.Join(separator, values.Select(d => d.ToString(CultureInfo.InvariantCulture)));
            return str;
        }
    }
}
