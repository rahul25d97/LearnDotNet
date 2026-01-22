using System.Buffers.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace LearnLinq
{
    internal class InterviewPrograms
    {
        public InterviewPrograms() {

            
        }

        public void FindDuplicateNumber()
        {
            string s = "Apple";

            var query = s.GroupBy(c => c)
                .Where(c => c.Count() > 1)
                .Select(c => new { Key = c.Key, Count = c.Count() });

            Console.WriteLine(JsonSerializer.Serialize(query));
        }

        public void SingleOrDefault()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Case 1: Exactly one match (returns 2)
            int singleEven = numbers.SingleOrDefault(x => x % 4 == 0);

            Console.WriteLine(JsonSerializer.Serialize(singleEven));


            // Case 2: Zero matches (returns default(int), which is 0)
            int noMatch = numbers.SingleOrDefault(x => x > 10);
            Console.WriteLine(JsonSerializer.Serialize(noMatch));


            // Case 3: Multiple matches (throws InvalidOperationException)
             //int multipleMatches = numbers.SingleOrDefault(x => x < 4);
            //Console.WriteLine(JsonSerializer.Serialize(multipleMatches));

        }

        public void FirstOrDefault()
        {
            string[] names = { "Tommy", "Terry", "Henriette" };

            // Get the first name longer than 20 characters, or null if none is found
            string firstLongName = names.FirstOrDefault(name => name.Length > 5);
            Console.WriteLine(JsonSerializer.Serialize(firstLongName));
            // Returns "Henriette"


            // Get the first name longer than 30 characters, or null if none is found
            string firstVeryLongName = names.FirstOrDefault(name => name.Length > 30);
            Console.WriteLine(JsonSerializer.Serialize(firstVeryLongName));
            // Returns null
        }

        public void Quantityfires()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Check if any number is greater than 3
            bool isAnyGreaterThan3 = numbers.Any(n => n > 3); // Returns true (finds 4 and 5)
            Console.WriteLine(JsonSerializer.Serialize(isAnyGreaterThan3));

            // Check if any number is greater than 10
            bool isAnyGreaterThan10 = numbers.Any(n => n > 10); // Returns false
            Console.WriteLine(JsonSerializer.Serialize(isAnyGreaterThan10));


            // Check if all numbers are even
            bool allEven = numbers.All(n => n % 2 == 0);// Returns false
            Console.WriteLine(JsonSerializer.Serialize(allEven));

            // Check if all numbers are greater than 5
            bool allGreaterThanFive = numbers.All(n => n <= 5);// Returns true
            Console.WriteLine(JsonSerializer.Serialize(allGreaterThanFive));

            //Check if number 3 is in the list
            bool isContains3 = numbers.Contains(3); // Returns true
            Console.WriteLine(JsonSerializer.Serialize(isContains3));


            //In C#, the primary difference is that Contains() checks for the existence of a
            //specific element based on equality, while Any() checks if any element in a
            //sequence satisfies a custom condition (predicate). 

        }
    }
}
