using System;

class Program
{
    static void Main (string[] args)
    {
        Console.WriteLine("Ingrese la calificación (0-100):");
        int nota = Convert.ToInt32(Console.ReadLine());

        if (nota > 100 && nota < 0)
        {
            Console.WriteLine("La calificación debe estar entre 0 y 100.");
            return;
        }

        else if (nota >= 90)
        {
            Console.WriteLine("La calificación es: A");
        }
        else if (nota >= 80)
        {
            Console.WriteLine("La calificación es: B");
        }
        else if (nota >= 70)
        {
            Console.WriteLine("La calificación es: C");
        }
        else if (nota >= 60)
        {
            Console.WriteLine("La calificación es: D");
        }
        else
        {
            Console.WriteLine("La calificación es: F");
        }
    }
}