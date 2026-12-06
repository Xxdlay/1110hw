using System;
using System.IO;

namespace Homework
{
    internal class FileSearcher
    {
        public static void SearchWord(string filePath, string word)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: File does not exist.");
                return;
            }

            if (string.IsNullOrEmpty(word))
            {
                Console.WriteLine("Error: Search word is empty.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            bool foundAny = false;

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string line = lines[lineIndex];
                int startIndex = 0;

                while (startIndex <= line.Length - word.Length)
                {
                    int foundIndex = line.IndexOf(word, startIndex, StringComparison.Ordinal);
                    if (foundIndex == -1)
                    {
                        break;
                    }

                    foundAny = true;
                    Console.WriteLine($"Found '{word}' at line {lineIndex + 1}, position {foundIndex + 1}");
                    startIndex = foundIndex + 1;
                }
            }

            if (!foundAny)
            {
                Console.WriteLine($"Word '{word}' not found.");
            }
        }

        public static int CountOccurrences(string filePath, string word)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath) || string.IsNullOrEmpty(word))
            {
                return 0;
            }

            string content = File.ReadAllText(filePath);
            int count = 0;
            int index = 0;

            while (index <= content.Length - word.Length)
            {
                int found = content.IndexOf(word, index, StringComparison.Ordinal);
                if (found == -1)
                {
                    break;
                }
                count++;
                index = found + 1;
            }

            return count;
        }

        public static int CountReversedOccurrences(string filePath, string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return 0;
            }

            char[] chars = word.ToCharArray();
            Array.Reverse(chars);
            string reversedWord = new string(chars);

            return CountOccurrences(filePath, reversedWord);
        }
    }
}