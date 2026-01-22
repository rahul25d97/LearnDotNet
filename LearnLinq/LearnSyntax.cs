using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnLinq
{
    internal class LearnSyntax
    {

        public LearnSyntax() {

            // Data source
            List<int> numbers = new List<int> { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            // 1. Query Syntax
            IEnumerable<int> filteringQuery = from num in numbers
                                              where num < 3 || num > 7
                                              orderby num
                                              select num;

            // 2. Method Syntax (equivalent to the above query)
            IEnumerable<int> methodQuery = numbers
                                            .Where(num => num < 3 || num > 7)
                                            .OrderBy(num => num);

            // Query execution (e.g., using a foreach loop)
            Console.WriteLine("Filtered and sorted numbers:");
            foreach (int number in filteringQuery)
            {
                Console.Write(number + " "); // Output: 0 1 2 8 9
            }

            // Forcing immediate execution and caching results into a List
            var resultList = methodQuery.ToList();
        }


    }
}
