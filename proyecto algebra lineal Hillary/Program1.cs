using System;

namespace CalculadoraMatricesConsola
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Calculadora de Operaciones entre Matrices ===");
            Console.Write("Ingrese el tamaño de la matriz (2 o 3): ");
            int n = int.Parse(Console.ReadLine());

            double[,] matrizA = new double[n, n];
            double[,] matrizB = new double[n, n];
            double[,] resultado = new double[n, n];

            Console.WriteLine("\nIngrese los valores de la Matriz A:");
            LeerMatriz(matrizA, n);

            Console.WriteLine("\nIngrese los valores de la Matriz B:");
            LeerMatriz(matrizB, n);

            Console.WriteLine("\nSeleccione la operación:");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación (elemento a elemento)");
            Console.WriteLine("4. División (elemento a elemento)");
            Console.Write("Opción: ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: resultado = Sumar(matrizA, matrizB, n); break;
                case 2: resultado = Restar(matrizA, matrizB, n); break;
                case 3: resultado = Multiplicar(matrizA, matrizB, n); break;
                case 4: resultado = Dividir(matrizA, matrizB, n); break;
                default: Console.WriteLine("Opción inválida."); return;
            }

            Console.WriteLine("\nResultado:");
            MostrarMatriz(resultado, n);
        }

        static void LeerMatriz(double[,] matriz, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"[{i},{j}]: ");
                    matriz[i, j] = double.Parse(Console.ReadLine());
                }
            }
        }

        static void MostrarMatriz(double[,] matriz, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matriz[i, j],8:F2} ");
                }
                Console.WriteLine();
            }
        }

        static double[,] Sumar(double[,] a, double[,] b, int n)
        {
            double[,] r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = a[i, j] + b[i, j];
            return r;
        }

        static double[,] Restar(double[,] a, double[,] b, int n)
        {
            double[,] r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = a[i, j] - b[i, j];
            return r;
        }

        static double[,] Multiplicar(double[,] a, double[,] b, int n)
        {
            double[,] r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = a[i, j] * b[i, j];
            return r;
        }

        static double[,] Dividir(double[,] a, double[,] b, int n)
        {
            double[,] r = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    r[i, j] = b[i, j] != 0 ? a[i, j] / b[i, j] : 0;
            return r;
        }
    }
}
