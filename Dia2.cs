using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main()
    {
        string content = File.ReadAllText("input_day2");
        string ruta = "roygbv";
        string maxRout = Reorgaaice(ruta, content);
        int jumps = CountOfJumpts(ruta, maxRout);
        Console.WriteLine(jumps);
    }
    public static int CountOfJumpts(string secuence, string steps)
    {
        int currentPosition = 0;
        int totalJumps = 0;
        int length = secuence.Length;
        foreach (char letter in steps)
        {
            int nextPosition = secuence.IndexOf(letter);
            if (nextPosition == -1)
                return -1;
            int jump = (nextPosition - currentPosition + length) % length;
            if (jump == 0)
                jump = length;

            totalJumps += jump;
            currentPosition = nextPosition;
            //Console.WriteLine(totalJumps + "+=" + jump +" "+letter);
        }
        return totalJumps;
    }
    static string Reorgaaice(string secuence, string steps)
    {
        var reDoneString = steps.OrderByDescending(c => c == 'r').ThenByDescending(c => secuence.IndexOf(c));
        Console.WriteLine(new string(reDoneString.ToArray()));
        return new string(reDoneString.ToArray());
    }
}