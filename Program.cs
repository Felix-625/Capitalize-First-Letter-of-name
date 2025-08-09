using System;
using System.Collections.Generic;

namespace Capitalize_First_Letter_of_Names;

public static class Program
{
    public static void Main()
    {
        List<string> formattedNames = new List<string>();

        Console.WriteLine("Enter 6 full names:");

        for (int i = 1; i <= 6; i++)
        {
            Console.Write($"Name {i}: ");
            string fullName = Console.ReadLine().Trim();


            string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int j = 0; j < parts.Length; j++)
            {
                string word = parts[j].ToLower(); // make all lowercase first
                if (word.Length > 0)
                {
                    parts[j] = char.ToUpper(word[0]) + word.Substring(1);
                }
            }


            string formattedName = string.Join(" ", parts);
            formattedNames.Add(formattedName);
        }

        Console.WriteLine("\nFormatted Names:");
        foreach (string name in formattedNames)
        {
            Console.WriteLine(name);
        }
    }
}


