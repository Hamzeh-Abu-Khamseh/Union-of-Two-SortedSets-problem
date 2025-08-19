using System;


public class Program
{
    public static void Main()
    {
        SortedSet<int> set1 = new SortedSet<int> { 1, 2, 3 };
        SortedSet<int> set2 = new SortedSet<int> { 3, 4, 5 };

        Console.WriteLine("Union:"+string.Join(", ", set1.Union(set2)));
        Console.ReadKey();


    }
}