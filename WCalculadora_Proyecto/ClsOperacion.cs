using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace WCalculadora_Proyecto
{
    
    public static class ClsOperacion
    {
        public static float valor1 = 0;
        public static float valor2 = 0;

        // Operaciones basicas
        public static bool sumar = false;
        public static bool restar = false;
        public static bool multiplicar = false;
        public static bool dividir = false;

        // Operaciones avanzadas
        public static bool exponente2 = false;
        public static bool exponente3 = false;
        public static bool raiz = false;
        public static bool factorial = false;
        public static bool fibonacci = false;

        // basicos
        public static float metodo_sumar(float a, float b) => a + b;
        public static float metodo_restar(float a, float b) => a - b;
        public static float metodo_multiplicar(float a, float b) => a * b;
        public static float metodo_dividir(float a, float b)
        {
            if (b == 0) throw new Exception("No se puede dividir entre cero");
            return a / b;
        }

        // avanzados
        public static float metodo_exponente2(float x)
        {
            return x * x;
        }

        public static float metodo_exponente3(float x)
        {
            return x * x * x;
        }

        public static float metodo_raiz(float x)
        {
            if (x < 0) throw new Exception("No se puede sacar raíz de un número negativo");
            return (float)Math.Sqrt(x);
        }

        public static long metodo_factorial(int n)
        {
            if (n < 0) throw new Exception("Factorial no existe para negativos");
            long r = 1;
            for (int i = 1; i <= n; i++) r *= i;
            return r;
        }

        public static long metodo_fibonacci(int n)
        {
            if (n < 0) throw new Exception("Fibonacci no existe para negativos");
            if (n <= 1) return n;

            long a = 0, b = 1, c = 0;
            for (int i = 2; i <= n; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }
            return c;
        }

        // c
        public static void limpiar()
        {
            sumar = restar = multiplicar = dividir = false;
            exponente2 = exponente3 = raiz = factorial = fibonacci = false;
            valor1 = valor2 = 0;
        }
    }
}