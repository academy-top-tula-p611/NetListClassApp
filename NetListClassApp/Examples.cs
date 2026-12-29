using System;
using System.Collections.Generic;
using System.Text;

namespace NetListClassApp
{
    static class Examples
    {
        public static void ListWelcomeExample()
        {
            List<int> numbers = new List<int>();

            numbers.Add(10); // [10]
            Console.WriteLine($"Size of list: {numbers.Count}");

            numbers.Add(20); // [10, 20]
            Console.WriteLine($"Size of list: {numbers.Count}");

            numbers.Insert(1, 30); // [10, 30, 20]

            numbers.Add(50);
            numbers.Add(40);
            numbers.Add(30); // [10, 30, 20, 50, 40, 30]

            Console.WriteLine($"Size of list: {numbers.Count}");
            ListPrint(numbers);

            //int removeItem = 30;
            //while (numbers.Remove(removeItem));

            numbers.RemoveAt(2);
            Console.WriteLine($"Size of list: {numbers.Count}");
            ListPrint(numbers);

            numbers.Clear();

            Random random = new Random();
            for (int i = 0; i < 20; i++)
                numbers.Add(random.Next(40, 60));
            ListPrint(numbers);

            Console.WriteLine(numbers.Contains(50));
            int index = numbers.IndexOf(50);
            Console.WriteLine(index);


            List<string> names = new List<string>();
            names.Add("Sammy");
            names.Add("Bobby");
            names.Add("Mikky");
            names.Add("Jimmy");
            names.Add("Tonny");

            ListPrint(names);

            void ListPrint<T>(List<T> list)
            {
                for (int i = 0; i < list.Count; i++)
                    Console.Write($"{list[i]} ");
                Console.WriteLine();
            }
        }
    }
}
