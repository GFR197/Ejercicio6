using System;

class Program
{
    static void Main(string[] args)
    {
        // En C#, los arreglos 2D se declaran con una coma [,]
        int[,] matriz = {
            {1, 3, 4},
            {9, 6, 7},
            {5, 8, 2}
        };

        // Recorrido por Renglones
        Console.WriteLine("El recorrido del arreglo por RENGLONES es:");
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                Console.Write(matriz[r, c] + " ");
            }
        }
        // Console.WriteLine imprime un salto de línea
        Console.WriteLine(); 

        Console.WriteLine(); 

        // Recorrido por Columnas
        Console.WriteLine("El recorrido del arreglo por COLUMNAS es:");
        for (int c = 0; c < 3; c++)
        {
            for (int r = 0; r < 3; r++)
            {
                Console.Write(matriz[r, c] + " ");
            }
        }
        Console.WriteLine();
    }
}