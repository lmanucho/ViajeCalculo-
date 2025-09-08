using System;

class ProgramaGira
{
    static void Main()
    {
        Console.WriteLine("=== Reparto de gastos en la gira académica (Managua → León) ===\n");

        try
        {
            // 1. Solicitar el costo total de la gira
            Console.Write("Ingrese el costo total de la gira (C$): ");
            int costoTotal = Convert.ToInt32(Console.ReadLine());

            // 2. Solicitar el número de participantes
            Console.Write("Ingrese el número de participantes: ");
            int participantes = Convert.ToInt32(Console.ReadLine());

            // 3. Calcular el costo por persona
            int costoPorPersona = costoTotal / participantes;

            // 4. Mostrar el resultado
            Console.WriteLine($"\nCada participante debe pagar: C${costoPorPersona}");
        }
        catch (DivideByZeroException)
        {
            // Manejo del caso cuando los participantes son 0
            Console.WriteLine("\nNo hay participantes confirmados. Actualice la lista antes de calcular.");
        }
        catch (FormatException)
        {
            // Manejo del caso cuando el usuario ingresa letras u otros símbolos
            Console.WriteLine("\nERROR: Debe ingresar únicamente números válidos.");
        }

        Console.WriteLine("\nCálculo finalizado.");
    }
}