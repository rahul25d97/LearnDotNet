// See https://aka.ms/new-console-template for more information
using LearnCollections;

Console.WriteLine("-----------------------------------");
Console.WriteLine("Learn Generic Collections");
Console.WriteLine("-----------------------------------");


GenericCollections genericCollections = new GenericCollections();
Console.WriteLine("Array");
genericCollections.LearnArray();
Console.WriteLine();

Console.WriteLine("List");
genericCollections.LearnList();
Console.WriteLine();

Console.WriteLine("Dictionary");
genericCollections.LearnDictionary();
Console.WriteLine();

Console.WriteLine("Queue");
genericCollections.LearnQueue();
Console.WriteLine();

Console.WriteLine("Stack");
genericCollections.LearnStack();
Console.WriteLine();

Console.WriteLine("HashSet");
genericCollections.LearnHashSet();
Console.WriteLine();

Console.WriteLine("SortedList");
genericCollections.LearnSortedList();
Console.WriteLine();

Console.WriteLine("-----------------------------------");
Console.WriteLine("Learn Non Generic Collections");
Console.WriteLine("-----------------------------------");

NonGenericCollections nonGenericCollections = new NonGenericCollections();
Console.WriteLine("ArrayList");
nonGenericCollections.LearnArrayList();
Console.WriteLine();

Console.WriteLine("Hashtable");
nonGenericCollections.LearnHashtable();
Console.WriteLine();

Console.WriteLine("Queue");
nonGenericCollections.LearnQueue();
Console.WriteLine();

Console.WriteLine("Stack");
nonGenericCollections.LearnStack();
Console.WriteLine();
