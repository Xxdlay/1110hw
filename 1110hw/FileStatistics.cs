using System;
using System.IO;

namespace Homework
{
    internal class FileStatistics
    {
        private const string Vowels = "aeiouyаеєиіїоуюяAEIOUYАЕЄИІЇОУЮЯ";

        public static void ShowStats(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: File does not exist.");
                return;
            }

            string text = File.ReadAllText(filePath);

            int sentences = 0;
            int upperLetters = 0;
            int lowerLetters = 0;
            int vowelCount = 0;
            int consonantCount = 0;
            int digits = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];

                if (ch == '.' || ch == '!' || ch == '?')
                {
                    sentences++;
                }

                if (char.IsDigit(ch))
                {
                    digits++;
                }

                if (char.IsLetter(ch))
                {
                    if (char.IsUpper(ch))
                    {
                        upperLetters++;
                    }
                    else
                    {
                        lowerLetters++;
                    }

                    if (Vowels.IndexOf(ch) != -1)
                    {
                        vowelCount++;
                    }
                    else
                    {
                        consonantCount++;
                    }
                }
            }

            Console.WriteLine($"Sentences: {sentences}");
            Console.WriteLine($"Uppercase letters: {upperLetters}");
            Console.WriteLine($"Lowercase letters: {lowerLetters}");
            Console.WriteLine($"Vowels: {vowelCount}");
            Console.WriteLine($"Consonants: {consonantCount}");
            Console.WriteLine($"Digits: {digits}");
        }
    }
}