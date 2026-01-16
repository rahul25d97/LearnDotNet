namespace LearnCollections
{
    internal class GenericCollections
    {
        public GenericCollections() { }

        public void LearnArray()
        {

            int[] array = new int[3];
            //int[] array1 = { 1, 5, 8 };
           
            array[0] = 1;
            array[1] = 5;
            array[2] = 8;

           
            foreach (int i in array) { Console.WriteLine(i); }
        }

        public void LearnList()
        {
            List<int> ints = new List<int>();
            //List<int> ints2= new List<int>() {1,2,6,8,8};
            ints.Add(4);
            ints.Add(6);
            ints.Add(7);

            ints.RemoveAt(0);

            foreach (int i in ints) {Console.WriteLine(i);}
        }

        public void LearnDictionary()
        {
            Dictionary<int,string> ints = new Dictionary<int, string>();
            ints.Add(1, "Rahul");
            ints.Add(2, "Pooja");
            ints.Add(7, "Dhritee");
            ints.Add(8, "Rajesh");
            ints.Add(5, "Kirti");

            ints.Remove(1);

            foreach (int s in ints.Keys) { Console.WriteLine("Key : " + s.ToString() + ", Value : " + ints[s]); }
        }


        public void LearnQueue()
        {
            Queue<int> ints = new Queue<int>();
            ints.Enqueue(1);
            ints.Enqueue(5);
            ints.Enqueue(8);
          
            ints.Dequeue();

            foreach (int i in ints) { Console.WriteLine(i); }
        }


        public void LearnStack()
        {
            Stack<int> ints = new Stack<int>();
            ints.Push(1);
            ints.Push(5);
            ints.Push(8);

            //get last value using peek
            Console.WriteLine(ints.Peek());

            ints.Pop();

            foreach (int i in ints) { Console.WriteLine(i); }
        }

        public void LearnHashSet()
        {
            HashSet<int> ints = new HashSet<int>();
            //HashSet<int> ints2= new HashSet<int>() {1,2,6,8,8};
            ints.Add(4);
            ints.Add(6);
            ints.Add(7);

            ints.Remove(6);

            foreach (int i in ints) { Console.WriteLine(i); }
        }

        public void LearnSortedList()
        {
            SortedList<int, string> ints = new SortedList<int, string>();
            ints.Add(1, "Rahul");
            ints.Add(2, "Pooja");
            ints.Add(7, "Dhritee");
            ints.Add(8, "Rajesh");
            ints.Add(5, "Kirti");

            ints.Remove(1);

            foreach (int s in ints.Keys) { Console.WriteLine("Key : " + s.ToString() + ", Value : " + ints[s]); }

        }



    }
}
