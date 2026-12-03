using System;
namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesion 25: Introducción a la recursividad
            int producto = 1;
            // Inicializacion
            int i =4;
            while (i>=1) // Expresion
            {
                producto *= i ;
                i -=1;            
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo.
            //Recursivo: [Algo] que se contiene a sí mismo un número indefinido de veces.
            // Función recursiva: Función que se contiene a si misma.
            // Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificados_función(parámetros)
            {
                Caso base
                Caso recursivo
            */
            // Ejemplo 1: Función Recursiva
            int factorial(int n)
            {
                if(n == 1)
                {
                    return 1;
                }
                else
                {
                    return n*factorial(n-1);
                }
            }
            Console.WriteLine($"factorial: {factorial(4)}");

            int Función(int a, int b)
            {
                if (b==0)
                {
                    return 1;
                }
                else
                {
                    return a*Función(a, b-1);
                }
            }
            Console.WriteLine($"Devolución: {Función(3,4)}");

            /*
            Evaluaciones       Invocaciones        Devoluciones
            3*27=81            potencia(3, 4)      3 * potencia(3, 3)
            3*9=27             potencia(3, 3)      3 * potencia(3, 2)
            3*3=9              potencia(3, 2)      3 * potencia(3, 1)
            3*1=3              potencia(3, 1)      3 * potencia(3, 0)
            1                  potencia(3, 0)      1
            
            Evaluaciones       Invocaciones        Devoluciones
            5*24=120           Factorial(5)        5 * Factorial(4)
            4*6=24             Factorial(4)        4 * Factorial(3)
            3*2=6              Factorial(3)        3 * Factorial(2)
            2*1=2              Factorial(2)        2 * Factorial(1)
            1*1=1              Factorial(1)        1 * Factorial(0)
            1                  Factorial(0)        1
            */

            // Sesión 27: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            // Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");

            /*
           Evaluaciones       Invocaciones        Devoluciones
           1 + 3 = 4          FunciónR(8, 8)      1 + FunciónR(8, 7)
           0 + 3 = 3          FunciónR(8, 7)      0 + FunciónR(8, 6)
           0 + 3 = 3          FunciónR(8, 6)      0 + FunciónR(8, 5)
           0 + 3 = 3          FunciónR(8, 5)      0 + FunciónR(8, 4)
           1 + 2 = 3          FunciónR(8, 4)      1 + FunciónR(8, 3)
           0 + 2 = 2          FunciónR(8, 3)      0 + FunciónR(8, 2)
           1 + 1 = 2          FunciónR(8, 2)      1 + FunciónR(8, 1)
           1                  FunciónR(8, 1)      1
            */
        }
    }
}