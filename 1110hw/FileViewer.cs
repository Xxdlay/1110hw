using System;
using System.IO;

namespace Homework
{
    internal class FileViewer
    {
        public static void ShowFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: File does not exist.");
                return;
            }

            string content = File.ReadAllText(filePath);
            Console.WriteLine("--- File content ---");
            Console.WriteLine(content);
        }
    }
}