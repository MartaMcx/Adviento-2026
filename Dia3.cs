using System;
using System.IO;
using System.Linq;
class Program
{
    static void Main()
    {
        string ruta = @"C:\Users\Marta\Downloads\Nueva carpeta";
        string[] line = File.ReadAllLines("input_day3");
        char[][] grid = line.Select(s => s.ToCharArray()).ToArray();
        //char[][] grid = Enumerable.Repeat("#######", 7).Select(s => s.ToCharArray()).ToArray();
        Console.WriteLine(CountSquare(grid));

    }
    //part 1
    // private static void CountSquare(char[][] grid)
    // {
    //     int count = 0;

    //     for (int i = 0; i < grid.Length; i++)
    //         for (int j = 0; j < grid[i].Length; j++)
    //             if (grid[i][j] == '#')
    //                 for (int k = j + 1; k < grid[i].Length; k++)
    //                     if (grid[i][k] == '#')
    //                     {
    //                         int size = k - j;
    //                         int bottom = i + size;

    //                         if (bottom < grid.Length && k < grid[bottom].Length && grid[bottom][j] == '#' && grid[bottom][k] == '#')
    //                             count++;
    //                     }

    //     Console.WriteLine(count);
    // }
    //part 2
    private static int CountSquare(char[][] grid)
    {
        HashSet<string> squares = new HashSet<string>();

        for (int i = 0; i < grid.Length; i++)
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] != '#') continue;

                for (int x = 0; x < grid.Length; x++)
                    for (int y = 0; y < grid[x].Length; y++)
                    {
                        if (grid[x][y] != '#' || (i == x && j == y))
                            continue;

                        int dx = x - i;
                        int dy = y - j;

                        for (int sign = -1; sign <= 1; sign += 2)
                        {
                            int r3 = x - sign * dy;
                            int c3 = y + sign * dx;
                            int r4 = i - sign * dy;
                            int c4 = j + sign * dx;

                            if (r3 < 0 || r3 >= grid.Length || r4 < 0 || r4 >= grid.Length || c3 < 0 || c4 < 0 || c3 >= grid[r3].Length || c4 >= grid[r4].Length)
                                continue;

                            if (grid[r3][c3] != '#' || grid[r4][c4] != '#')
                                continue;

                            var points = new[] { $"{i},{j}", $"{x},{y}", $"{r3},{c3}", $"{r4},{c4}" };

                            Array.Sort(points);
                            squares.Add(string.Join("|", points));
                        }
                    }
            }

        return squares.Count;
    }

}