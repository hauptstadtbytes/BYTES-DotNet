using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BYTES.NET.Math
{
    public static class ListExtension
    {
        /// <summary>
        /// method counting each unique item in the list
        /// </summary>
        /// <param name="source"></param>
        public static Dictionary<string, int> Aggregated(this List<string> source)
        {
            Dictionary<string, int> output = new Dictionary<string, int>();

            foreach (string item in source)
            {
                if (!output.ContainsKey(item))
                {
                    output.Add(item, 0);
                }

                output[item]++;
            }

            return output;
        }
    }
}