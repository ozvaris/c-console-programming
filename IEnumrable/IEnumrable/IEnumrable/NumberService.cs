using IEnumrable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEnumrable
{
    public static class NumberService
    {
        // Simple version: returns IEnumerable<int> but actually returns a List<int>
        public static IEnumerable<int> GetNumbers()
        {
            return new List<int> { 5, 10, 15, 20, 25 };
        }


    }
}



