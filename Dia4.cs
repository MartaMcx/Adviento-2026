//primer parte del día 4 de Advent of Code 2023
// using System;
// using System.IO;
// using System.Linq;
// using System.Collections.Generic;

// class Program
// {
//     static void Main()
//     {
//         string lines = File.ReadAllText("input_day4");

//         List<string> list = lines
//             .Split(new[] { ',', '\r', '\n' },
//                 StringSplitOptions.RemoveEmptyEntries)
//             .Select(x => x.Trim())
//             .ToList();

//         int total = 0;

//         foreach (var item in list)
//         {
//             int result = CountInstructions(item);
//             total += result;
//         }

//         Console.WriteLine(total);
//     }

//     static int CountInstructions(string item)
//     {
//         int n = item.Length;

//         for (int p = 1; p <= n; p++)
//         {
//             bool valid = true;

//             for (int i = 0; i < n && valid; i++)
//             {
//                 if (item[i] == '?')
//                     continue;

//                 for (int j = i + p; j < n; j += p)
//                 {
//                     if (item[j] != '?' &&
//                         item[i] != item[j])
//                     {
//                         valid = false;
//                         break;
//                     }
//                 }
//             }

//             if (valid)
//                 return p;
//         }

//         return n;
//     }
// }

//Segunda parte del día 4 de Advent of Code 2023
using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string barcode = File.ReadAllText("input_day4");

        // Eliminar todos los saltos de línea y espacios
        barcode = new string(
            barcode.Where(c => !char.IsWhiteSpace(c)).ToArray()
        );

        int result = CountInstructions(barcode);

        Console.WriteLine($"Longitud del código: {barcode.Length}");
        Console.WriteLine($"Instrucciones mínimas: {result}");
    }

    static int CountInstructions(string item)
    {
        for (int p = 1; p <= item.Length; p++)
        {
            char[] instructions = new char[p];
            bool valid = true;

            for (int i = 0; i < item.Length; i++)
            {
                if (item[i] == '?')
                    continue;

                int position = i % p;

                if (instructions[position] == '\0')
                {
                    instructions[position] = item[i];
                }
                else if (instructions[position] != item[i])
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return p;
        }

        return item.Length;
    }
}
