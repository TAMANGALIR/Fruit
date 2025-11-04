using System;
using System.Collections.Generic;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a List<string> containing 3 favorite fruits
            List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };

            // Add a new fruit to the list
            fruits.Add("Orange");

            // Remove one fruit from the list
            fruits.Remove("Banana");

            // Print all fruits in the list using foreach loop
            Console.WriteLine("List of fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Console.WriteLine();

            // Create a Dictionary<int, string> with fruit IDs and names
            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Mango" },
                { 3, "Orange" }
            };

            // Add a new entry to the dictionary
            fruitDictionary.Add(4, "Grapes");

            // Print all key-value pairs in the dictionary
            Console.WriteLine("Dictionary of fruits (ID -> Name):");
            foreach (KeyValuePair<int, string> item in fruitDictionary)
            {
                Console.WriteLine($"ID: {item.Key}, Fruit: {item.Value}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
