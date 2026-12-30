using System;
using System.IO;
using System.Linq;
using System.Text;

namespace TrieConsole
{
    public static class Program
    {
        private static Trie _root;

        public static void Main()
        {
            ReadText();

            PrintOutWordCounts();
        }

        private static void ReadText()
        {
            string str = ReadFileText();

            if (!string.IsNullOrEmpty(str))
            {
                string[] arrStr = str.Split(" ");
                
                _root = new Trie();

                // insert nodes into trie
                foreach (string strSplit in arrStr)
                {
                    _root = InsertNodes(_root, new string([.. strSplit.Where(char.IsLetter)]).ToLowerInvariant());
                }

                return;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Error:");
            Console.ResetColor();
            Console.WriteLine(" No text file loaded");
        }

        private static string ReadFileText()
        {
            string textFile = Path.Combine(AppContext.BaseDirectory, "Files", "book-war-and-peace.txt");

            StringBuilder sb = new();

            if (File.Exists(textFile))
            {
                using StreamReader sr = File.OpenText(textFile);

                // Read line by line
                while (sr.ReadLine() is { } line)
                {
                    sb.Append(line + " ");
                }
            }

            sb.Replace("--", " ");

            sb.Replace("-", "");

            return sb.ToString();
        }

        private static Trie InsertNodes(Trie node, string str)
        {
            Trie currTrie = node;

            for (int i = 0; i < str.Length; i++)
            {
                if (!currTrie.DicAlphabet.TryGetValue(str[i], out Trie value))
                {
                    value = new Trie();

                    currTrie.DicAlphabet.Add(str[i], value);
                }

                currTrie = value;

                // increment count on leaf
                if (i == str.Length - 1)
                {
                    currTrie.Count++;
                }
            }

            return node;
        }

        private static void PrintOutWordCounts()
        {
            if (_root == null)
            {
                return;
            }

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            // get count of word occurrences in the trie
            ReadNodeCounts(_root, string.Empty, 1);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Press return to exit");
            Console.ResetColor();

            if (!Console.IsInputRedirected)
            {
                Console.ReadLine();
            }
        }

        private static int ReadNodeCounts(Trie node, string word, int printCount)
        {
            // base case to print out count of word occurrences for leaf node
            if (node.DicAlphabet.Count == 0)
            {
                PrintWordCount(word, node.Count, printCount);

                printCount++;
            }
            else
            {
                // print word count for node
                if (node.Count >= 1)
                {
                    PrintWordCount(word, node.Count, printCount);

                    printCount++;
                }

                foreach (char currLetter in node.DicAlphabet.Keys)
                {
                    Trie nextTrie = node.DicAlphabet[currLetter];

                    printCount = ReadNodeCounts(nextTrie, word + currLetter, printCount);
                }
            }

            return printCount;
        }

        private static void PrintWordCount(string word, int wordCount, int printCount)
        {
            const int batchSize = 300;
            const int cols = 3;
            const int colWidth = 50;
            const int wordCountMaxAddTab = 1000;

            string timesDisplayMsg = "times";

            if (wordCount == 1)
            {
                timesDisplayMsg = "time";
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(word);
            Console.ResetColor();

            string message = $" appears { wordCount } { timesDisplayMsg }";
            int padding = colWidth - (word.Length + message.Length);

            if (printCount % cols != 0 && padding > 0)
            {
                message = message.PadRight(padding);
            }

            if (printCount % cols != 0 && wordCount > wordCountMaxAddTab)
            {
                message += "\t";
            }

            Console.Write(printCount % cols == 0 ? $"{message}\n" : $"{message}\t");

            if (printCount % batchSize != 0)
            {
                return;
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Press enter to view next batch or esc to exit");
            Console.ResetColor();

            if (Console.IsInputRedirected)
            {
                return;
            }
            
            ConsoleKeyInfo info = Console.ReadKey(true);

            if (info.Key == ConsoleKey.Escape)
            {
                Environment.Exit(0);
            }
        }
    }
}
