using System.Collections;

namespace LearnCollections
{
    internal class NonGenericCollections
    {
        public NonGenericCollections() { }

        public void LearnArrayList()
        {
            ArrayList arrayList = new ArrayList();
            //List<int> ints2= new List<int>() {1,2,6,8,8};
            arrayList.Add(4);
            arrayList.Add("Rahul");
            arrayList.Add("Vibhute");

            arrayList.RemoveAt(2);

            foreach (var a in arrayList) { Console.WriteLine(a); }
        }
        public void LearnHashtable()
        {
            Hashtable hashTable = new Hashtable();
            hashTable.Add(1, "Rahul");
            hashTable.Add("Any", "Pooja");
            hashTable.Add(7, "Dhritee");
            hashTable.Add(8, "Rajesh");
            hashTable.Add(5, "Kirti");

            hashTable.Remove(1);

            foreach (var s in hashTable.Keys) { Console.WriteLine("Key : " + s.ToString() + ", Value : " + hashTable[s]); }
        }


        public void LearnQueue()
        {
            Queue ints = new Queue();
            ints.Enqueue(1);
            ints.Enqueue("Temp");
            ints.Enqueue(8);

            ints.Dequeue();

            foreach (var i in ints) { Console.WriteLine(i); }
        }


        public void LearnStack()
        {
            Stack ints = new Stack();
            ints.Push(1);
            ints.Push("Temp");
            ints.Push(8);

            //get last value using peek
            Console.WriteLine(ints.Peek());

            ints.Pop();

            foreach (var i in ints) { Console.WriteLine(i); }
        }

    }
}
