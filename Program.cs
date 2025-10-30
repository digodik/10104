using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_06_4
{
    internal static class Program
    {
        public static string Transform(string s, Func<string, string> strategy)
        {
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }

            if (strategy == null)
            {
                throw new ArgumentNullException(nameof(strategy));
            }
            return strategy(s);
        }

        public static string TrimToUpper(string s) => s.Trim().ToUpper();

        public static string MaskDigits(string s)
        {
            var result = new StringBuilder();
            foreach (char c in s)
            {
                if (char.IsDigit(c))
                {
                    result.Append('*');
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        internal class TextFormatter
        {
            public Func<string, string> Strategy { get; set; } = s => s;

            public IEnumerable<string> FormatAll(IEnumerable<string> input)
            {
                if (input == null)
                {
                    throw new ArgumentNullException(nameof(input));
                }
                if (Strategy == null)
                {
                    throw new InvalidOperationException($"{nameof(Strategy)} не задана");
                }
                return input.Select(Strategy);
            }
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string ex1 = "   Oh ma gad!   ";
            string ex2 = "22wOw09Uh06loL";

            Console.WriteLine("--------------------------------------");

            Console.WriteLine("\nСтратегія 1. TrimToUpper");
            string trimToUpper = Transform(ex1, TrimToUpper);
            Console.WriteLine($"TrimToUpper: '{ex1}' - '{trimToUpper}'");

            Console.WriteLine("\nСтратегія 2. MaskDigits");
            string maskDigits = Transform(ex2, MaskDigits);
            Console.WriteLine($"MaskDigits: '{ex2}' - '{maskDigits}'");

            //Console.WriteLine("\n------------------------------------");
            //Console.WriteLine("Перевірка помилок");

            //string upper2 = Transform(null, TrimToUpper);
            //Console.WriteLine($"TrimToUpper: '{example1}' - '{upper2}'");

            //string upper3 = Transform(example1, null);
            //Console.WriteLine($"TrimToUpper: '{example1}' - '{upper3}'");

            //string masked3 = Transform(null , MaskDigits);
            //Console.WriteLine($"MaskDigits: '{example2}' - '{masked3}'");

            //string masked2 = Transform(example2, null);
            //Console.WriteLine($"MaskDigits: '{example2}' - '{masked2}'");


            Console.WriteLine("\n------------------------------------\n");
            Console.WriteLine("Зміна стратегій на льоту");

            var textFormatter = new TextFormatter();

            var examples = new List<string>
            {
                "   Oh ma gad   ",
                "22wOw09Uh06loL",
                "  p0 p4p p1 p0p "
            };

            textFormatter.Strategy = Program.TrimToUpper;
            Console.WriteLine("\nОсь стратегія 1. TrimToUpper");
            foreach (var s in textFormatter.FormatAll(examples))
                Console.WriteLine($" {s}");

            textFormatter.Strategy = Program.MaskDigits;
            Console.WriteLine("\nА тепер стратегія 2. MaskDigits");
            foreach (var s in textFormatter.FormatAll(examples))
                Console.WriteLine($" {s}");

        }
    }
}
