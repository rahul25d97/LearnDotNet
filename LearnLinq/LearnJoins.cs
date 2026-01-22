using System.Text.Json;

namespace LearnLinq
{
    internal class LearnJoins
    {
        public LearnJoins()
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Inner Join");
            Console.WriteLine("--------------------------------------");
            InnerJoin();
            Console.WriteLine("");
            
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Group Join");
            Console.WriteLine("--------------------------------------");
            GroupJoin();
            Console.WriteLine("");

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Left Join");
            Console.WriteLine("--------------------------------------");
            LeftJoin();
            Console.WriteLine("");

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Right Join");
            Console.WriteLine("--------------------------------------");
            RightJoin();
            Console.WriteLine("");

        }


        void InnerJoin()
        {
            var query = DatabaseContext.Students
                    .Join(DatabaseContext.Departments
                     , s => s.DepartmentId
                     , d => d.Id
                     , (s, d) => new
                     {
                         s.StudentName,
                         d.DepartmentName
                     }
                     );

            Console.WriteLine(JsonSerializer.Serialize(query));         

        }

        void GroupJoin()
        {
            var query = DatabaseContext.Students
                    .GroupJoin(DatabaseContext.Departments
                     , s => s.DepartmentId
                     , d => d.Id
                     , (s, d) => new { StudentName = s.StudentName, Departments  = d }
                     )                ;

            Console.WriteLine(JsonSerializer.Serialize(query));
            Console.WriteLine("");

            Console.WriteLine("----Using Select ---");
            Console.WriteLine(JsonSerializer.Serialize(query.Select(x => x.Departments)));
            Console.WriteLine("");

            Console.WriteLine("----Using SelectMany ---");
            Console.WriteLine(JsonSerializer.Serialize(query.SelectMany(x=> x.Departments)));


           

        }


        void LeftJoin()
        {
            var query = DatabaseContext.Students
                    .GroupJoin(DatabaseContext.Departments
                     , s => s.DepartmentId
                     , d => d.Id
                     , (s, d) => new { s, d }
                     )
                    .SelectMany(
                            xy => xy.d.DefaultIfEmpty(),
                            (x, y) => new
                            {
                                StudentName = x.s.StudentName,
                                DepartmentName = y == null ? "Default Value" : y.DepartmentName
                            }
                    );

            Console.WriteLine(JsonSerializer.Serialize(query));
        }


        void RightJoin()
        {
            var query = DatabaseContext.Departments
                    .GroupJoin(DatabaseContext.Students
                     , d => d.Id
                     , s => s.DepartmentId
                     , (d, s) => new { d, s }
                     )
                    .SelectMany(
                            xy => xy.s.DefaultIfEmpty(),
                            (x, y) => new
                            {
                                DepartmentName = x.d.DepartmentName,
                                StudentName = y == null ? "Default Value" : y.StudentName
                            }
                    );

            Console.WriteLine(JsonSerializer.Serialize(query));
        }
    }
}
