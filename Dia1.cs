using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string ruta = @"C:\Users\Marta\Downloads\Nueva carpeta";
        string contenido = File.ReadAllText("input_day1");
        List<int> listaInt = contenido.Split(new[] { ',', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var conteo = listaInt.GroupBy(f => f).Select(grupo => new { Fruta = grupo.Key, Cantidad = grupo.Count() });
        List<int> tomultiply = new List<int>();
        foreach (var item in conteo)
        {
            if (item.Cantidad> 5) //Comun > 5)//menos <3)
            {
                tomultiply.Add(item.Fruta);
                Console.WriteLine($"{item.Fruta}: {item.Cantidad}");
            }

        }
        Console.WriteLine("Numero de " + tomultiply.Count);
        int  producto = 1;

        foreach (int num in tomultiply)
        {
            producto *= num;
            Console.WriteLine($"{num}: {producto}");
        }
        Console.WriteLine("Numero de " + producto);
    }
}